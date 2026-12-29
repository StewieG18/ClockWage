using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class EmployeesForm : Form
{
    private readonly OfficeSession session;
    private readonly DatabaseService database;
    private Roster roster = new([], [], []);
    private bool loading;
    private EmployeeRow? Selected => grid.CurrentRow?.Tag as EmployeeRow;

    public EmployeesForm(OfficeSession session, DatabaseService database)
    {
        this.session = session;
        this.database = database;
        InitializeComponent();
        userLabel.Text = session.User.Username;
        roleLabel.Text = session.User.Role.ToString();
        databaseButton.Visible = accountsButton.Visible = session.IsAdmin;
        asOf.Value = OfficeSession.Today.ToDateTime(TimeOnly.MinValue);
        status.Items.AddRange(["Active", "Inactive", "All employees"]);
        status.SelectedIndex = 0;
        Ui.Grid(grid, ("Employee ID", 90), ("Biometric ID", 92), ("Full name", 160),
            ("Department", 108), ("Position", 104), ("Shift", 90), ("Rest day", 90),
            ("Basis", 72), ("Rate (PHP)", 96), ("Status", 72));
        grid.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        search.TextChanged += (_, _) => ApplyFilters();
        department.SelectedIndexChanged += (_, _) => ApplyFilters();
        status.SelectedIndexChanged += (_, _) => ApplyFilters();
        asOf.ValueChanged += (_, _) => RefreshRoster();
        grid.CurrentCellChanged += (_, _) => UpdateButtons();
        Ui.OnEnter(grid, () => EditEmployee(false));
        add.Click += (_, _) => EditEmployee(true);
        edit.Click += (_, _) => EditEmployee(false);
        refresh.Click += (_, _) => RefreshRoster();
        employeesButton.Click += (_, _) => ResetFilters();
        wages.Click += (_, _) => Run(() =>
        {
            using var form = new WagesForm(session, roster, Selected?.Id, Ui.Day(asOf));
            form.ShowDialog(this);
            RefreshRoster(form.SelectedEmployeeId);
        });
        shiftsButton.Click += (_, _) => Run(() =>
        {
            using var form = new ShiftsForm(session);
            form.ShowDialog(this);
            RefreshRoster();
        });
        importButton.Click += (_, _) => Run(() =>
        {
            using var form = new AttendanceImportForm(session);
            form.ShowDialog(this);
        });
        calendarButton.Click += (_, _) => Run(() =>
        {
            using var form = new CalendarForm(session);
            form.ShowDialog(this);
        });
        dtrButton.Click += (_, _) => Run(() =>
        {
            using var form = new DtrForm(session, Selected?.Id);
            form.ShowDialog(this);
        });
        payrollButton.Click += (_, _) => Run(() =>
        {
            using var form = new PayrollForm(session);
            form.ShowDialog(this);
        });
        reportsButton.Click += (_, _) => Run(() =>
        {
            using var form = new ReportsForm(session, Selected?.Id);
            form.ShowDialog(this);
        });
        accountsButton.Click += (_, _) => Run(() =>
        {
            using var form = new AccountsForm(session);
            form.ShowDialog(this);
        });
        databaseButton.Click += (_, _) => Run(() =>
        {
            session.RequireAdmin();
            using var form = new MaintenanceForm(session, database);
            form.ShowDialog(this);
        });
        passwordButton.Click += (_, _) => Run(() =>
        {
            using var form = new CredentialsForm(CredentialAction.ChangePassword, session);
            if (form.ShowDialog(this) == DialogResult.OK) results.Text = "Password changed.";
        });
        logoutButton.Click += (_, _) => DialogResult = DialogResult.Retry;
        RefreshRoster();
    }

    private void Run(Action action)
    {
        if (!session.SignedOut) Ui.Try(this, action);
        if (session.SignedOut) DialogResult = DialogResult.Retry;
    }

    private void UpdateButtons() => edit.Enabled = grid.CurrentRow != null;

    private void RefreshRoster(long? select = null)
    {
        select ??= Selected?.Id;
        Run(() =>
        {
            var oldDepartment = department.SelectedIndex > 0 ? department.Text : null;
            loading = true;
            try
            {
                roster = session.Roster(Ui.Day(asOf));
                department.Items.Clear();
                department.Items.Add("All departments");
                department.Items.AddRange(roster.Departments.ToArray());
                department.SelectedIndex = oldDepartment == null ? 0 :
                    Math.Max(0, department.Items.IndexOf(oldDepartment));
            }
            finally { loading = false; }
            ApplyFilters(select);
        });
    }

    private void ApplyFilters(long? select = null)
    {
        if (loading) return;
        string text = search.Text.Trim();
        bool Match(string? value) => value?.Contains(text, StringComparison.OrdinalIgnoreCase) == true;
        grid.Rows.Clear();
        int index = -1, missing = 0;
        foreach (var emp in roster.Employees)
        {
            var a = emp.Assignment;
            if ((status.SelectedIndex == 0 && !emp.Active) || (status.SelectedIndex == 1 && emp.Active)) continue;
            if (department.SelectedIndex > 0 && a?.Department != department.Text) continue;
            if (!Match(emp.EmployeeNo) && !Match(emp.BiometricId) && !Match(emp.FullName)
                && !Match(a?.Position) && !Match(emp.ShiftName) && !Match(a?.Department)) continue;
            if (emp.Id == select) index = grid.RowCount;
            var row = Ui.AddRow(grid, emp, emp.EmployeeNo, emp.BiometricId, emp.FullName,
                a?.Department ?? "Unassigned", a?.Position, emp.ShiftName,
                a == null ? "" : Ui.Days[a.RestDayIso - 1], emp.Rate?.Type.ToString(),
                emp.Rate == null ? "Not set" : Ui.Php(emp.Rate.Pesos), emp.Active ? "Active" : "Inactive");
            row.Cells[9].Style.ForeColor = emp.Active ? Ui.Success : Ui.Muted;
            if (emp.Rate == null)
            {
                row.Cells[8].Style.ForeColor = Ui.Warning;
                missing++;
            }
        }
        Ui.SelectRow(grid, index);
        UpdateButtons();
        results.Text = grid.RowCount == 0
            ? roster.Employees.Count == 0 ? "No employees yet. Choose New employee to create the first record."
                                         : "No matches. Press Esc to clear filters."
            : $"{grid.RowCount} of {roster.Employees.Count} employees     {missing} without a rate on {asOf.Value:dd MMM yyyy}";
    }

    private void ResetFilters()
    {
        search.Clear();
        status.SelectedIndex = 0;
        if (department.Items.Count > 0) department.SelectedIndex = 0;
        search.Focus();
    }

    private void EditEmployee(bool create) => Run(() =>
    {
        if (!create && Selected == null) return;
        using var form = new EmployeeForm(session, roster, create ? null : Selected, Ui.Day(asOf));
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            ResetFilters();
            if (!form.SavedActive) status.SelectedIndex = 1;
            asOf.Value = form.SavedFrom.ToDateTime(TimeOnly.MinValue);
            RefreshRoster(form.SavedId);
        }
        else RefreshRoster();
    });

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.F: search.Focus(); search.SelectAll(); return true;
            case Keys.Control | Keys.N: EditEmployee(true); return true;
            case Keys.F5: RefreshRoster(); return true;
            case Keys.Escape: ResetFilters(); return true;
            default: return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
