using AutomaticDtr.Data;
using AutomaticDtr.Models;
using AutomaticDtr.Services;
using AutomaticDtr.Services.Imports;
using Microsoft.Data.Sqlite;
using Xunit;

namespace AutomaticDtr.Tests;

public sealed class DtrTests : IDisposable
{
    internal static readonly DateOnly Monday = new(2025, 1, 6);
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("DtrSheet-");
    private readonly OfficeSession admin;
    private readonly OfficeSession hr;
    private readonly SqliteConnection db;
    private readonly long employee;

    public DtrTests()
    {
        var database = new DatabaseService(Path.Combine(folder.FullName, "test.db"));
        database.Initialize();
        var access = new AccessService(database);
        access.CreateFirstAdmin("Manager", "Test1!");
        admin = access.SignIn("Manager", "Test1!");
        admin.CreateAccount("Staff", "Staff2!", UserRole.HR);
        hr = access.SignIn("Staff", "Staff2!");
        db = new DtrDatabase(database.FilePath).OpenConnection();
        employee = CreateEmployee(hr);
    }

    internal static long CreateEmployee(OfficeSession session)
    {
        long shift = session.CreateShift("Day", new(8, 0), new(17, 0), 5,
            [new(new(12, 0), new(13, 0), false)]);
        return session.SaveEmployee(null, new EmployeeEdit("E-041", "0041", "Sofia Santos", true,
            new Assignment(Monday, "Operations", "Clerk", shift, 7)));
    }

    internal static void ImportSample(OfficeSession session)
    {
        var file = AttendanceFile.Open(Path.Combine(AppContext.BaseDirectory, "samples", "dtr.csv"));
        Assert.Equal(11, session.CommitImport(session.PreviewImport(file, file.Suggested)).Imported);
    }

    private void Import(params string[] punches)
    {
        string path = Path.Combine(folder.FullName, "punch.csv");
        File.WriteAllLines(path, new[] { "User ID,Punch Time,Direction" }.Concat(punches.Select(p => "0041,2025-01-" + p)));
        var file = AttendanceFile.Open(path);
        Assert.Equal(punches.Length, hr.CommitImport(hr.PreviewImport(file, file.Suggested)).Imported);
    }

