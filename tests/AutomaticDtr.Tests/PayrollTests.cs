using AutomaticDtr.Data;
using AutomaticDtr.Models;
using AutomaticDtr.Services;
using Xunit;

namespace AutomaticDtr.Tests;

public sealed class PayrollTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("DtrPay-");
    private readonly DatabaseService database;
    private readonly OfficeSession admin;
    private readonly OfficeSession hr;
    private readonly long id;
    private static readonly DateOnly Mon = DtrTests.Monday;
    private static DateOnly Date(int offset) => Mon.AddDays(offset);

    public PayrollTests()
    {
        database = new DatabaseService(Path.Combine(folder.FullName, "test.db"));
        database.Initialize();
        var access = new AccessService(database);
        access.CreateFirstAdmin("Manager", "Test1!");
        admin = access.SignIn("Manager", "Test1!");
        admin.CreateAccount("Personnel", "Staff2!", UserRole.HR);
        hr = access.SignIn("Personnel", "Staff2!");
        id = DtrTests.CreateEmployee(hr);
    }

    public void Dispose()
    {
        hr.Dispose();
        admin.Dispose();
        folder.Delete(true);
    }

    private void Wage(decimal amount = 800, RateType type = RateType.Daily, int offset = 0) =>
        admin.AddWage(id, new(Date(offset), type, amount));
    private DtrDay Day(int i) => hr.PreviewDtr(id, Date(i), Date(i)).Days.Single();
    private void Work(int i, int end = 17) => hr.CorrectDtr(Day(i), DtrAction.ReplaceTimes,
        "Attendance verified", Date(i).ToDateTime(new(8, 0)), Date(i).ToDateTime(new(end, 0)));
    private void Calendar(int i, CalendarDayType kind) => hr.SaveCalendarDay(hr.Calendar(Date(i)), Date(i), kind, null);
    private Payslip Slip(long p) => Assert.Single(hr.ReviewPayroll(p).Slips);

    [Fact]
    public void AllWorkedMultipliersAndPremiumOvertimeMatchExample()
    {
        Wage();
        int[] dates = [0, 6, 7, 13, 14, 20, 21];
        Calendar(7, CalendarDayType.SpecialNonWorking);
        Calendar(13, CalendarDayType.SpecialNonWorking);
        Calendar(14, CalendarDayType.RegularHoliday);
        Calendar(20, CalendarDayType.RegularHoliday);
        Calendar(21, CalendarDayType.DoublePay);
        decimal[] regular = [800, 1040, 1040, 1200, 1600, 2080, 1600];
        decimal[] overtime = [250, 338, 338, 390, 520, 676, 520];
        for (int i = 0; i < dates.Length; i++)
        {
            Work(dates[i], 19);
            long period = hr.CreateCutoff(Date(dates[i]), Date(dates[i]));
            var slip = Slip(period);
            Assert.Equal(regular[i], slip.Items.Single(x => x.Category != "Overtime").Amount);
            Assert.Equal(overtime[i], slip.Items.Single(x => x.Category == "Overtime").Amount);
        }
    }

    [Fact]
    public void UnworkedRegularHolidayLooksBackAcrossCutoffAndSkipsRestAndClosure()
    {
        Wage();
        Calendar(5, CalendarDayType.NoWork);
        Calendar(7, CalendarDayType.RegularHoliday);
        Calendar(8, CalendarDayType.SpecialNonWorking);
        var p = hr.CreateCutoff(Date(7), Date(8));
        Assert.Equal(0m, Slip(p).Net);
        Work(4);
        Assert.Equal(800m, Slip(p).Net);
        hr.CorrectDtr(Day(4), DtrAction.PaidLeave, "Approved");
        Assert.Equal(800m, Slip(p).Net);
        var rule = admin.PayRuleHistory()[0] with { PaidLeaveQualifies = false, UnworkedSpecial = 50 };
        admin.SavePayRules(Date(7), rule);
        Assert.Equal(400m, Slip(p).Net);
        admin.SavePayRules(Date(7), rule with { RequirePreceding = false });
        Assert.Equal(1200m, Slip(p).Net);
        hr.FinalizePayroll(hr.ReviewPayroll(p));
        Assert.True(Slip(p).Days[0].HolidayQualified);
    }

    [Fact]
    public void WageChangesMonthlyDivisorHalfDayRoundingAndAdminChecks()
    {
        var p = hr.CreateCutoff(Mon, Date(3));
        Assert.False(Slip(p).Ready);
        Wage();
        Wage(100, RateType.Hourly, 1);
        Wage(22000, RateType.Monthly, 2);
        Work(0);
        Work(1);
        Work(2);
        Work(3, 12);
        Calendar(3, CalendarDayType.HalfDay);
        Assert.Contains("divisor", Slip(p).Problem);
        var rule = admin.PayRuleHistory()[0] with { MonthlyDivisor = 22, HalfPay = 60, HalfMinutes = 240 };
        Assert.Throws<UnauthorizedAccessException>(() => hr.SavePayRules(Mon, rule));
        Assert.Throws<ArgumentException>(() => admin.SavePayRules(Mon, rule with { Rest = 123.456m }));
        Assert.Throws<ArgumentException>(() => admin.SavePayRules(Mon, rule with { HalfMinutes = null }));
        Assert.Throws<ArgumentException>(() => admin.SavePayRules(Mon, rule with { MonthlyDivisor = 0 }));
        admin.SavePayRules(Mon, rule);
        Assert.Equal(3200m, Slip(p).Net);
        Wage(1000.01m, RateType.Daily, 3);
        Assert.Equal(3200.01m, Slip(p).Net);
        Assert.Equal(2, hr.PayRuleHistory().Count);
    }

    [Fact]
    public void NightOvertimeAppliesOnlyIncrementOnCorrectRate()
    {
        Wage();
        long shift = hr.CreateShift("Evening", new(18, 0), new(2, 0), 0, []);
        hr.SaveEmployee(id, new("E-041", "0041", "Sofia Santos", true,
            new(Mon, "Operations", "Clerk", shift, 7)));
        hr.CorrectDtr(Day(0), DtrAction.ReplaceTimes, "Verified", Mon.ToDateTime(new(18, 0)), Date(1).ToDateTime(new(4, 0)));
        var p = hr.CreateCutoff(Mon, Mon);
        Assert.Equal(1115m, Slip(p).Net); // 800 + 250 + 40 + 25
        Calendar(0, CalendarDayType.RegularHoliday);
        Assert.Equal(2252m, Slip(p).Net); // 1600 + 520 + 80 + 52
    }

    [Fact]
    public void AdjustmentsReservePrincipalAndFinalizedAmountsStayFrozen()
    {
        Wage();
        Work(0);
        Work(1);
        var p = hr.CreateCutoff(Mon, Mon);
        var q = hr.CreateCutoff(Date(1), Date(1));
        Assert.Throws<InvalidOperationException>(() => hr.CreateCutoff(Mon, Date(1)));
        var advance = hr.IssueAdvance(id, Mon, 300);
        hr.AddAdjustment(p, id, "Allowance", "Meal", 50.25m);
        hr.AddAdjustment(p, id, "Deduction", "Other", 40);
        hr.AddAdjustment(p, id, "Advance Repayment", "First", 200, advance);
        Assert.Throws<ArgumentException>(() => hr.AddAdjustment(q, id, "Advance Repayment", "Excess", 101, advance));
        Assert.Throws<ArgumentException>(() => hr.AddAdjustment(p, id, "Basic", "Forged", 20));
        Assert.Throws<ArgumentException>(() => hr.AddAdjustment(p, id, "Allowance", "Invalid", 10.001m));
        var second = hr.AddAdjustment(q, id, "Advance Repayment", "Second", 100, advance);
        Assert.Equal(0m, hr.Advances(id).Single().Remaining);
        hr.RemoveAdjustment(q, id, Slip(q).Items.Single(i => i.Id == second));
        Assert.Equal(100m, hr.Advances(id).Single().Remaining);
        Assert.Equal(610.25m, Slip(p).Net);
        hr.FinalizePayroll(hr.ReviewPayroll(p));
        Assert.True(Day(0).Locked);
        Wage(1500);
        Assert.Equal(610.25m, Slip(p).Net);
        Assert.Equal(1500m, Slip(q).Net);
        Assert.Throws<InvalidOperationException>(() => Work(0));
        Assert.Throws<InvalidOperationException>(() => hr.RemoveFromDraft(p, null));
        Assert.Throws<InvalidOperationException>(() => hr.AddAdjustment(p, id, "Allowance", "Late", 20));
        Assert.Throws<InvalidOperationException>(() => hr.VoidAdvance(id, hr.Advances(id).Single()));
        using var db = new DtrDatabase(database.FilePath).OpenConnection();
        using var cmd = db.CreateCommand();
        cmd.CommandText = "SELECT net_centavos FROM payslip_totals WHERE period_id=$p";
        cmd.Parameters.AddWithValue("$p", p);
        Assert.Equal(61025L, cmd.ExecuteScalar());
    }

    [Fact]
    public void IncompleteFutureNegativeAndStalePayrollCannotBeFinalized()
    {
        Wage();
        DtrTests.ImportSample(hr);
        var p = hr.CreateCutoff(Mon, Date(6));
        Assert.Contains("incomplete", Slip(p).Problem);
        Assert.Throws<InvalidOperationException>(() => hr.FinalizePayroll(hr.ReviewPayroll(p)));
        Work(2);
        var old = hr.ReviewPayroll(p);
        Assert.True(old.Ready);
        hr.AddAdjustment(p, id, "Allowance", "Transport", 15);
        Assert.Throws<InvalidOperationException>(() => hr.FinalizePayroll(old));
        hr.AddAdjustment(p, id, "Deduction", "Too much", 5000);
        Assert.False(hr.ReviewPayroll(p).Ready);
        hr.RemoveFromDraft(p, id);
        Assert.Empty(hr.ReviewPayroll(p).Slips);
        hr.IncludePayee(p, id);
        Assert.True(hr.ReviewPayroll(p).Ready);
        hr.RemoveFromDraft(p, null);
        var future = OfficeSession.Today.AddDays(3);
        Assert.False(hr.ReviewPayroll(hr.CreateCutoff(future, future)).Ready);
    }

    [Fact]
    public void MultiEmployeeDraftRequiresAllRatesAndSnapshotsBothEmployees()
    {
        Wage();
        Work(0);
        var shift = hr.Shifts().Single().Id;
        var employee = new EmployeeEdit("E-042", "0042", "Ramon Cruz", true, new(Mon, "Sales", "Clerk", shift, 7));
        long other = hr.SaveEmployee(null, employee);
        var p = hr.CreateCutoff(Mon, Mon);
        Assert.False(hr.ReviewPayroll(p).Ready);
        admin.AddWage(other, new(Mon, RateType.Hourly, 125m));
        hr.CorrectDtr(hr.PreviewDtr(other, Mon, Mon).Days.Single(), DtrAction.PaidLeave, "Approved");
        var draft = hr.ReviewPayroll(p);
        Assert.Equal(2, draft.Slips.Count);
        Assert.Equal(1800m, draft.Slips.Sum(s => s.Net));
        hr.FinalizePayroll(draft);
        hr.SaveEmployee(other, employee with { FullName = "Changed name" });
        var frozen = hr.ReviewPayroll(p);
        Assert.Equal("Ramon Cruz", frozen.Slips.Single(s => s.Employee.Id == other).Employee.Name);
        Assert.All(frozen.Slips, s => Assert.Single(s.Days));
    }

    [Fact]
    public void FailedFinalizationRollsBackEveryLinkedDayAndCalculatedLine()
    {
        Wage();
        Work(0);
        var p = hr.CreateCutoff(Mon, Date(1));
        using var db = new DtrDatabase(database.FilePath).OpenConnection();
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            CREATE TRIGGER fail_close BEFORE UPDATE ON payroll_periods
            BEGIN SELECT RAISE(ABORT,'Simulated failure'); END;
            """;
        cmd.ExecuteNonQuery();
        Assert.Throws<Microsoft.Data.Sqlite.SqliteException>(() => hr.FinalizePayroll(hr.ReviewPayroll(p)));
        cmd.CommandText = "SELECT count(*) FROM daily_time_records WHERE period_id IS NOT NULL";
        Assert.Equal(0L, cmd.ExecuteScalar());
        cmd.CommandText = "SELECT count(*) FROM payslip_lines";
        Assert.Equal(0L, cmd.ExecuteScalar());
        Assert.False(hr.ReviewPayroll(p).Period.Locked);
    }
}
