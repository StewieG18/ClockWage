using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class EmployeeForm : Form
{
    private readonly OfficeSession session;
    private readonly EmployeeRow? original;
    public long SavedId { get; private set; }
    public bool SavedActive => active.Checked;
    public DateOnly SavedFrom => Ui.Day(effective);

    public EmployeeForm(OfficeSession session, Roster roster, EmployeeRow? employee, DateOnly asOf)
    {
        this.session = session;
        original = employee;
        InitializeComponent();
        department.Items.AddRange(roster.Departments.ToArray());
        rest.Items.AddRange(Ui.Days);
        rateType.DataSource = Enum.GetValues<RateType>();
        effective.Value = asOf.ToDateTime(TimeOnly.MinValue);
        ratePanel.Visible = employee == null && session.IsAdmin;
        rateNote.Visible = employee != null || !session.IsAdmin;
        rateNote.Text = session.IsAdmin
            ? "Use Wage history on the Employees page to add a new effective rate."
            : "An Admin manages wages. You can save the employee’s details and assignment.";
        rateType.Enabled = amount.Enabled = false;
        setRate.CheckedChanged += (_, _) => rateType.Enabled = amount.Enabled = setRate.Checked;
        if (employee != null)
        {
            heading.Text = "Edit employee";
            employeeNo.Text = employee.EmployeeNo;
            biometric.Text = employee.BiometricId;
            fullName.Text = employee.FullName;
            active.Checked = employee.Active;
            if (employee.Assignment is { } a)
            {
                department.Text = a.Department;
                position.Text = a.Position;
                rest.SelectedIndex = a.RestDayIso - 1;
                assignmentLabel.Text = $"Assignment   ·   Current selection effective {a.From:dd MMM yyyy}";
            }
        }
        LoadShifts(roster.Shifts, employee?.Assignment?.ShiftId);
        addShift.Click += (_, _) => Ui.Try(this, () =>
        {
            using var form = new ShiftsForm(session);
            var oldId = (shift.SelectedItem as Shift)?.Id;
            form.ShowDialog(this);
            LoadShifts(session.Shifts(), form.CreatedId ?? oldId);
        });
        save.Click += SaveEmployee;
    }

    private void LoadShifts(IReadOnlyList<Shift> items, long? selectId)
    {
        shift.DisplayMember = nameof(Shift.Display);
        shift.DataSource = items.ToList();
        shift.SelectedIndex = items.ToList().FindIndex(item => item.Id == selectId);
        if (items.Count == 0)
            error.Text = "Choose New shift to create the first schedule.";
        else error.Text = "";
    }

    private void SaveEmployee(object? sender, EventArgs e)
    {
        try
        {
            if (shift.SelectedItem is not Shift selectedShift)
                throw new ArgumentException("Choose a shift or use New shift to create one.");
            var assignment = new Assignment(SavedFrom, department.Text.Trim(), position.Text.Trim(),
                selectedShift.Id, rest.SelectedIndex + 1);
            // Editing only the person's details must not create a new assignment.
            if (original?.Assignment is { } existing && assignment with { From = existing.From } == existing)
                assignment = existing;
            var employee = new EmployeeEdit(employeeNo.Text, biometric.Text, fullName.Text,
                active.Checked, assignment);
            Wage? initial = setRate.Checked ? Ui.ReadRate(effective, rateType, amount) : null;
            SavedId = session.SaveEmployee(original?.Id, employee, initial);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { error.Text = ex.Message; }
    }
}