    private DtrSheet Sheet(int first = 0, int last = 6) =>
        hr.PreviewDtr(employee, Monday.AddDays(first), Monday.AddDays(last));
    private DtrDay Day(int offset = 0) => Assert.Single(Sheet(offset, offset).Days);
    private long Scalar(string sql)
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = sql;
        return (long)cmd.ExecuteScalar()!;
    }

    public void Dispose()
    {
        db.Dispose();
        hr.Dispose();
        admin.Dispose();
        folder.Delete(true);
    }

    [Fact]
    public void ImportedWeekMatchesDocumentedResultsAndRegenerationIsIdempotent()
    {
        ImportSample(hr);
        var preview = Sheet(-1);
        Assert.Equal(7, preview.Days.Count);
        Assert.Equal(0, Scalar("SELECT count(*) FROM daily_time_records"));
        var r = preview.Days.Select(d => d.Record).ToArray();
        Assert.Equal((480, 60, 0, 0), (r[0].Worked, r[0].Breaks, r[0].Late, r[0].Overtime));
        Assert.Equal((455, 10, 15), (r[1].Worked, r[1].Late, r[1].Undertime));
        Assert.Equal("Incomplete", r[2].Status);
        Assert.Null(r[2].TimeOut);
        Assert.Equal((600, 120), (r[3].Worked, r[3].Overtime));
        Assert.Equal((475, 0), (r[4].Worked, r[4].Late));
        Assert.Equal("Absent", r[5].Status);
        Assert.Equal("Off", r[6].Status);
        Assert.True(r[6].RestDay);
        Assert.Equal(7, hr.GenerateDtr(preview));
        Assert.Equal(0, admin.GenerateDtr(preview));
        Assert.All(Sheet().Days, d => Assert.True(d.Saved));
        Assert.Equal(7, Scalar("SELECT count(*) FROM daily_time_records WHERE wage_id IS NULL"));
        Assert.Equal(1, Scalar("SELECT count(*) FROM audit_log WHERE entity_type='Dtr'"));
    }

    [Fact]
    public void NightShiftUsesWorkDateAndDoesNotReusePunchesAtRangeBoundaries()
    {
        var night = hr.CreateShift("Night", new(22, 0), new(7, 0), 0,
            [new(new(2, 0), new(3, 0), false)]);
        hr.SaveEmployee(employee, new("E-041", "0041", "Sofia Santos", true,
            new(Monday.AddDays(1), "Security", "Guard", night, 7)));
        Import("06 08:00,In", "06 17:00,Out", "07 19:00,In", "08 08:00,Out",
            "08 22:00,In", "09 07:00,Out");
        var r = Day(1);
        Assert.Equal("Security", r.Department);
        Assert.Equal(2, r.Punches.Count);
        Assert.Equal(new DateTime(2025, 1, 8, 8, 0, 0), r.Record.TimeOut);
        Assert.Equal((720, 240, 420, 120), (r.Record.Worked, r.Record.Overtime, r.Record.Night, r.Record.NightOvertime));
        var all = Sheet(0, 2);
        Assert.Equal(r.Record, all.Days[1].Record);
        Assert.Equal(6, all.Days.SelectMany(x => x.Punches).Select(p => p.Id).Distinct().Count());
        Assert.Equal(480, Day(2).Record.Worked);
        Assert.Equal(3, hr.GenerateDtr(all));
        Assert.Equal(r.Record, Day(1).Record);
    }

    [Fact]
    public void ExactOvernightHandoffKeepsTheDepartureOnThePreviousShift()
    {
        var night = hr.CreateShift("Night", new(22, 0), new(6, 0), 0, []);
        var early = hr.CreateShift("Early", new(6, 0), new(14, 0), 0, []);
        hr.SaveEmployee(employee, new("E-041", "0041", "Sofia Santos", true,
            new(Monday, "Security", "Guard", night, 7)));
        hr.SaveEmployee(employee, new("E-041", "0041", "Sofia Santos", true,
            new(Monday.AddDays(1), "Security", "Guard", early, 7)));
        Import("06 22:00,In", "07 06:00,Out", "07 06:15,In", "07 14:00,Out");
        var rows = Sheet(0, 1).Days;
        Assert.Equal((480, 480), (rows[0].Record.Worked, rows[0].Record.Night));
        Assert.Equal(15, rows[1].Record.Late);
        Assert.Equal(rows[0].Record, Day().Record);
        Assert.Equal(rows[1].Record, Day(1).Record);
        Assert.Empty(rows[0].Punches.Intersect(rows[1].Punches));
    }

    [Fact]
    public void DatabaseFailureRollsBackTheWholeCorrection()
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            CREATE TRIGGER fail_dtr BEFORE INSERT ON daily_time_records
            BEGIN SELECT RAISE(ABORT,'Simulated failure'); END;
            """;
        cmd.ExecuteNonQuery();
        Assert.Throws<SqliteException>(() => hr.CorrectDtr(Day(), DtrAction.PaidLeave, "Approved"));
        Assert.Equal(0, Scalar("SELECT count(*) FROM leave_days"));
        Assert.Equal(0, Scalar("SELECT count(*) FROM dtr_corrections"));
        Assert.Equal(0, Scalar("SELECT count(*) FROM audit_log WHERE entity_type='DtrCorrection'"));
    }

    [Fact]
    public void BreaksOnlyDeductOverlapsAndPreserveScheduledPaidTime()
    {
        var shift = hr.CreateShift("With tea", new(8, 0), new(17, 0), 0,
            [new(new(10, 0), new(10, 15), true), new(new(12, 0), new(13, 0), false)]);
        hr.SaveEmployee(employee, new("E-041", "0041", "Sofia Santos", true, new(Monday, "Sales", "Clerk", shift, 7)));
        Import("06 08:00,In", "06 10:00,Out", "06 10:15,In", "06 11:45,Out", "06 12:30,In", "06 17:00,Out",
            "07 12:30,In", "07 16:30,Out", "08 08:00,In", "08 12:30,Out");
        Assert.Equal((465, 75), (Day().Record.Worked, Day().Record.Breaks));
        Assert.Equal((210, 240, 30), (Day(1).Record.Worked, Day(1).Record.Late, Day(1).Record.Undertime));
        Assert.Equal((240, 240), (Day(2).Record.Worked, Day(2).Record.Undertime));
    }

    [Fact]
    public void UnknownPunchesUseOuterPairButConflictingDirectionsNeedReview()
    {
        Import("06 08:00,", "06 12:00,", "06 17:00,", "07 17:00,Out",
            "08 08:00,In", "08 16:59,In", "09 08:00,In", "09 11:30,Out", "09 13:00,In");
        Assert.Equal(480, Day().Record.Worked);
        Assert.Null(Day(1).Record.TimeIn);
        Assert.Equal(new DateTime(2025, 1, 7, 17, 0, 0), Day(1).Record.TimeOut);
        Assert.All(Sheet(1, 3).Days, d =>
        {
            Assert.Equal("Incomplete", d.Record.Status);
            Assert.Equal(0, d.Record.Worked);
        });
    }

    [Fact]
    public void EffectiveHalfDayDurationExtendsAcrossUnpaidLunch()
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            INSERT INTO pay_rules(effective_from, standard_minutes, ordinary_bp, rest_bp, special_bp,
                special_rest_bp, regular_holiday_bp, regular_holiday_rest_bp, double_pay_bp, unworked_regular_bp,
                require_preceding_workday, paid_leave_qualifies, unworked_special_bp, unworked_no_work_bp,
                ordinary_ot_bp, premium_ot_bp, night_extra_bp, night_start_minute, night_end_minute,
                half_day_minutes, half_day_pay_bp, created_by)
            SELECT $date, standard_minutes, ordinary_bp, rest_bp, special_bp, special_rest_bp, regular_holiday_bp,
                regular_holiday_rest_bp, double_pay_bp, unworked_regular_bp, require_preceding_workday,
                paid_leave_qualifies, unworked_special_bp, unworked_no_work_bp, ordinary_ot_bp, premium_ot_bp,
                night_extra_bp, night_start_minute, night_end_minute, 300, 6250, $actor FROM pay_rules WHERE id=1
            """;
        cmd.Parameters.AddWithValue("$date", Monday.AddDays(1));
        cmd.Parameters.AddWithValue("$actor", admin.User.Id);
        cmd.ExecuteNonQuery();
        hr.SaveCalendarDay(hr.Calendar(Monday), Monday, CalendarDayType.HalfDay, null);
        hr.SaveCalendarDay(hr.Calendar(Monday), Monday.AddDays(1), CalendarDayType.HalfDay, null);
        Import("06 08:00,In", "06 12:00,Out", "07 08:00,In", "07 13:30,Out");
        var days = Sheet(0, 1).Days;
        Assert.Equal(12, days[0].End.Hour);
        Assert.Equal(14, days[1].End.Hour);
        Assert.NotEqual(days[0].Record.RulesId, days[1].Record.RulesId);
        Assert.Equal((270, 30), (days[1].Record.Worked, days[1].Record.Undertime));
    }

    [Fact]
    public void CalendarDepartmentOverridesAndHalfDaysRespectEffectiveAssignment()
    {
        foreach (var (i, kind) in new[] { (0, CalendarDayType.RegularHoliday), (1, CalendarDayType.SpecialNonWorking),
            (2, CalendarDayType.NoWork), (3, CalendarDayType.DoublePay), (4, CalendarDayType.HalfDay) })
            hr.SaveCalendarDay(hr.Calendar(Monday), Monday.AddDays(i), kind, "Test");
        hr.SaveCalendarDay(hr.Calendar(Monday), Monday, CalendarDayType.Ordinary, null, [1]);
        Import("09 08:00,In", "09 17:00,Out", "10 08:00,In", "10 12:00,Out", "12 09:00,In", "12 15:00,Out");
        Assert.Equal("Absent", Day().Record.Status);
        Assert.Equal("Off", Day(1).Record.Status);
        Assert.Equal("Off", Day(2).Record.Status);
        Assert.Equal(CalendarDayType.DoublePay, Day(3).Record.DayType);
        Assert.Equal((240, 0), (Day(4).Record.Worked, Day(4).Record.Undertime));
        Assert.Equal((300, 0, 0), (Day(6).Record.Worked, Day(6).Record.Late, Day(6).Record.Undertime));
    }

    [Fact]
    public void CorrectionsRequireReasonsAndRetainRawPunchesHistoryAndLeave()
    {
        Import("06 08:01:42,In");
        var day = Day();
        var start = day.Record.TimeIn!.Value;
        var end = new DateTime(2025, 1, 6, 17, 0, 0);
        Assert.Throws<ArgumentException>(() => hr.CorrectDtr(day, DtrAction.PaidLeave, " \t "));
        Assert.Throws<ArgumentException>(() => hr.CorrectDtr(day, DtrAction.ReplaceTimes, "Invalid", end, start));
        Assert.Throws<ArgumentException>(() => hr.CorrectDtr(day, DtrAction.ReplaceTimes, "Invalid", start, end.AddDays(1)));
        Assert.Equal(0, Scalar("SELECT count(*) FROM dtr_corrections"));
        hr.CorrectDtr(day, DtrAction.ReplaceTimes, "Missed clock out", start, end);
        Assert.Equal(478, Day().Record.Worked);
        Assert.True(Day().Saved);
        Assert.Throws<InvalidOperationException>(() => admin.CorrectDtr(day, DtrAction.PaidLeave, "Stale"));
        admin.CorrectDtr(Day(), DtrAction.PaidLeave, "Approved");
        Assert.Equal("Paid Leave", Day().Record.Status);
        Assert.Equal(1, Scalar("SELECT is_paid FROM leave_days"));
        hr.CorrectDtr(Day(), DtrAction.UnpaidLeave, "Changed");
        Assert.Equal("Unpaid Leave", Day().Record.Status);
        hr.CorrectDtr(Day(), DtrAction.NoPunches, "Wrong scan");
        Assert.Equal("Absent", Day().Record.Status);
        hr.CorrectDtr(Day(), DtrAction.RestoreOriginal, "Rechecked device");
        var original = Day();
        Assert.Equal("Incomplete", original.Record.Status);
        Assert.Equal(start, original.Record.TimeIn);
        Assert.Equal(day.Punches, original.Punches);
        Assert.False(original.Corrected);
        Assert.Equal(5, original.History.Count);
        Assert.Equal(DtrAction.PaidLeave, original.History[3].Action);
        Assert.Equal("Manager", original.History[3].Author);
        Assert.Equal(0, Scalar("SELECT count(*) FROM leave_days"));
        Assert.Equal(5, Scalar("SELECT count(*) FROM audit_log WHERE entity_type='DtrCorrection'"));
    }

    [Fact]
    public void ChangingInputsInvalidatePreviewAndDisabledSessionsCannotWrite()
    {
        var old = Sheet();
        Import("07 08:00,In");
        Assert.Throws<InvalidOperationException>(() => hr.GenerateDtr(old));
        Assert.Equal(0, Scalar("SELECT count(*) FROM daily_time_records"));
        Assert.Throws<ArgumentException>(() => Sheet(2, 1));
        Assert.Throws<ArgumentException>(() => hr.PreviewDtr(employee, Monday, Monday.AddDays(366)));
        admin.SetAccountActive(hr.User.Id, false);
        Assert.Throws<UnauthorizedAccessException>(() => hr.GenerateDtr(old));
        Assert.Throws<UnauthorizedAccessException>(() => hr.CorrectDtr(old.Days[0], DtrAction.NoPunches, "Wrong"));
    }

    [Fact]
    public void FutureJanuaryCanBePreviewedAndMixedRangesOnlySaveEligibleDates()
    {
        var today = OfficeSession.Today;
        var january = new DateOnly(today.Year + 1, 1, 1);
        var preview = hr.PreviewDtr(employee, january, january.AddDays(30));
        Assert.Equal(31, preview.Days.Count);
        Assert.All(preview.Days, day =>
        {
            Assert.True(day.Future);
            Assert.Equal("Pending", day.Record.Status);
            Assert.False(day.NeedsSave);
        });
        Assert.Equal(0, hr.GenerateDtr(preview));
        Assert.Throws<InvalidOperationException>(() => hr.CorrectDtr(preview.Days[0], DtrAction.NoPunches, "Check"));
        var mixed = hr.PreviewDtr(employee, today.AddDays(-1), today.AddDays(2));
        Assert.True(hr.GenerateDtr(mixed) >= 1);
        Assert.True(hr.PreviewDtr(employee, today.AddDays(-1), today.AddDays(-1)).Days[0].Saved);
        Assert.All(hr.PreviewDtr(employee, today.AddDays(1), today.AddDays(2)).Days, day => Assert.False(day.Saved));
    }

    [Fact]
    public void FinalizedDaysRemainFrozenEvenAfterLateImport()
    {
        admin.AddWage(employee, new(Monday, RateType.Daily, 650m));
        hr.GenerateDtr(Sheet(0, 0));
        var before = Day();
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            INSERT INTO payroll_periods(id,starts_on,ends_on) VALUES(1,$date,$date);
            INSERT INTO payslips VALUES(1,$id,'E-041','Sofia Santos','Office','Clerk');
            UPDATE daily_time_records SET period_id=1 WHERE employee_id=$id;
            UPDATE payroll_periods SET finalized_utc=CURRENT_TIMESTAMP, finalized_by=$actor WHERE id=1;
            """;
        cmd.Parameters.AddWithValue("$id", employee);
        cmd.Parameters.AddWithValue("$date", Monday);
        cmd.Parameters.AddWithValue("$actor", admin.User.Id);
        cmd.ExecuteNonQuery();
        Import("06 08:00,In", "06 17:00,Out");
        Assert.Throws<InvalidOperationException>(() => hr.CorrectDtr(before, DtrAction.PaidLeave, "Late update"));
        Assert.True(Day().Locked);
        Assert.Equal("Absent", Day().Record.Status);
        Assert.Equal(1, hr.GenerateDtr(Sheet(0, 1)));
        Assert.Equal(0, Scalar("SELECT count(*) FROM dtr_corrections"));
    }
}
