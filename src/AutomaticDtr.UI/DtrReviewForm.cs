using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class DtrReviewForm : Form
{
    private readonly OfficeSession session;
    private readonly DtrDay day;
    private static readonly DtrAction[] Choices = Enum.GetValues<DtrAction>();
    private DtrAction? Choice => change.SelectedIndex <= 0 ? null : Choices[change.SelectedIndex - 1];

    private static string LabelFor(DtrAction action) => action switch
    {
        DtrAction.ReplaceTimes => "Replace time in and out",
        DtrAction.NoPunches => "Disregard punches",
        DtrAction.PaidLeave => "Paid leave",
        DtrAction.UnpaidLeave => "Unpaid leave",
        DtrAction.RestoreOriginal => "Restore imported punches",
        _ => throw new ArgumentException("Select a change.")
    };

    public DtrReviewForm(OfficeSession session, EmployeeRow employee, DtrDay day)
    {
        this.session = session;
        this.day = day;
        InitializeComponent();
        var r = day.Record;
        heading.Text = $"{employee.FullName}    ·    {employee.EmployeeNo}    ·    {r.Date:ddd, dd MMM yyyy}";
        scheduled.Text = $"{day.Department}    ·    {day.Shift.Name}    {day.Start:dd MMM HH:mm} – {day.End:dd MMM HH:mm}" +
            $"    ·    {r.DayType.Label()}" + (r.RestDay ? "    ·    Rest day" : "") +
            $"    ·    {day.Shift.GraceMinutes} min grace";
        static string Stamp(DateTime? time) => time?.ToString("dd MMM HH:mm:ss", Ui.Philippine) ?? "–";
        current.Text = $"{r.Status}    ·    In  {Stamp(r.TimeIn)}    ·    Out  {Stamp(r.TimeOut)}" +
            $"    ·    Worked  {r.Worked / 60}:{r.Worked % 60:00}    ·    {r.Breaks} min break";
        Ui.Grid(raw, ("Punch time", 216), ("Direction", 112), ("Batch", 96), ("File row", 96));
        rawLabel.Text = $"Imported &punches ({day.Punches.Count})    ·    {day.WindowStart:dd MMM HH:mm} – {day.WindowEnd:dd MMM HH:mm}";
        foreach (var p in day.Punches)
            Ui.AddRow(raw, p, p.At.ToString("dd MMM yyyy  HH:mm:ss", Ui.Philippine), p.Direction, p.Batch, p.SourceRow);
        Ui.Grid(history, ("Recorded (PH)", 132), ("By", 76), ("Change", 164), ("In", 82), ("Out", 82), ("Reason", 194));
        historyLabel.Text = $"Correction &history ({day.History.Count})    ·    Latest first";
        foreach (var entry in day.History)
        {
            var row = Ui.AddRow(history, entry, entry.RecordedUtc.AddHours(8).ToString("dd MMM yyyy HH:mm", Ui.Philippine),
                entry.Author, LabelFor(entry.Action), entry.TimeIn?.ToString("HH:mm:ss"), entry.TimeOut?.ToString("HH:mm:ss"),
                entry.Reason);
            row.Cells[3].ToolTipText = Stamp(entry.TimeIn);
            row.Cells[4].ToolTipText = Stamp(entry.TimeOut);
            row.Cells[5].ToolTipText = entry.Reason;
        }
        timeIn.Value = r.TimeIn ?? day.Start;
        timeOut.Value = r.TimeOut ?? day.End;
        change.Items.Add("Choose a change…");
        change.Items.AddRange(Choices.Select(LabelFor).ToArray());
        change.SelectedIndexChanged += (_, _) => UpdateEditor();
        change.SelectedIndex = 0;
        save.Click += Save;
        reason.TextChanged += (_, _) => error.Text = "";
        timeIn.ValueChanged += (_, _) => error.Text = "";
        timeOut.ValueChanged += (_, _) => error.Text = "";
        if (day.Locked || day.Future)
        {
            editor.Enabled = save.Enabled = false;
            notice.Text = day.Locked ? "Finalized DTR. This day is read-only." : "Future date. Schedule preview only.";
        }
        else ActiveControl = change;
    }

    private void UpdateEditor()
    {
        timeIn.Enabled = timeOut.Enabled = Choice == DtrAction.ReplaceTimes;
        save.Enabled = !day.Locked && !day.Future && Choice != null;
        error.Text = "";
        explanation.Text = Choice switch
        {
            DtrAction.ReplaceTimes => "One pair replaces all scans and clears leave. Scheduled unpaid breaks still apply. Check both dates.",
            DtrAction.NoPunches => "Ignore the scans and clear leave. The schedule determines whether this date is absent or off.",
            DtrAction.PaidLeave or DtrAction.UnpaidLeave => "Record a full day of leave. Punches will be excluded from the day’s hours.",
            DtrAction.RestoreOriginal => "Clear leave and calculate the day from the current imported punches. Earlier corrections stay in history.",
            _ => "Choose a change to correct the day or record leave."
        };
    }

    private void Save(object? sender, EventArgs e)
    {
        if (Choice is not DtrAction action) return;
        try
        {
            static DateTime Seconds(DateTime value) =>
                new(value.Ticks - value.Ticks % TimeSpan.TicksPerSecond, DateTimeKind.Unspecified);
            bool replace = action == DtrAction.ReplaceTimes;
            session.CorrectDtr(day, action, reason.Text, replace ? Seconds(timeIn.Value) : null,
                replace ? Seconds(timeOut.Value) : null);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            error.Text = ex.Message;
            if (string.IsNullOrWhiteSpace(reason.Text)) reason.Focus();
            if (session.SignedOut) DialogResult = DialogResult.Cancel;
        }
    }
}
