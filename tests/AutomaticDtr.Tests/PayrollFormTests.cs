using AutomaticDtr.Models;
using AutomaticDtr.Services;
using AutomaticDtr.UI;
using Xunit;
using static AutomaticDtr.Tests.FormTest;

namespace AutomaticDtr.Tests;

public sealed class PayrollFormTests
{
    [Fact]
    public Task PayrollSidebarRulesDraftAdjustmentsAndLockedView() => RunDesktop(database =>
    {
        var access = new AccessService(database);
        access.CreateFirstAdmin("Manager", "Test1!");
        using var admin = access.SignIn("Manager", "Test1!");
        admin.CreateAccount("Personnel", "Staff2!", UserRole.HR);
        using var hr = access.SignIn("Personnel", "Staff2!");
        long id = DtrTests.CreateEmployee(hr);
        DtrTests.ImportSample(hr);
        var monday = DtrTests.Monday;
        admin.AddWage(id, new(monday, RateType.Daily, 800));
        var wed = monday.AddDays(2);
        hr.CorrectDtr(hr.PreviewDtr(id, wed, wed).Days.Single(), DtrAction.ReplaceTimes, "Verified",
            wed.ToDateTime(new(8, 0)), wed.ToDateTime(new(17, 0)));
        using var office = new EmployeesForm(admin, database);
        OpenHidden(office);
        ClickDialog<PayrollForm>(Get<Button>(office, "payrollButton"), form =>
        {
            Assert.False(Get<Button>(form, "finalize").Enabled);
            ClickDialog<PayRulesForm>(Get<Button>(form, "settings"), editor =>
            {
                var props = Get<PropertyGrid>(editor, "values");
                var rules = Assert.IsType<PayRules>(props.SelectedObject);
                Assert.Equal(260, rules.RegularRest);
                rules.MonthlyDivisor = 22;
                props.Refresh();
                Snapshot(editor, "pay-rules");
                Get<Button>(editor, "save").PerformClick();
                Assert.Equal(DialogResult.OK, editor.DialogResult);
            });
            Assert.Equal(22, admin.PayRuleHistory()[0].MonthlyDivisor);
            ClickDialog<CutoffForm>(Get<Button>(form, "create"), editor =>
            {
                Get<DateTimePicker>(editor, "start").Value = monday.ToDateTime(TimeOnly.MinValue);
                Get<DateTimePicker>(editor, "end").Value = monday.AddDays(6).ToDateTime(TimeOnly.MinValue);
                Get<Button>(editor, "save").PerformClick();
                Assert.Equal(DialogResult.OK, editor.DialogResult);
            });
            var staff = Get<DataGridView>(form, "staff");
            Assert.Equal(1, staff.RowCount);
            Assert.True(Get<Button>(form, "finalize").Enabled);
            ClickDialog<PayItemForm>(Get<Button>(form, "issue"), editor =>
            {
                Get<DateTimePicker>(editor, "issued").Value = monday.ToDateTime(TimeOnly.MinValue);
                Get<TextBox>(editor, "amount").Text = "500";
                Get<Button>(editor, "save").PerformClick();
                Assert.Equal(DialogResult.OK, editor.DialogResult);
            });
            ClickDialog<PayItemForm>(Get<Button>(form, "add"), editor =>
            {
                Get<ComboBox>(editor, "kind").SelectedItem = "Advance Repayment";
                Get<TextBox>(editor, "description").Text = "First installment";
                Get<TextBox>(editor, "amount").Text = "600";
                Get<Button>(editor, "save").PerformClick();
                Assert.Contains("balance", Get<Label>(editor, "error").Text);
                Get<TextBox>(editor, "amount").Text = "100";
                Get<Button>(editor, "save").PerformClick();
                Assert.Equal(DialogResult.OK, editor.DialogResult);
            });
            Assert.Equal("400.00", Get<DataGridView>(form, "advances")[3, 0].Value);
            Assert.Equal("4,100.00", staff[5, 0].Value);
            Snapshot(form, "payroll");
            var period = hr.Cutoffs().Single();
            hr.FinalizePayroll(hr.ReviewPayroll(period.Id));
            Get<Button>(form, "refresh").PerformClick();
            Assert.False(Get<Button>(form, "finalize").Enabled);
            Assert.False(Get<Button>(form, "add").Enabled);
            Assert.Equal("Finalized", staff[6, 0].Value);
            form.Size = form.MinimumSize;
            Snapshot(form, "payroll-final");
        });
        using var personnel = new PayrollForm(hr);
        OpenHidden(personnel);
        Assert.False(Get<Button>(personnel, "settings").Visible);
        Assert.Equal("4,100.00", Get<DataGridView>(personnel, "staff")[5, 0].Value);
    });
}
