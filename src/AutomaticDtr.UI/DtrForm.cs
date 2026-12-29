using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class DtrForm : Form
{
    private readonly OfficeSession session;
    private Roster roster = new([], [], []);
    private DtrSheet? sheet;
    private bool loading;
    private EmployeeRow? Employee => employees.CurrentRow?.Tag as EmployeeRow;
    private DtrDay? Selected => records.CurrentRow?.Tag as DtrDay;
    private static readonly Color Error = Color.FromArgb(179, 38, 30);

    public DtrForm(OfficeSession session, long? employeeId)
    {
        this.session = session;
        InitializeComponent();
        var today = OfficeSession.Today.ToDateTime(TimeOnly.MinValue);
        from.Value = new DateTime(today.Year, today.Month, 1);
        through.Value = today;
        filter.Items.AddRange(["All days", "Incomplete", "Absent", "Late", "Undertime", "Overtime",
            "Night work", "Leave", "Off", "Corrected", "Unsaved", "Locked"]);
        filter.SelectedIndex = 0;
        Ui.Grid(employees, ("ID", 66), ("Employee", 130));
        Ui.Grid(records, ("Work date", 99), ("Day type", 140), ("Status", 90), ("In", 71), ("Out", 71),
            ("Worked", 68), ("Break", 56), ("Late", 49), ("Under", 56), ("OT", 48), ("Night", 55), ("Record", 84));
        for (int i = 5; i <= 10; i++)
            records.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        records.Columns[8].ToolTipText = "Undertime";
        records.Columns[9].ToolTipText = "Overtime included in worked time";
        records.Columns[10].ToolTipText = "Night hours included in worked time";
        ReloadRoster(employeeId, true);
        search.TextChanged += (_, _) => FilterEmployees(Employee?.Id);
        inactive.CheckedChanged += (_, _) => FilterEmployees(Employee?.Id);
        department.SelectedIndexChanged += (_, _) => FilterEmployees(Employee?.Id);
        through.ValueChanged += (_, _) =>
        {
            if (Ui.Day(through) < Ui.Day(from))
            {
                loading = true;
                try { from.Value = through.Value; }
                finally { loading = false; }
            }
            ReloadRoster(Employee?.Id);
        };
        from.ValueChanged += (_, _) =>
        {
            if (Ui.Day(from) > Ui.Day(through)) through.Value = from.Value;
            else Preview();
        };
        filter.SelectedIndexChanged += (_, _) => Display(Selected?.Record.Date);
        employees.CurrentCellChanged += (_, _) => Preview();
        records.CurrentCellChanged += (_, _) => Details();
        refresh.Click += (_, _) => ReloadRoster(Employee?.Id);
        generate.Click += (_, _) => Generate();
        review.Click += (_, _) => Review();
        Ui.OnEnter(records, Review);
        ActiveControl = employees;
    }

    private void Report(string text, Color? color = null)
    {
        message.ForeColor = color ?? Ui.Muted;
        message.Text = text;
        if (session.SignedOut) DialogResult = DialogResult.Cancel;
    }

    private void ReloadRoster(long? id, bool first = false)
    {
        loading = true;
        var old = department.SelectedIndex > 0 ? department.Text : null;
        try
        {
            roster = session.Roster(Ui.Day(through));
            if (first) inactive.Checked = roster.Employees.Any(e => e.Id == id && !e.Active);
            department.Items.Clear();
            department.Items.Add("All departments");
            department.Items.AddRange(roster.Departments.ToArray());
            department.SelectedIndex = old == null ? 0 : Math.Max(0, department.Items.IndexOf(old));
        }
        catch (Exception ex)
        {
            sheet = null;
            employees.Rows.Clear();
            roster = new([], [], []);
            Display(null);
            Report(ex.Message, Error);
            return;
        }
        finally { loading = false; }
        FilterEmployees(id);
    }

    private void FilterEmployees(long? id)
    {
        if (loading) return;
        loading = true;
        try
        {
            string text = search.Text.Trim();
            bool Match(string s) => s.Contains(text, StringComparison.OrdinalIgnoreCase);
            employees.Rows.Clear();
            int target = 0;
            foreach (var emp in roster.Employees)
            {
                if (!inactive.Checked && !emp.Active) continue;
                if (department.SelectedIndex > 0 && emp.Assignment?.Department != department.Text) continue;
                if (!Match(emp.EmployeeNo) && !Match(emp.BiometricId) && !Match(emp.FullName)) continue;
                if (emp.Id == id) target = employees.Rows.Count;
                var row = Ui.AddRow(employees, emp, emp.EmployeeNo, emp.FullName);
                if (!emp.Active) row.DefaultCellStyle.ForeColor = Ui.Muted;
            }
            Ui.SelectRow(employees, target);
        }
        finally { loading = false; }
        Preview();
    }

    private void Preview(DateOnly? select = null)
    {
        if (loading) return;
        select ??= Selected?.Record.Date;
        sheet = null;
        try
        {
            if (Employee != null) sheet = session.PreviewDtr(Employee.Id, Ui.Day(from), Ui.Day(through));
            Display(select);
        }
        catch (Exception ex)
        {
            sheet = null;
            Display(null);
            Report(ex.Message, Error);
        }
    }

    private bool VisibleDay(DtrDay day)
    {
        var r = day.Record;
        return filter.Text switch
        {
            "All days" => true, "Late" => r.Late > 0, "Undertime" => r.Undertime > 0,
            "Overtime" => r.Overtime > 0, "Night work" => r.Night > 0, "Corrected" => day.Corrected,
            "Leave" => r.Status is "Paid Leave" or "Unpaid Leave", "Unsaved" => day.NeedsSave,
            "Locked" => day.Locked, _ => r.Status == filter.Text
        };
    }

    private static string Duration(int minutes) => $"{minutes / 60}:{minutes % 60:00}";
    private static string Nonzero(int minutes) => minutes > 0 ? Duration(minutes) : "–";
    private static string Source(DtrDay day) => day.Locked ? "Locked" : day.Record.Status == "Pending" ? "Pending"
        : day.NeedsSave ? "Preview" : day.Corrected ? "Corrected" : "Saved";

    private void Display(DateOnly? select)
    {
        var days = sheet?.Days ?? [];
        var visible = days.Where(VisibleDay).ToList();
        int target = 0;
        records.Rows.Clear();
        foreach (var day in visible)
        {
            var r = day.Record;
            if (r.Date == select) target = records.RowCount;
            string Stamp(DateTime? stamp) => stamp is DateTime value
                ? value.ToString("HH:mm") + ((DateOnly.FromDateTime(value).DayNumber - r.Date.DayNumber) switch
                {
                    1 => " +1", -1 => " -1", 0 => "", _ => " +2"
                }) : "–";
            var row = Ui.AddRow(records, day, r.Date.ToString("ddd dd MMM", Ui.Philippine),
                r.RestDay && r.DayType == CalendarDayType.Ordinary ? "Rest day" : r.DayType.Label(),
                r.Status, Stamp(r.TimeIn), Stamp(r.TimeOut), r.Status == "Present" ? Duration(r.Worked) : "–",
                Nonzero(r.Breaks), Nonzero(r.Late), Nonzero(r.Undertime), Nonzero(r.Overtime),
                Nonzero(r.Night), Source(day));
            row.Cells[0].ToolTipText = r.Date.ToString("dddd, dd MMMM yyyy", Ui.Philippine);
            row.Cells[1].Style.BackColor = CalendarColors.For(r.DayType);
            row.Cells[1].ToolTipText = (r.RestDay ? "Rest day   " : "") + day.CalendarNote;
            row.Cells[2].Style.ForeColor = r.Status switch
            {
                "Absent" => Error, "Incomplete" => Ui.Warning, "Present" => Ui.Success, _ => Ui.Muted
            };
            if (r.Late > 0) row.Cells[7].Style.ForeColor = Ui.Warning;
            if (r.Undertime > 0) row.Cells[8].Style.ForeColor = Ui.Warning;
        }
        Ui.SelectRow(records, target);
        employeeTitle.Text = Employee == null ? "No employee selected" :
            $"{Employee.FullName}    ·    {Employee.EmployeeNo}" + (Employee.Active ? "" : "    ·    Inactive");
        int changes = days.Count(d => d.NeedsSave);
        generate.Enabled = changes > 0 && visible.Count > 0;
        summary.Text = $"{visible.Count} of {days.Count} days shown     •     {changes} unsaved";
        int Total(Func<DtrRecord, int> field) => visible.Sum(d => field(d.Record));
        totals.Text = $"Shown    {Duration(Total(r => r.Worked))} worked     {Duration(Total(r => r.Late))} late" +
            $"     {Duration(Total(r => r.Undertime))} undertime     {Duration(Total(r => r.Overtime))} OT" +
            $"     {Duration(Total(r => r.Night))} night     {visible.Count(d => d.Record.Status == "Absent")} absent" +
            $"     {visible.Count(d => d.Record.Status == "Incomplete")} incomplete";
        Details();
        Report(Employee == null ? "No matching employees. Check the filters or add an employee first."
            : days.Count == 0 ? "No assigned shifts for these dates. Check the employee’s assignment effective date."
            : visible.Count == 0 ? "No days match this filter. Choose All days to see the full period."
            : changes > 0 ? "Generate DTR saves all unsaved days for this employee, including days hidden by the filter."
            : "Times use hours and minutes. +1 means the next day. Double-click a row to review punches and corrections.");
    }

    private void Details()
    {
        var day = Selected;
        review.Enabled = day != null;
        if (day == null)
        {
            schedule.Text = dayNote.Text = dayDetails.Text = "";
            return;
        }
        var r = day.Record;
        schedule.Text = $"{r.Date:dd MMM yyyy}    ·    {day.Department}    ·    {day.Shift.Name}  " +
            $"{day.Start:HH:mm} – {day.End:HH:mm}" + (day.End.Date > day.Start.Date ? " +1" : "") +
            $"    ·    {day.Shift.GraceMinutes} min grace" + (r.RestDay ? "    ·    Rest day" : "");
        var scans = day.Punches.Count == 1 ? "1 punch" : $"{day.Punches.Count} punches";
        var edits = day.History.Count == 1 ? "1 correction" : $"{day.History.Count} corrections";
        dayDetails.Text = $"{scans}    ·    {edits}    ·    " +
            $"Night OT {Duration(r.NightOvertime)}" + (day.CalendarNote == null ? "" : $"    ·    {day.CalendarNote}");
        dayNote.Text = day.Locked ? "Finalized record. Later punches do not change these hours."
            : day.Future ? "Future date. You can review the schedule now. Attendance stays pending until the work date."
            : r.Status == "Incomplete" ? "Missing or conflicting punches. Review this day before relying on its hours."
            : r.Status == "Pending" ? "The shift has not ended. Refresh after the shift to check attendance."
            : day.Corrected ? $"Changed by {day.History[0].Author}    ·    {day.History[0].Reason}"
            : "Durations use hours and minutes. Worked time includes overtime. +1 means the next day.";
    }

    private void Generate()
    {
        if (sheet == null || !generate.Enabled) return;
        try
        {
            int count = session.GenerateDtr(sheet);
            Preview();
            if (sheet != null) Report($"Saved {count} daily {(count == 1 ? "record" : "records")} for {Employee?.FullName}.", Ui.Success);
        }
        catch (Exception ex) { Report(ex.Message, Error); }
    }

    private void Review()
    {
        if (Employee == null || Selected == null || sheet == null) return;
        using var form = new DtrReviewForm(session, Employee, Selected);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            Preview();
            if (sheet != null) Report("Correction saved. Imported punches are unchanged.", Ui.Success);
        }
        if (session.SignedOut) DialogResult = DialogResult.Cancel;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.F: search.Focus(); search.SelectAll(); return true;
            case Keys.F5: ReloadRoster(Employee?.Id); return true;
            case Keys.Control | Keys.S: Generate(); return true;
            default: return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
