using AutomaticDtr.Data;
using AutomaticDtr.Models;
using AutomaticDtr.Services;
using Xunit;

namespace AutomaticDtr.Tests;

public sealed class PhaseOneTests : IDisposable
{
    private const string Password = "Sample7!";
    private const string NewPassword = "Change8#";
    private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory("AutomaticDtr-Phase1-");
    private readonly DatabaseService database;
    private readonly AccessService access;
    private static readonly DateOnly Start = new(2026, 1, 1);

    public PhaseOneTests()
    {
        database = new DatabaseService(Path.Combine(directory.FullName, "staff.db"));
        database.Initialize();
        access = new AccessService(database);
    }

    public void Dispose() => directory.Delete(recursive: true);

    private OfficeSession Admin()
    {
        access.CreateFirstAdmin("Manager", Password);
        return access.SignIn("manager", Password);
    }

    private static EmployeeEdit NewEmployee(long shift) => new("00023", "00007", "A. O'Brien", true,
        new Assignment(Start, "Front Office", "Clerk", shift, 7));

    [Theory]
    [InlineData("lowercase2!")]
    [InlineData("UPPERCASE2!")]
    [InlineData("NoDigit!")]
    [InlineData("NoSymbol2")]
    [InlineData("Space 2")]
    public void EachPasswordCategoryIsRequired(string value)
    {
        Assert.Throws<ArgumentException>(() => access.CreateFirstAdmin("Manager", value));
        Assert.True(access.NeedsSetup());
    }

    [Fact]
    public void PasswordNeedsOnlyFourCategoriesAndExistingPasswordsStillWork()
    {
        access.CreateFirstAdmin("Manager", "Aa1!");
        using var admin = access.SignIn("Manager", "Aa1!");
        Assert.Throws<ArgumentException>(() => admin.CreateAccount("staff", "abc1!", UserRole.HR));
        var staff = admin.CreateAccount("staff", "Ab1@", UserRole.HR);
        Assert.Throws<ArgumentException>(() => admin.ResetPassword(staff.Id, "onlyletters"));
        Assert.Throws<ArgumentException>(() => admin.ChangePassword("Aa1!", "ABC123!"));

        const string oldPassword = "previous phrase without digits";
        byte[] salt = System.Security.Cryptography.RandomNumberGenerator.GetBytes(16);
        byte[] key = System.Security.Cryptography.Rfc2898DeriveBytes.Pbkdf2(oldPassword, salt,
            600000, System.Security.Cryptography.HashAlgorithmName.SHA256, 32);
        using var db = new DtrDatabase(database.FilePath).OpenConnection();
        using var cmd = db.CreateCommand();
        cmd.CommandText = "UPDATE users SET password_hash=$hash WHERE id=$id";
        cmd.Parameters.AddWithValue("$hash", $"pbkdf2-sha256$600000${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}");
        cmd.Parameters.AddWithValue("$id", staff.Id);
        cmd.ExecuteNonQuery();
        using var existing = access.SignIn("staff", oldPassword);
        existing.ChangePassword(oldPassword, "Aa9#");
        using var changed = access.SignIn("staff", "Aa9#");
        Assert.Equal(staff.Id, changed.User.Id);
    }

