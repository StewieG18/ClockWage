using AutomaticDtr.Data;
using AutomaticDtr.Models;
using AutomaticDtr.Services;
using AutomaticDtr.UI;
using Xunit;
using static AutomaticDtr.Tests.FormTest;

namespace AutomaticDtr.Tests;

public sealed class MaintenanceTests
{
    [Fact]
    public Task BackupRestoreAndRecoveryUseSeparateVerifiedDatabases() => RunDesktop(database =>
    {
        var access = new AccessService(database);
        access.CreateFirstAdmin("Manager", "Test1!");
        using var admin = access.SignIn("Manager", "Test1!");
        var staff = admin.CreateAccount("Staff", "Staff2!", UserRole.HR);
        using var hr = access.SignIn("Staff", "Staff2!");
        var file = Path.Combine(Path.GetDirectoryName(database.FilePath)!, "copy.db");
        var today = OfficeSession.Today;
        Assert.Throws<UnauthorizedAccessException>(() => hr.Activity(today, today));
        Assert.Throws<UnauthorizedAccessException>(() => hr.BackupDatabase(file));
        Assert.Throws<UnauthorizedAccessException>(() => hr.RestoreDatabase(file));
        Assert.False(File.Exists(file));
        hr.Dispose();
        long id = DtrTests.CreateEmployee(admin);
        admin.AddWage(id, new(DtrTests.Monday, RateType.Daily, 800));
        DtrTests.ImportSample(admin);
        var p = admin.CreateCutoff(DtrTests.Monday, DtrTests.Monday);
        admin.FinalizePayroll(admin.ReviewPayroll(p));
        admin.BackupDatabase(file);
        Assert.Throws<IOException>(() => admin.BackupDatabase(file));
        admin.SetAccountActive(staff.Id, false);
        admin.ChangePassword("Test1!", "New2!");
        Assert.Contains(admin.Activity(today, today), r => r.Action == "Backup");
        string recovery = admin.RestoreDatabase(file);
        Assert.True(admin.SignedOut);
        Assert.True(File.Exists(recovery));
        using var restored = access.SignIn("Manager", "Test1!");
        Assert.True(restored.Accounts().Single(a => a.Id == staff.Id).Active);
        Assert.Contains(restored.Activity(today, today), r => r.Action == "Restore");
        Assert.Equal(800m, restored.ReviewPayroll(p).Slips.Single().Net);
        Assert.True(restored.Cutoffs().Single().Locked);
        using var before = new AccessService(new DatabaseService(recovery)).SignIn("Manager", "New2!");
        Assert.False(before.Accounts().Single(a => a.Id == staff.Id).Active);
        new DtrDatabase(database.FilePath).VerifyIntegrity();
        using var office = new EmployeesForm(restored, database);
        OpenHidden(office);
        ClickDialog<MaintenanceForm>(Get<Button>(office, "databaseButton"), form =>
        {
            var grid = Get<DataGridView>(form, "grid");
            Assert.True(grid.RowCount > 1);
            Get<TextBox>(form, "search").Text = "Restored by";
            Assert.Equal(1, grid.RowCount);
            Get<TextBox>(form, "search").Clear();
            Snapshot(form, "audit-log");
        });
    });

    [Fact]
    public Task RejectsWrongOrCorruptBackupWithoutChangingLiveData() => RunDesktop(database =>
    {
        var access = new AccessService(database);
        access.CreateFirstAdmin("Manager", "Test1!");
        using var admin = access.SignIn("Manager", "Test1!");
        var file = Path.Combine(Path.GetDirectoryName(database.FilePath)!, "wrong.db");
        Assert.Throws<ArgumentException>(() => admin.RestoreDatabase(database.FilePath));
        new DatabaseService(file).Initialize();
        Assert.Throws<InvalidDataException>(() => admin.RestoreDatabase(file));
        using (var connection = new DtrDatabase(file).OpenConnection())
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "DROP TRIGGER wages_admin";
            cmd.ExecuteNonQuery();
        }
        Assert.Throws<InvalidDataException>(() => admin.RestoreDatabase(file));
        File.WriteAllText(file, "Invalid database");
        Assert.Throws<Microsoft.Data.Sqlite.SqliteException>(() => admin.RestoreDatabase(file));
        Assert.Single(admin.Accounts());
        Assert.False(admin.SignedOut);
    });
}
