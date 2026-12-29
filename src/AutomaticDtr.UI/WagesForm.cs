using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class WagesForm : Form
{
    private readonly OfficeSession session;
    private readonly DateOnly asOf;
    private IReadOnlyList<WageEntry> history = [];
    private sealed record Choice(EmployeeRow Row)
    {
        public override string ToString() =>
            $"{Row.EmployeeNo}    {Row.FullName}" + (Row.Active ? "" : "    (Inactive)");
    }
    private EmployeeRow? Selected => (employeePicker.SelectedItem as Choice)?.Row;
    public long? SelectedEmployeeId => Selected?.Id;

    public WagesForm(OfficeSession session, Roster roster, long? selectedId, DateOnly asOf)
    {
        this.session = session;
        this.asOf = asOf;
        InitializeComponent();
        rateType.DataSource = Enum.GetValues<RateType>();
        Ui.Grid(grid, ("Effective", 104), ("Basis", 84), ("Rate (PHP)", 108), ("Status", 106),
            ("Recorded by", 110), ("Recorded (PH)", 148));
        grid.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        if (!session.IsAdmin) grid.Height = entry.Bottom - grid.Top;
        info.Text = session.IsAdmin ? "Each save adds a version. The latest entry for the same date takes precedence."
                                    : "Read only. An Admin can add or correct a rate.";
        save.Click += SaveRate;
        newEmployee.Click += (_, _) => Ui.Try(this, () =>
        {
            using var form = new EmployeeForm(session, roster, null, asOf);
            if (form.ShowDialog(this) != DialogResult.OK) return;
            Populate(session.Roster(asOf), form.SavedId);
            effective.Value = form.SavedFrom.ToDateTime(TimeOnly.MinValue);
        });
        employeePicker.SelectedIndexChanged += (_, _) => Ui.Try(this, SelectEmployee);
        Populate(roster, selectedId);
    }

    private void Populate(Roster roster, long? selectedId)
    {
        bool empty = roster.Employees.Count == 0;
        employee.Visible = employeePicker.Visible = grid.Visible = info.Visible = !empty;
        newEmployee.Visible = empty;
        employeePicker.Items.Clear();
        int index = -1;
        foreach (var row in roster.Employees)
        {
            int added = employeePicker.Items.Add(new Choice(row));
            if (row.Id == selectedId) index = added;
        }
        if (index >= 0) employeePicker.SelectedIndex = index;
        else SelectEmployee();
    }

    private void SelectEmployee()
    {
        // Never carry a draft amount or another employee's history across selections.
        grid.Rows.Clear();
        history = [];
        entry.Visible = false;
        error.Text = "";
        amount.Clear();
        asOfLabel.Text = employeePicker.Items.Count == 0
            ? "No employees yet. Create an employee to start their wage history."
            : "Select an employee to view their wage history.";
        if (Selected is not { } row) return;
        effective.Value = asOf.ToDateTime(TimeOnly.MinValue);
        rateType.SelectedItem = row.Rate?.Type ?? RateType.Daily;
        LoadRates(row.Id);
        entry.Visible = session.IsAdmin;
    }

    private void LoadRates(long employeeId)
    {
        history = session.WageHistory(employeeId);
        var applicable = history.FirstOrDefault(entry => entry.Rate.From <= asOf);
        asOfLabel.Text = applicable == null ? $"No rate set for {asOf:dd MMM yyyy}"
            : $"Rate on {asOf:dd MMM yyyy}     PHP {Ui.Php(applicable.Rate.Pesos)}     {applicable.Rate.Type}";
        grid.Rows.Clear();
        var dates = new HashSet<DateOnly>();
        foreach (var item in history)
        {
            var rate = item.Rate;
            string label = !dates.Add(rate.From) ? "Superseded"
                : rate.From > asOf ? "Scheduled" : item == applicable ? "Applicable" : "Previous";
            var row = Ui.AddRow(grid, item, rate.From.ToString("dd MMM yyyy"), rate.Type,
                Ui.Php(rate.Pesos), label, item.Author, item.RecordedUtc.AddHours(8).ToString("dd MMM yyyy HH:mm"));
            row.Cells[3].Style.ForeColor = item == applicable ? Ui.Success : Ui.Muted;
        }
    }

    private void SaveRate(object? sender, EventArgs e)
    {
        if (SelectedEmployeeId is not long employeeId) return;
        try
        {
            var rate = Ui.ReadRate(effective, rateType, amount);
            if (history.Any(old => old.Rate.From == rate.From) &&
                MessageBox.Show(this, $"Use this new rate from {rate.From:dd MMM yyyy}? The previous version will remain in history.",
                    "Existing rate for this date", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            session.AddWage(employeeId, rate);
            amount.Clear();
            error.Text = "";
            LoadRates(employeeId);
        }
        catch (Exception ex) { error.Text = ex.Message; }
    }
}
