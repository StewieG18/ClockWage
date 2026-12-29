using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class CalendarForm : Form
{
    private readonly OfficeSession session;
    private MonthlyCalendar snapshot;
    private DateOnly selected;
    private bool updating;
    private long? Scope => (department.SelectedItem as CalendarDepartment)?.Id;
    private int Offset => ((int)snapshot.First.DayOfWeek + 6) % 7; // Monday first

    public CalendarForm(OfficeSession session)
    {
        this.session = session;
        selected = OfficeSession.Today;
        snapshot = session.Calendar(selected);
        InitializeComponent();
        month.Items.AddRange(Ui.Philippine.DateTimeFormat.MonthNames.Take(12).ToArray());
        Ui.Grid(entries, ("Day", 44), ("Applies to", 124), ("Day type", 154));
        ConfigureMonthGrid();
        Render(null);

        previous.Click += (_, _) => MoveMonth(-1);
        next.Click += (_, _) => MoveMonth(1);
        today.Click += (_, _) => Navigate(OfficeSession.Today, Scope);
        refresh.Click += (_, _) => Navigate(selected, Scope);
        month.SelectedIndexChanged += (_, _) => MonthChanged();
        year.ValueChanged += (_, _) => MonthChanged();
        department.SelectedIndexChanged += (_, _) =>
        {
            if (!updating) RefreshScope();
        };
        search.TextChanged += (_, _) => FilterEntries();
        entries.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0) JumpToEntry(e.RowIndex);
        };
        entries.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter || entries.CurrentRow == null) return;
            e.SuppressKeyPress = true;
            JumpToEntry(entries.CurrentRow.Index);
        };
        setDay.Click += (_, _) => EditDay();
        remove.Click += (_, _) => RemoveDay();
        ActiveControl = calendar;
    }

    private void MonthChanged()
    {
        if (updating || month.SelectedIndex < 0) return;
        int y = (int)year.Value, m = month.SelectedIndex + 1;
        Navigate(new DateOnly(y, m, Math.Min(selected.Day, DateTime.DaysInMonth(y, m))), Scope);
    }

    private void MoveMonth(int step)
    {
        if ((step < 0 && !previous.Enabled) || (step > 0 && !next.Enabled)) return;
        Navigate(selected.AddMonths(step), Scope);
    }

    private bool Navigate(DateOnly date, long? scope)
    {
        try
        {
            snapshot = session.Calendar(date);
            selected = date;
            Render(scope);
            return true;
        }
        catch (Exception ex)
        {
            RememberMonth();
            Report(ex.Message, true);
            if (session.SignedOut) DialogResult = DialogResult.Cancel;
            return false;
        }
    }

    private void RememberMonth()
    {
        updating = true;
        try
        {
            year.Value = selected.Year;
            month.SelectedIndex = selected.Month - 1;
            previous.Enabled = snapshot.First != DateOnly.MinValue;
            next.Enabled = snapshot.Last != DateOnly.MaxValue;
        }
        finally { updating = false; }
    }

    private void Render(long? scope)
    {
        RememberMonth();
        updating = true;
        try
        {
            department.BeginUpdate();
            department.Items.Clear();
            department.Items.Add("Company-wide");
            department.Items.AddRange(snapshot.Departments.ToArray());
            var target = snapshot.Departments.FirstOrDefault(d => d.Id == scope);
            if (target == null) department.SelectedIndex = 0;
            else department.SelectedItem = target;
            FilterEntries();
        }
        finally
        {
            department.EndUpdate();
            updating = false;
        }
        int companyCount = snapshot.Entries.Count(item => item.DepartmentId == null);
        int departmentCount = snapshot.Entries.Count - companyCount;
        summary.Text = $"{companyCount} company-wide    •    {departmentCount} department {(departmentCount == 1 ? "entry" : "entries")}";
        RefreshScope();
    }

    private void RefreshScope()
    {
        // Keep the department selector and saved-entry list intact while the
        // operator navigates them. Only the effective calendar needs redrawing.
        updating = true;
        try { RenderGrid(); }
        finally { updating = false; }
        SelectedDayChanged();
    }

    private void SelectedDayChanged()
    {
        var day = snapshot.Resolve(selected, Scope);
        var saved = snapshot.ExplicitEntry(selected, Scope);
        var overrides = snapshot.Entries.Count(item => item.Date == selected && item.DepartmentId.HasValue);
        dateLabel.Text = selected.ToString("dddd, dd MMMM yyyy", Ui.Philippine);
        typeLabel.BackColor = CalendarColors.For(day.Type);
        typeLabel.Text = day.Type.Label();
        descriptionLabel.Text = day.Description ?? "";
        scopeLabel.Text = day.Entry switch
        {
            null => "Default schedule",
            { DepartmentId: null } => Scope.HasValue ? "Inherited from company calendar" : "Company-wide",
            _ => $"Department entry for {day.Entry.DepartmentName}"
        };
        authorLabel.Text = day.Entry == null ? "" : $"Saved by {day.Entry.ChangedByName}";
        if (!Scope.HasValue && overrides > 0)
            authorLabel.Text = $"{overrides} department {(overrides == 1 ? "exception" : "exceptions")}" +
                (day.Entry == null ? "" : $"    •    {authorLabel.Text}");
        setDay.Text = saved != null ? "&Edit day…" : Scope.HasValue ? "&Set override…" : "&Set day…";
        setDay.Enabled = !day.Locked;
        remove.Enabled = !day.Locked && saved != null;
        HighlightEntry();
        Report(day.Locked ? "This date is locked because payroll has been finalized."
            : "Double-click a date or press Enter to set its day type. Use Page Up and Page Down to change months.");
    }

    private void Report(string message, bool error = false)
    {
        status.ForeColor = error ? Color.FromArgb(179, 38, 30) : Ui.Muted;
        status.Text = message;
    }

    private void FilterEntries()
    {
        string term = search.Text.Trim();
        bool Matches(string? value) => value?.Contains(term, StringComparison.OrdinalIgnoreCase) == true;
        entries.Rows.Clear();
        foreach (var item in snapshot.Entries)
        {
            if (!Matches(item.Scope) && !Matches(item.Description) && !Matches(item.Type.Label()) &&
                !Matches(item.Date.ToString("dd MMM", Ui.Philippine))) continue;
            var row = Ui.AddRow(entries, item, item.Date.Day, item.Scope, item.Type.Label());
            row.Cells[2].Style.BackColor = CalendarColors.For(item.Type);
            foreach (DataGridViewCell cell in row.Cells)
                cell.ToolTipText = $"{item.Scope} · {item.Type.Label()}\n{item.Description}".TrimEnd();
        }
        listStatus.Text = entries.RowCount == 0
            ? (term.Length == 0 ? "No entries saved this month." : "No matching entries.")
            : $"{entries.RowCount} of {snapshot.Entries.Count} entries. Select a row to view its date.";
        HighlightEntry();
    }

    private void HighlightEntry()
    {
        entries.ClearSelection();
        foreach (DataGridViewRow row in entries.Rows)
        {
            if (row.Tag is CalendarEntry item && item.Date == selected && item.DepartmentId == Scope)
            {
                Ui.SelectRow(entries, row.Index);
                row.Selected = true;
                break;
            }
        }
    }

    private void JumpToEntry(int index)
    {
        if (entries.Rows[index].Tag is not CalendarEntry item) return;
        selected = item.Date;
        if (Scope != item.DepartmentId)
        {
            if (item.DepartmentId == null) department.SelectedIndex = 0;
            else department.SelectedItem = snapshot.Departments.First(d => d.Id == item.DepartmentId);
        }
        else FocusDate(selected);
    }

    private void EditDay()
    {
        if (!setDay.Enabled) return;
        using var editor = new CalendarEntryForm(session, snapshot, selected, Scope);
        if (editor.ShowDialog(this) != DialogResult.OK)
        {
            if (session.SignedOut) DialogResult = DialogResult.Cancel;
            return;
        }
        if (!Navigate(selected, editor.SavedScope)) return;
        Report(editor.Changes switch
        {
            0 => "No calendar changes needed.",
            1 => $"Saved the entry for {selected:dd MMM yyyy}.",
            _ => $"Updated {editor.Changes} departments for {selected:dd MMM yyyy}."
        });
    }

    private void RemoveDay()
    {
        var entry = snapshot.ExplicitEntry(selected, Scope);
        if (entry == null || !remove.Enabled) return;
        string effect = Scope == null
            ? "The company default returns to Ordinary. Department entries stay in place."
            : $"This department will follow the company calendar ({snapshot.Resolve(selected).Type.Label()}).";
        if (MessageBox.Show(this, $"Remove {entry.Type.Label()} for {entry.Scope} on {selected:dd MMM yyyy}?\n\n{effect}",
            "Remove calendar entry", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            != DialogResult.Yes) return;
        try
        {
            session.RemoveCalendarDay(snapshot, selected, Scope);
            if (Navigate(selected, Scope))
                Report($"Removed the entry for {entry.Scope} on {selected:dd MMM yyyy}.");
        }
        catch (Exception ex)
        {
            Report(ex.Message, true);
            if (session.SignedOut) DialogResult = DialogResult.Cancel;
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.F5: Navigate(selected, Scope); return true;
            case Keys.Control | Keys.F: search.Focus(); search.SelectAll(); return true;
            case Keys.PageUp when !department.DroppedDown && !month.DroppedDown: MoveMonth(-1); return true;
            case Keys.PageDown when !department.DroppedDown && !month.DroppedDown: MoveMonth(1); return true;
            default: return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
