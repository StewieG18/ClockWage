using AutomaticDtr.Models;
using AutomaticDtr.Services;
using AutomaticDtr.UI;
using Xunit;
using static AutomaticDtr.Tests.FormTest;

namespace AutomaticDtr.Tests;

public sealed class PhaseOneFormTests
{
    [Fact]
    public async Task FormsHandleFirstLoginEmployeeEntryRateChangesAndReadOnlyHr()
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            var directory = Directory.CreateTempSubdirectory("AutomaticDtr-Form-");
            try
            {
                try { Exercise(new DatabaseService(Path.Combine(directory.FullName, "test.db"))); }
                finally { directory.Delete(true); }
                done.SetResult();
            }
            catch (Exception ex) { done.SetException(ex); }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        await done.Task.WaitAsync(TimeSpan.FromSeconds(40));
    }

    private static void SubmitCredentials(CredentialsForm form, string name, string image)
    {
        form.ShowInTaskbar = false;
        form.Opacity = 0;
        using var timeout = new System.Windows.Forms.Timer { Interval = 5000 };
        timeout.Tick += (_, _) => form.DialogResult = DialogResult.Cancel;
        Exception? failure = null;
        form.Shown += (_, _) =>
        {
            try
            {
                Get<TextBox>(form, "username").Text = name;
                Assert.True(Get<TextBox>(form, "password").UseSystemPasswordChar);
                Get<TextBox>(form, "password").Text = "Test1!";
                Get<TextBox>(form, "confirm").Text = "Test1!";
                Snapshot(form, image);
                Get<Button>(form, "submit").PerformClick();
            }
            catch (Exception e)
            {
                failure = e;
                form.DialogResult = DialogResult.Cancel;
            }
        };
        timeout.Start();
        var result = form.ShowDialog();
        timeout.Stop();
        Assert.Null(failure);
        Assert.True(result == DialogResult.OK, Get<Label>(form, "error").Text);
    }

    private static void Exercise(DatabaseService db)
    {
        db.Initialize();
        var access = new AccessService(db);
        using var setup = new CredentialsForm(access, true);
        SubmitCredentials(setup, "Office", "setup");
        using var login = new CredentialsForm(access, false);
        SubmitCredentials(login, "Office", "login");
        using var admin = login.SignedIn!;
        Assert.True(admin.IsAdmin);
        using var addUser = new CredentialsForm(CredentialAction.CreateUser, admin);
        SubmitCredentials(addUser, "Personnel", "new-user");
        using var accounts = new AccountsForm(admin);
        OpenHidden(accounts);
        Assert.Equal(2, Get<DataGridView>(accounts, "grid").RowCount);
        Assert.False(Get<Button>(accounts, "toggle").Enabled);
        Ui.SelectRow(Get<DataGridView>(accounts, "grid"), 1);
        Assert.True(Get<Button>(accounts, "toggle").Enabled);
        Assert.True(Get<Button>(accounts, "reset").Enabled);
        Snapshot(accounts, "accounts");

        using var shifts = new ShiftsForm(admin);
        OpenHidden(shifts);
        Get<TextBox>(shifts, "shiftName").Text = "Day";
        Get<Button>(shifts, "addBreak").PerformClick();
        Snapshot(shifts, "shifts");
        Get<Button>(shifts, "create").PerformClick();
        Assert.NotNull(shifts.CreatedId);
        var today = OfficeSession.Today;
        using var list = new EmployeesForm(admin, db);
        OpenHidden(list);
        ClickDialog<WagesForm>(Get<Button>(list, "wages"), empty =>
        {
            Assert.False(Get<Panel>(empty, "entry").Visible);
            Snapshot(empty, "empty-wages");
            ClickDialog<EmployeeForm>(Get<Button>(empty, "newEmployee"), add =>
            {
                Get<TextBox>(add, "employeeNo").Text = "E-0001";
                Get<TextBox>(add, "biometric").Text = "0041";
                Get<TextBox>(add, "fullName").Text = "Ana de la Cruz";
                Get<ComboBox>(add, "department").Text = "Operations";
                Get<TextBox>(add, "position").Text = "Office clerk";
                Get<ComboBox>(add, "shift").SelectedIndex = 0;
                Get<ComboBox>(add, "rest").SelectedIndex = 6;
                Get<CheckBox>(add, "setRate").Checked = true;
                Get<TextBox>(add, "amount").Text = "675.25";
                Snapshot(add, "new-employee");
                Get<Button>(add, "save").PerformClick();
                Assert.True(add.SavedId > 0, Get<Label>(add, "error").Text);
            });
            Assert.NotNull(empty.SelectedEmployeeId);
            Assert.True(Get<Panel>(empty, "entry").Visible);
            Assert.Equal(1, Get<DataGridView>(empty, "grid").RowCount);
        });
        Assert.True(Get<Button>(list, "accountsButton").Visible);
        var grid = Get<DataGridView>(list, "grid");
        Assert.Equal("675.25", grid.Rows[0].Cells[8].Value);
        Assert.True(Get<Button>(list, "edit").Enabled);
        Assert.True(Get<Button>(list, "importButton").Enabled);
        Snapshot(list, "employees");
        Get<TextBox>(list, "search").Text = "unknown";
        Assert.Equal(0, grid.RowCount);
        Assert.False(Get<Button>(list, "edit").Enabled);
        ClickDialog<WagesForm>(Get<Button>(list, "wages"), filtered =>
        {
            Assert.Null(filtered.SelectedEmployeeId);
            Get<ComboBox>(filtered, "employeePicker").SelectedIndex = 0;
            Assert.NotNull(filtered.SelectedEmployeeId);
            Assert.Equal(1, Get<DataGridView>(filtered, "grid").RowCount);
        });
        Get<TextBox>(list, "search").Text = "0041";
        Assert.Equal(1, grid.RowCount);
        list.Size = list.MinimumSize;
        Assert.True(Get<TextBox>(list, "search").Width > 160);
        Snapshot(list, "employees-small");

        var employee = Assert.Single(admin.Roster(today).Employees);
        ClickDialog<WagesForm>(Get<Button>(list, "wages"), wages =>
        {
            Assert.Equal(employee.Id, wages.SelectedEmployeeId);
            Get<DateTimePicker>(wages, "effective").Value = today.AddDays(1).ToDateTime(TimeOnly.MinValue);
            Get<TextBox>(wages, "amount").Text = "710.90";
            Get<Button>(wages, "save").PerformClick();
            Assert.Equal(2, Get<DataGridView>(wages, "grid").RowCount);
            Snapshot(wages, "wages");
        });

        using var hr = access.SignIn("Personnel", "Test1!");
        Assert.False(hr.IsAdmin);
        using var hrList = new EmployeesForm(hr, db);
        OpenHidden(hrList);
        Assert.False(Get<Button>(hrList, "accountsButton").Visible);
        Assert.False(Get<Button>(hrList, "databaseButton").Visible);
        Assert.True(Get<Button>(hrList, "importButton").Enabled);
        using var hrAdd = new EmployeeForm(hr, hr.Roster(today), null, today);
        OpenHidden(hrAdd);
        Assert.False(Get<Panel>(hrAdd, "ratePanel").Visible);
        using var hrPay = new WagesForm(hr, hr.Roster(today), employee.Id, today);
        OpenHidden(hrPay);
        Assert.False(Get<Button>(hrPay, "save").Visible);
        Assert.Equal(2, Get<DataGridView>(hrPay, "grid").RowCount);
        Snapshot(hrPay, "hr-wages");
        using var hrEdit = new EmployeeForm(hr, hr.Roster(today), employee, today);
        OpenHidden(hrEdit);
        Assert.Equal(0, Get<ComboBox>(hrEdit, "shift").SelectedIndex);
        Assert.Equal(6, Get<ComboBox>(hrEdit, "rest").SelectedIndex);
        Get<CheckBox>(hrEdit, "active").Checked = false;
        Get<TextBox>(hrEdit, "position").Text = "Supervisor";
        Get<Button>(hrEdit, "save").PerformClick();
        Assert.Equal(employee.Id, hrEdit.SavedId);
        Get<Button>(hrList, "refresh").PerformClick();
        Assert.Equal(0, Get<DataGridView>(hrList, "grid").RowCount);
        Get<ComboBox>(hrList, "status").SelectedIndex = 1;
        var inactive = Get<DataGridView>(hrList, "grid");
        Assert.Equal(1, inactive.RowCount);
        Assert.Equal("Supervisor", inactive.Rows[0].Cells[4].Value);
        Assert.Equal("675.25", inactive.Rows[0].Cells[8].Value);
        Get<DateTimePicker>(hrList, "asOf").Value = today.AddDays(1).ToDateTime(TimeOnly.MinValue);
        Assert.Equal("710.90", inactive.Rows[0].Cells[8].Value);
    }
}
