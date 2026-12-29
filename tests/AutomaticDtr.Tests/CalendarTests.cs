using AutomaticDtr.Data;
using AutomaticDtr.Models;
using AutomaticDtr.Services;
using Microsoft.Data.Sqlite;
using Xunit;

namespace AutomaticDtr.Tests;

public sealed class CalendarTests : IDisposable
{
    private static readonly DateOnly LeapDay = new(2028, 2, 29);
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("DTR-Calendar-");
    private readonly OfficeSession admin;
    private readonly OfficeSession hr;
    private readonly SqliteConnection db;

    public CalendarTests()
    {
        var database = new DatabaseService(Path.Combine(folder.FullName, "test.db"));
        database.Initialize();
        var access = new AccessService(database);
        access.CreateFirstAdmin("Manager", "Test1!");
        admin = access.SignIn("Manager", "Test1!");
        admin.CreateAccount("Personnel", "Staff2!", UserRole.HR);
        hr = access.SignIn("Personnel", "Staff2!");
        db = new DtrDatabase(database.FilePath).OpenConnection();
        using var cmd = db.CreateCommand();
        cmd.CommandText = "INSERT INTO departments(id,name) VALUES (1,'Office'),(2,'Sales'),(3,'Support')";
        cmd.ExecuteNonQuery();
    }

    public void Dispose()
    {
        db.Dispose();
        hr.Dispose();
        admin.Dispose();
        folder.Delete(true);
    }

    [Fact]
    public void CalendarSeparatesMonthsAndRoundTripsAllSixDayTypes()
    {
        var calendar = admin.Calendar(LeapDay);
        Assert.Equal(new DateOnly(2028, 2, 1), calendar.First);
        Assert.Equal(LeapDay, calendar.Last);
        Assert.Empty(calendar.Entries);
        Assert.Equal(CalendarDayType.Ordinary, calendar.Resolve(LeapDay, 1).Type);
        Assert.Null(calendar.Resolve(LeapDay).Entry);
        Assert.Throws<ArgumentOutOfRangeException>(() => calendar.Resolve(LeapDay.AddDays(1)));
        var types = Enum.GetValues<CalendarDayType>();
        Assert.Equal(new[] { "Ordinary", "Regular Holiday", "Special Non-Working", "Double Pay", "No Work", "Half Day" },
            types.Select(t => t.Label()));
        for (int i = 0; i < types.Length; i++)
            Assert.Equal(1, admin.SaveCalendarDay(calendar, LeapDay.AddDays(-i), types[i], "O'Brien's day"));
        var loaded = hr.Calendar(LeapDay);
        Assert.Equal(6, loaded.Entries.Count);
        for (int i = 0; i < types.Length; i++)
        {
            var day = loaded.Resolve(LeapDay.AddDays(-i), 2);
            Assert.Equal(types[i], day.Type);
            Assert.Equal("O'Brien's day", day.Description);
            Assert.Equal(admin.User.Id, day.Entry!.ChangedBy);
        }
        Assert.Empty(hr.Calendar(LeapDay.AddDays(1)).Entries);
        Assert.Equal(28, hr.Calendar(new DateOnly(2027, 2, 1)).Last.Day);
        Assert.Equal(DateOnly.MaxValue, hr.Calendar(DateOnly.MaxValue).Last);
    }

    [Fact]
    public void DepartmentOverridesSurviveCompanyEditsAndRemovalFallsBack()
    {
        var date = LeapDay;
        hr.SaveCalendarDay(hr.Calendar(date), date, CalendarDayType.RegularHoliday, "Company");
        Assert.Equal(2, hr.SaveCalendarDay(hr.Calendar(date), date, CalendarDayType.Ordinary, "On duty", [1, 1, 2]));
        var initial = admin.Calendar(date);
        Assert.Equal(3, initial.Entries.Count);
        Assert.Equal(CalendarDayType.Ordinary, initial.Resolve(date, 1).Type);
        Assert.Equal(CalendarDayType.RegularHoliday, initial.Resolve(date, 3).Type);
        Assert.Null(initial.ExplicitEntry(date, 3));
        Assert.Throws<InvalidOperationException>(() => admin.RemoveCalendarDay(initial, date, 3));
        admin.SaveCalendarDay(initial, date, CalendarDayType.SpecialNonWorking, "Revised");
        var revised = hr.Calendar(date);
        Assert.Equal(initial.ExplicitEntry(date)!.Id, revised.ExplicitEntry(date)!.Id);
        Assert.Equal("On duty", revised.Resolve(date, 1).Description);
        Assert.Equal("Revised", revised.Resolve(date, 3).Description);
        Assert.Equal(0, hr.SaveCalendarDay(revised, date, CalendarDayType.Ordinary, "On duty", [1]));
        hr.RemoveCalendarDay(revised, date, 1);
        Assert.Equal(CalendarDayType.SpecialNonWorking, admin.Calendar(date).Resolve(date, 1).Type);
        admin.RemoveCalendarDay(admin.Calendar(date), date);
        var final = hr.Calendar(date);
        Assert.Null(final.Resolve(date, 1).Entry);
        Assert.Equal("On duty", final.Resolve(date, 2).Description);
        Assert.Single(final.Entries);
        using var audit = db.CreateCommand();
        audit.CommandText = """
            SELECT count(*),count(DISTINCT actor_id),sum(action='Remove'),sum(action='Update')
            FROM audit_log WHERE entity_type='CalendarDay'
            """;
        using var records = audit.ExecuteReader();
        Assert.True(records.Read());
        Assert.Equal(6, records.GetInt32(0));
        Assert.Equal(2, records.GetInt32(1));
        Assert.Equal(2, records.GetInt32(2));
        Assert.Equal(1, records.GetInt32(3));
    }

