using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class ShiftsForm : Form
{
    private readonly OfficeSession session;
    public long? CreatedId { get; private set; }

    public ShiftsForm(OfficeSession session)
    {
        this.session = session;
        InitializeComponent();
        Ui.Grid(shifts, ("Shift", 152), ("Schedule", 166), ("Grace (min)", 92), ("Breaks", 280));
        shifts.Columns[3].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        shifts.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        shifts.RowTemplate.MinimumHeight = LogicalToDeviceUnits(26);
        Ui.Grid(breaks, ("From", 96), ("To", 96), ("Pay", 96));
        foreach (var item in session.Shifts())
        {
            var list = string.Join(", ", item.Breaks.Select(b =>
                $"{b.Start:HH:mm}–{b.End:HH:mm} {(b.Paid ? "paid" : "unpaid")}"));
            Ui.AddRow(shifts, item, item.Name, item.Schedule, item.GraceMinutes,
                item.Breaks.Count == 0 ? "None" : list);
        }
        start.Value = DateTime.Today.AddHours(8);
        end.Value = DateTime.Today.AddHours(17);
        breakStart.Value = DateTime.Today.AddHours(12);
        breakEnd.Value = DateTime.Today.AddHours(13);
        removeBreak.Enabled = false;
        addBreak.Click += (_, _) =>
        {
            var item = new ShiftBreak(Ui.Time(breakStart), Ui.Time(breakEnd), paid.Checked);
            if (item.Start == item.End)
            {
                error.Text = "Enter different start and end times for the break.";
                return;
            }
            error.Text = "";
            Ui.AddRow(breaks, item, item.Start.ToString("HH:mm"), item.End.ToString("HH:mm"),
                item.Paid ? "Paid" : "Unpaid");
            Ui.SelectRow(breaks, breaks.RowCount - 1);
            removeBreak.Enabled = true;
        };
        removeBreak.Click += (_, _) =>
        {
            if (breaks.CurrentRow != null) breaks.Rows.Remove(breaks.CurrentRow);
            removeBreak.Enabled = breaks.RowCount > 0;
            error.Text = "";
        };
        create.Click += SaveShift;
        ActiveControl = shiftName;
    }

    private void SaveShift(object? sender, EventArgs e)
    {
        try
        {
            var entries = breaks.Rows.Cast<DataGridViewRow>().Select(row => (ShiftBreak)row.Tag!);
            CreatedId = session.CreateShift(shiftName.Text, Ui.Time(start), Ui.Time(end),
                (int)grace.Value, entries);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { error.Text = ex.Message; }
    }
}
