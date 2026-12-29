using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class PayrollForm : Form
{
    private readonly OfficeSession session;
    private Payroll? payroll;
    private bool loading;
    private Payslip? Selected => staff.CurrentRow?.Tag as Payslip;
    private bool Editing => payroll is { Period.Locked: false };
    private long PeriodId => payroll!.Period.Id;
    private static readonly Color Error = Color.FromArgb(179, 38, 30);

    public PayrollForm(OfficeSession session)
    {
        this.session = session;
        InitializeComponent();
        settings.Visible = session.IsAdmin;
        filter.Items.AddRange(["All employees", "Needs review", "Ready"]);
        filter.SelectedIndex = 0;
        Ui.Grid(staff, ("ID", 76), ("Employee", 140), ("Department", 110), ("Gross (PHP)", 106),
            ("Deductions", 104), ("Net (PHP)", 108), ("Review", 310));
        Ui.Grid(lines, ("Payslip item", 132), ("Description", 208), ("Earnings", 98), ("Deduct", 92));
        Ui.Grid(advances, ("ID", 48), ("Issued", 102), ("Principal", 98), ("Available", 104));
        foreach (var (grid, start, end) in new[] { (staff, 3, 5), (lines, 2, 3), (advances, 2, 3) })
            for (int i = start; i <= end; i++)
                grid.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        cutoff.SelectedIndexChanged += (_, _) => { if (!loading) Run(() => LoadPeriod()); };
        staff.CurrentCellChanged += (_, _) => { if (!loading) Run(Details); };
        search.TextChanged += (_, _) => Run(() => ShowStaff(Selected?.Employee.Id));
        filter.SelectedIndexChanged += (_, _) => Run(() => ShowStaff(Selected?.Employee.Id));
        lines.CurrentCellChanged += (_, _) => Buttons();
        advances.CurrentCellChanged += (_, _) => Buttons();
        available.SelectedIndexChanged += (_, _) => Buttons();
        refresh.Click += (_, _) => Reload();
        statutory.Click += (_, _) => Run(() =>
        {
            var selected = Selected;
            using var form = new StatutoryForm(session, payroll?.Period, selected);
            if (form.ShowDialog(this) == DialogResult.OK) LoadPeriod(selected?.Employee.Id);
        });
        create.Click += (_, _) => Run(() =>
        {
            using var form = new CutoffForm(session);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                search.Clear();
                filter.SelectedIndex = 0;
                Reload(form.CreatedId);
            }
        });
        settings.Click += (_, _) => Run(() =>
        {
            using var form = new PayRulesForm(session);
            if (form.ShowDialog(this) == DialogResult.OK) Reload();
        });
        delete.Click += (_, _) => Run(() =>
        {
            if (Editing && Confirm($"Delete {payroll!.Period} and its adjustments? Issued advances stay on file."))
            {
                session.RemoveFromDraft(PeriodId, null);
                Reload();
            }
        });
        include.Click += (_, _) => Run(() =>
        {
            if (available.SelectedItem is not Payee p) return;
            session.IncludePayee(PeriodId, p.Id);
            search.Clear();
            filter.SelectedIndex = 0;
            LoadPeriod(p.Id);
        });
        exclude.Click += (_, _) => Run(() =>
        {
            if (Selected == null || !Confirm($"Remove {Selected.Employee.Name} and their adjustments from this draft?")) return;
            session.RemoveFromDraft(PeriodId, Selected.Employee.Id);
            LoadPeriod();
        });
        add.Click += (_, _) => EditItem(false);
        issue.Click += (_, _) => EditItem(true);
        remove.Click += (_, _) => Run(() =>
        {
            if (Selected == null || lines.CurrentRow?.Tag is not PayItem item ||
                !Confirm($"Remove the {item.Category} of PHP {Ui.Php(item.Amount)}?")) return;
            session.RemoveAdjustment(PeriodId, Selected.Employee.Id, item);
            LoadPeriod(Selected.Employee.Id);
        });
        voidAdvance.Click += (_, _) => Run(() =>
        {
            if (Selected == null || advances.CurrentRow?.Tag is not Advance advance ||
                !Confirm($"Void unused advance #{advance.Id} for PHP {Ui.Php(advance.Principal)}?")) return;
            session.VoidAdvance(Selected.Employee.Id, advance);
            Details();
        });
        finalize.Click += (_, _) => Run(() =>
        {
            if (payroll == null || !payroll.Ready) return;
            int absences = payroll.Slips.Sum(s => s.Days.Count(d => d.Attendance.Status == "Absent"));
            string text = $"Finalize {payroll.Period.From:dd MMM yyyy} – {payroll.Period.Through:dd MMM yyyy}?\n\n" +
                $"All {payroll.Slips.Count} included employees, including filtered rows\n" +
                $"Absent days across the cutoff   {absences}\n" +
                $"Total net PHP {Ui.Php(payroll.Slips.Sum(s => s.Net))}\n\nThis permanently locks these payslips and DTRs.";
            if (!payroll.AutomaticDeductions) text += "\n\nAutomatic statutory deductions are off for this cutoff.";
            if (!Confirm(text)) return;
            session.FinalizePayroll(payroll);
            Reload(PeriodId);
        });
        Reload();
    }

    private bool Confirm(string text) => MessageBox.Show(this, text, "Automatic DTR", MessageBoxButtons.YesNo,
        MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    private void EditItem(bool cash) => Run(() =>
    {
        if (Selected == null || !Editing) return;
        using var form = new PayItemForm(session, payroll!.Period, Selected.Employee, cash);
        if (form.ShowDialog(this) == DialogResult.OK) LoadPeriod(Selected.Employee.Id);
    });

    private void Run(Action action)
    {
        try { action(); }
        catch (Exception ex) { message.ForeColor = Error; message.Text = ex.Message; }
        if (session.SignedOut) DialogResult = DialogResult.Cancel;
    }

    private void Reload(long? period = null) => Run(() =>
    {
        period ??= payroll?.Period.Id;
        var periods = session.Cutoffs();
        loading = true;
        try
        {
            cutoff.Items.Clear();
            cutoff.Items.AddRange(periods.ToArray());
            if (periods.Count > 0) cutoff.SelectedItem = periods.FirstOrDefault(p => p.Id == period) ?? periods[0];
        }
        finally { loading = false; }
        LoadPeriod(Selected?.Employee.Id);
    });

    private void LoadPeriod(long? employee = null)
    {
        payroll = null;
        available.Items.Clear();
        ShowStaff(null);
        if (cutoff.SelectedItem is not Cutoff choice) return;
        payroll = session.ReviewPayroll(choice.Id);
        if (Editing)
        {
            var included = payroll.Slips.Select(s => s.Employee.Id).ToHashSet();
            foreach (var e in session.Roster(choice.Through).Employees.Where(e => !included.Contains(e.Id) && e.Assignment != null))
                available.Items.Add(new Payee(e.Id, e.EmployeeNo, e.FullName, e.Assignment!.Department, e.Assignment.Position));
            if (available.Items.Count > 0) available.SelectedIndex = 0;
        }
        ShowStaff(employee);
    }

    private void ShowStaff(long? employee)
    {
        loading = true;
        var slips = payroll?.Slips ?? [];
        try
        {
            staff.Rows.Clear();
            int target = 0;
            foreach (var s in slips)
            {
                if ((filter.SelectedIndex == 1 && s.Ready) || (filter.SelectedIndex == 2 && !s.Ready)) continue;
                if (!$"{s.Employee} {s.Employee.Department}".Contains(search.Text.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
                if (s.Employee.Id == employee) target = staff.RowCount;
                var row = Ui.AddRow(staff, s, s.Employee.Number, s.Employee.Name, s.Employee.Department, Ui.Php(s.Gross),
                    Ui.Php(s.Deductions), Ui.Php(s.Net), !s.Ready ? s.Problem : Editing ? "Ready" : "Finalized");
                row.Cells[6].Style.ForeColor = s.Ready ? Ui.Success : Error;
                row.Cells[6].ToolTipText = string.Join(Environment.NewLine, s.Issues);
            }
            Ui.SelectRow(staff, target);
        }
        finally { loading = false; }
        string count = slips.Count == 1 ? "1 employee" : $"{slips.Count} employees";
        summary.Text = $"Cutoff   ·   {count}   ·   {slips.Count(s => !s.Ready)} to review   ·   Net PHP {Ui.Php(slips.Sum(s => s.Net))}";
        Details();
    }

    private void Details()
    {
        lines.Rows.Clear();
        advances.Rows.Clear();
        identity.Text = net.Text = "";
        var s = Selected;
        if (s != null)
        {
            identity.Text = $"Payslip    ·    {s.Employee}    ·    {s.Employee.Position}";
            net.Text = $"Gross {Ui.Php(s.Gross)}     Less {Ui.Php(s.Deductions)}     Net PHP {Ui.Php(s.Net)}";
            foreach (var line in s.Items)
                Ui.AddRow(lines, line, line.Automatic ? "Automatic" : line.Category, line.Description, line.Deduct ? "" : Ui.Php(line.Amount),
                    line.Deduct ? Ui.Php(line.SignedAmount) : "");
            foreach (var advance in session.Advances(s.Employee.Id))
                Ui.AddRow(advances, advance, advance.Id, advance.Issued.ToString("dd MMM yyyy"),
                    Ui.Php(advance.Principal), Ui.Php(advance.Remaining));
        }
        bool manual = payroll is { AutomaticDeductions: false };
        statutory.Text = manual && session.IsAdmin && Editing ? "Set up &deductions…" : "Statutory &deductions…";
        message.ForeColor = s is { Ready: false } ? Error : manual && Editing ? Ui.Warning : Ui.Muted;
        message.Text = payroll == null ? "Choose New cutoff to start payroll."
            : !Editing ? "Finalized. The payslip is locked. Advance balances reflect all current cutoffs."
            : payroll.Slips.Count == 0 ? "Choose an employee and click Include."
            : s == null ? "No matching employees. Check search and status."
            : !s.Ready ? $"{s.Problem}   Amounts are provisional. Correct the issue and refresh."
            : payroll.Period.Through > OfficeSession.Today ? "This cutoff includes future work dates."
            : manual ? "Manual deductions. An Admin can activate automatic SSS, PhilHealth, Pag-IBIG and tax in Statutory deductions."
            : "Draft amounts use current DTRs and effective rates. Review all employees before finalizing.";
        Buttons();
    }

    private void Buttons()
    {
        delete.Enabled = Editing;
        available.Enabled = include.Enabled = Editing && available.SelectedItem != null;
        exclude.Enabled = add.Enabled = issue.Enabled = Editing && Selected != null;
        remove.Enabled = Editing && lines.CurrentRow?.Tag is PayItem { Manual: true };
        voidAdvance.Enabled = Editing && advances.CurrentRow?.Tag is Advance a && a.Principal == a.Remaining;
        finalize.Enabled = payroll?.Ready == true;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F5) { Reload(); return true; }
        if (keyData == (Keys.Control | Keys.F)) { search.Focus(); search.SelectAll(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