    [Fact]
    public void StaleMultiDepartmentEditsAndInvalidScopesWriteNothing()
    {
        var old = hr.Calendar(LeapDay);
        admin.SaveCalendarDay(admin.Calendar(LeapDay), LeapDay, CalendarDayType.DoublePay, "Updated by Admin", [2]);
        Assert.Throws<InvalidOperationException>(() =>
            hr.SaveCalendarDay(old, LeapDay, CalendarDayType.NoWork, null, [1, 2]));
        var current = hr.Calendar(LeapDay);
        Assert.Single(current.Entries);
        Assert.Equal("Updated by Admin", current.Resolve(LeapDay, 2).Description);
        Assert.Throws<ArgumentException>(() => hr.SaveCalendarDay(current, LeapDay, CalendarDayType.HalfDay, null, []));
        Assert.Throws<ArgumentException>(() => hr.SaveCalendarDay(current, LeapDay, CalendarDayType.HalfDay, null, [1, 99]));
        Assert.Throws<ArgumentException>(() => hr.SaveCalendarDay(current, LeapDay, (CalendarDayType)100, null));
        Assert.Throws<ArgumentException>(() => hr.SaveCalendarDay(current, LeapDay, CalendarDayType.NoWork, new string('x', 201)));
        Assert.Single(admin.Calendar(LeapDay).Entries);
        admin.SaveCalendarDay(current, LeapDay, CalendarDayType.NoWork, "Changed");
        Assert.Throws<InvalidOperationException>(() => hr.SaveCalendarDay(current, LeapDay, CalendarDayType.HalfDay, null, [1]));
        admin.SaveCalendarDay(admin.Calendar(LeapDay), LeapDay, CalendarDayType.HalfDay, "Late change", [2]);
        Assert.Throws<InvalidOperationException>(() => hr.RemoveCalendarDay(current, LeapDay, 2));
        Assert.Equal(2, hr.Calendar(LeapDay).Entries.Count);
    }

    [Fact]
    public void FinalizationAfterLoadingBlocksChangesAcrossMonthBoundary()
    {
        admin.SaveCalendarDay(admin.Calendar(LeapDay), LeapDay, CalendarDayType.NoWork, "Closed");
        var open = hr.Calendar(LeapDay);
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            INSERT INTO payroll_periods(starts_on,ends_on,finalized_utc,finalized_by)
            VALUES ($first,$last,CURRENT_TIMESTAMP,$user)
            """;
        cmd.Parameters.AddWithValue("$first", LeapDay);
        cmd.Parameters.AddWithValue("$last", LeapDay.AddDays(2));
        cmd.Parameters.AddWithValue("$user", admin.User.Id);
        cmd.ExecuteNonQuery();
        Assert.Throws<InvalidOperationException>(() => hr.RemoveCalendarDay(open, LeapDay));
        Assert.Throws<InvalidOperationException>(() => hr.SaveCalendarDay(open, LeapDay, CalendarDayType.HalfDay, null, [1]));
        Assert.True(admin.Calendar(LeapDay).Resolve(LeapDay).Locked);
        var march = admin.Calendar(LeapDay.AddDays(1));
        Assert.True(march.Resolve(LeapDay.AddDays(1), 1).Locked);
        Assert.True(march.Resolve(LeapDay.AddDays(2)).Locked);
        Assert.False(march.Resolve(LeapDay.AddDays(3)).Locked);
        Assert.Equal(1, admin.SaveCalendarDay(march, LeapDay.AddDays(3), CalendarDayType.HalfDay, null));
    }

    [Fact]
    public void RevokedAccountCannotSaveOrReadCalendar()
    {
        var snapshot = hr.Calendar(LeapDay);
        admin.SetAccountActive(hr.User.Id, false);
        Assert.Throws<UnauthorizedAccessException>(() => hr.SaveCalendarDay(snapshot, LeapDay, CalendarDayType.NoWork, null));
        Assert.Throws<UnauthorizedAccessException>(() => hr.Calendar(LeapDay));
        Assert.Empty(admin.Calendar(LeapDay).Entries);
    }
}