    [Fact]
    public void FirstRunIsOneTimeAndNoSecretsAreWrittenToAudit()
    {
        Assert.True(access.NeedsSetup());
        Assert.Throws<ArgumentException>(() => access.CreateFirstAdmin("manager", "short"));
        using var admin = Admin();
        Assert.False(access.NeedsSetup());
        Assert.Throws<InvalidOperationException>(() => access.CreateFirstAdmin("other", Password));
        Assert.Throws<UnauthorizedAccessException>(() => access.SignIn("manager", "wrong"));
        Assert.Throws<UnauthorizedAccessException>(() => access.SignIn("' OR 1=1 --", Password));
        Assert.Throws<InvalidOperationException>(() => admin.SetAccountActive(admin.User.Id, false));
        Assert.Throws<ArgumentException>(() => admin.CreateAccount(" MANAGER ", Password, UserRole.HR));
        admin.CreateAccount("Staff", Password, UserRole.HR);
        using var connection = new DtrDatabase(database.FilePath).OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT COUNT(DISTINCT password_hash) FROM users
            WHERE password_hash LIKE 'pbkdf2-sha256$600000$%' AND instr(password_hash,$secret)=0
            """;
        cmd.Parameters.AddWithValue("$secret", Password);
        Assert.Equal(2L, cmd.ExecuteScalar());
        cmd.CommandText = "SELECT count(*) FROM audit_log WHERE instr(summary,$secret)>0 OR instr(summary,'pbkdf2')>0";
        Assert.Equal(0L, cmd.ExecuteScalar());
        cmd.CommandText = "SELECT count(*) FROM audit_log WHERE action='SignInFailed'";
        Assert.Equal(2L, cmd.ExecuteScalar());
    }

    [Fact]
    public void ChangingResettingAndDisablingAccountInvalidatesStaleSessions()
    {
        using var admin = Admin();
        var user = admin.CreateAccount("Staff", Password, UserRole.HR);
        using var hr = access.SignIn("staff", Password);
        using var other = access.SignIn("staff", Password);
        Assert.Throws<ArgumentException>(() => hr.ChangePassword("wrong", NewPassword));
        hr.ChangePassword(Password, NewPassword);
        Assert.Throws<UnauthorizedAccessException>(() => other.Roster(Start));
        Assert.True(other.SignedOut);
        Assert.Throws<UnauthorizedAccessException>(() => access.SignIn("staff", Password));
        using var fresh = access.SignIn("staff", NewPassword);
        admin.ResetPassword(user.Id, Password);
        Assert.Throws<UnauthorizedAccessException>(() => fresh.Roster(Start));
        using var afterReset = access.SignIn("staff", Password);
        admin.SetAccountActive(user.Id, false);
        Assert.Throws<UnauthorizedAccessException>(() => afterReset.Roster(Start));
        Assert.True(afterReset.SignedOut);
        Assert.Throws<UnauthorizedAccessException>(() => access.SignIn("staff", Password));
        admin.SetAccountActive(user.Id, true);
        var enabled = access.SignIn("staff", Password);
        enabled.Dispose();
        Assert.Throws<UnauthorizedAccessException>(() => enabled.Roster(Start));
    }

    [Fact]
    public void HrCanMaintainEmployeesButCannotWriteWagesOrManageAccounts()
    {
        using var admin = Admin();
        admin.CreateAccount("Staff", Password, UserRole.HR);
        using var hr = access.SignIn("staff", Password);
        Assert.False(hr.IsAdmin);
        Assert.Throws<UnauthorizedAccessException>(() => hr.Accounts());
        Assert.Throws<UnauthorizedAccessException>(() => hr.SetAccountActive(admin.User.Id, false));
        Assert.Throws<UnauthorizedAccessException>(() => hr.ResetPassword(admin.User.Id, NewPassword));
        Assert.Throws<UnauthorizedAccessException>(() => hr.CreateAccount("other", Password, UserRole.Admin));
        var shift = hr.CreateShift("Morning", new(8, 0), new(17, 0), 5, []);
        var edit = NewEmployee(shift);
        var daily = new Wage(Start, RateType.Daily, 650.75m);
        Assert.Throws<UnauthorizedAccessException>(() => hr.SaveEmployee(null, edit, daily));
        Assert.Empty(hr.Roster(Start).Employees);
        long employee = hr.SaveEmployee(null, edit);
        Assert.Null(Assert.Single(hr.Roster(Start).Employees).Rate);
        Assert.Throws<UnauthorizedAccessException>(() => hr.AddWage(employee, daily));
        admin.AddWage(employee, daily);
        Assert.Equal(daily, Assert.Single(hr.WageHistory(employee)).Rate);
        hr.SaveEmployee(employee, edit with { Active = false, FullName = "Changed" });
        var saved = Assert.Single(hr.Roster(Start).Employees);
        Assert.False(saved.Active);
        Assert.Equal("Changed", saved.FullName);
        Assert.Equal(daily, saved.Rate);
    }

    [Fact]
    public void EmployeeAssignmentAndWageUseIndependentEffectiveDates()
    {
        using var admin = Admin();
        long shift = admin.CreateShift("Day", new(8, 0), new(17, 0), 0, []);
        var edit = NewEmployee(shift);
        long id = admin.SaveEmployee(null, edit, new Wage(Start, RateType.Daily, 600.01m));
        admin.SaveEmployee(id, edit with
        {
            Assignment = edit.Assignment with { From = Start.AddMonths(1), Department = "Sales", RestDayIso = 1 }
        });
        admin.AddWage(id, new Wage(Start.AddMonths(2), RateType.Hourly, 85m));
        admin.AddWage(id, new Wage(Start.AddMonths(2), RateType.Hourly, 85.50m));
        admin.AddWage(id, new Wage(Start.AddMonths(3), RateType.Monthly, 18000m));
        var january = Assert.Single(admin.Roster(Start).Employees);
        Assert.Equal("00023", january.EmployeeNo);
        Assert.Equal("00007", january.BiometricId);
        Assert.Equal("A. O'Brien", january.FullName);
        Assert.Equal("Front Office", january.Assignment!.Department);
        var february = Assert.Single(admin.Roster(Start.AddMonths(1)).Employees);
        Assert.Equal(1, february.Assignment!.RestDayIso);
        Assert.Equal("Sales", february.Assignment.Department);
        Assert.Equal(600.01m, february.Rate!.Pesos);
        Assert.Equal(85.50m, admin.Roster(Start.AddMonths(2)).Employees.Single().Rate!.Pesos);
        Assert.Equal(RateType.Monthly, admin.Roster(Start.AddMonths(3)).Employees.Single().Rate!.Type);
        Assert.Equal(4, admin.WageHistory(id).Count);
        Assert.Null(admin.Roster(Start.AddDays(-1)).Employees.Single().Rate);
        database.Initialize();
        Assert.Equal(4, admin.WageHistory(id).Count);
    }

    [Fact]
    public void InvalidWageRollsBackEmployeeAndDepartmentAndDuplicateIdsAreRejected()
    {
        using var admin = Admin();
        long shift = admin.CreateShift("Day", new(8, 0), new(17, 0), 0, []);
        var edit = NewEmployee(shift);
        Assert.Throws<ArgumentException>(() => admin.SaveEmployee(null, edit, new Wage(Start, RateType.Daily, 12.345m)));
        Assert.Empty(admin.Roster(Start).Employees);
        Assert.Empty(admin.Roster(Start).Departments);
        Assert.Throws<ArgumentException>(() => admin.SaveEmployee(null, edit with { FullName = " " }));
        admin.SaveEmployee(null, edit);
        Assert.Throws<ArgumentException>(() => admin.SaveEmployee(null, edit with { EmployeeNo = "2" }));
        Assert.Throws<ArgumentException>(() => admin.SaveEmployee(null, edit with { BiometricId = "2" }));
        Assert.Single(admin.Roster(Start).Employees);
    }

    [Fact]
    public void NightShiftRoundTripsBreaksAndRejectsOverlapOrTimesOutsideShift()
    {
        using var admin = Admin();
        TimeOnly start = new(22, 0), end = new(6, 0);
        var meal = new ShiftBreak(new(23, 45), new(0, 30), false);
        var rest = new ShiftBreak(new(3, 0), new(3, 15), true);
        admin.CreateShift("Night", start, end, 10, [rest, meal]);
        var shift = Assert.Single(admin.Shifts());
        Assert.Equal(start, shift.Start);
        Assert.Equal(end, shift.End);
        Assert.Equal(10, shift.GraceMinutes);
        Assert.Equal(new[] { meal, rest }, shift.Breaks);
        Assert.Throws<ArgumentException>(() => admin.CreateShift("night", start, end, 0, []));
        Assert.Throws<ArgumentException>(() => admin.CreateShift("None", start, start, 0, []));
        Assert.Throws<ArgumentException>(() => admin.CreateShift("Bad", start, end, 480, []));
        Assert.Throws<ArgumentException>(() => admin.CreateShift("Outside", start, end, 0,
            [new ShiftBreak(new(5, 30), new(6, 30), false)]));
        Assert.Throws<ArgumentException>(() => admin.CreateShift("Overlap", start, end, 0,
            [meal, new ShiftBreak(new(0, 15), new(0, 45), true)]));
    }
}
