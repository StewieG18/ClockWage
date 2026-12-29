using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class CalendarEntryForm : Form
{
    private readonly OfficeSession session;
    private readonly MonthlyCalendar snapshot;
    private readonly DateOnly date;
    private readonly long? originalScope;
    private static readonly CalendarDayType[] Types = Enum.GetValues<CalendarDayType>();
    private CalendarDayType Type => Types[kind.SelectedIndex];

    public long? SavedScope { get; private set; }
    public int Changes { get; private set; }

    private sealed record Target(CalendarDepartment Department, CalendarEntry? Existing)
    {
        public override string ToString() => Existing == null ? Department.Name
            : $"{Department.Name}    —    {Existing.Type.Label()}";
    }

    public CalendarEntryForm(OfficeSession session, MonthlyCalendar snapshot, DateOnly date, long? scope)
    {
        this.session = session;
        this.snapshot = snapshot;
        this.date = date;
        originalScope = scope;
        InitializeComponent();
        var day = snapshot.Resolve(date, scope);
        dateLabel.Text = date.ToString("dddd, dd MMMM yyyy", Ui.Philippine);
        kind.Items.AddRange(Types.Select(t => t.Label()).ToArray());
        kind.SelectedIndexChanged += (_, _) => DescribeType();
        kind.SelectedIndex = Array.IndexOf(Types, day.Type);
        description.Text = day.Description ?? "";
        foreach (var dept in snapshot.Departments)
        {
            var target = new Target(dept, snapshot.ExplicitEntry(date, dept.Id));
            departments.Items.Add(target, dept.Id == scope);
        }

        specific.Enabled = departments.Items.Count != 0;
        company.Checked = scope == null;
        specific.Checked = scope != null;
        specific.CheckedChanged += (_, _) => DescribeScope();
        departments.ItemCheck += (_, e) =>
        {
            if (e.NewValue == CheckState.Checked && save.Enabled) error.Text = "";
        };
        DescribeScope();
        save.Enabled = !day.Locked;
        if (day.Locked) error.Text = "Payroll is finalized for this date.";
        save.Click += Save;
    }

    private void DescribeScope()
    {
        if (save.Enabled) error.Text = "";
        departments.Enabled = specific.Checked;
        if (!specific.Enabled)
            note.Text = "This entry will apply company-wide. Departments appear here when you assign them to employees.";
        else if (company.Checked)
            note.Text = "This sets the company default. Existing department entries keep their own day type and note.";
        else
            note.Text = "Only checked departments will change. Ordinary overrides a company holiday. Remove the department entry to restore the company setting.";
    }

    private void DescribeType()
    {
        kindInfo.BackColor = CalendarColors.For(Type);
        kindInfo.Text = Type switch
        {
            CalendarDayType.DoublePay => "Company-declared double pay",
            CalendarDayType.HalfDay => "Half-day schedule",
            CalendarDayType.NoWork => "No scheduled work",
            CalendarDayType.Ordinary => "Standard working day",
            _ => Type.Label()
        };
    }

    private void Save(object? sender, EventArgs e)
    {
        try
        {
            long[]? ids = specific.Checked
                ? departments.CheckedItems.Cast<Target>().Select(t => t.Department.Id).ToArray()
                : null;
            if (ids is { Length: 0 })
                throw new ArgumentException("Check at least one department.");
            // Confirm only replacements outside the scope that was opened for editing.
            var replaced = ids == null
                ? (originalScope != null && WillReplace(null) ? 1 : 0)
                : ids.Count(id => id != originalScope && WillReplace(id));
            if (replaced > 0)
            {
                var warning = ids == null ? "Replace the existing company-wide entry?"
                    : replaced == 1 ? "Replace the saved entry for one other department?"
                    : $"Replace the saved entries for {replaced} other departments?";
                if (MessageBox.Show(this, warning, "Confirm calendar changes",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                    != DialogResult.Yes) return;
            }
            Changes = session.SaveCalendarDay(snapshot, date, Type, description.Text, ids);
            SavedScope = ids == null ? null : originalScope is long id && ids.Contains(id) ? id : ids[0];
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { error.Text = ex.Message; }
    }

    private bool WillReplace(long? id) => snapshot.ExplicitEntry(date, id) is { } item &&
        (item.Type != Type || (item.Description ?? "") != description.Text.Trim());
}
