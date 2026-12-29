using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class CalendarForm
{
    private sealed record Tile(CalendarDay Day, string Marker, bool Today);
    private static readonly Color Primary = Color.FromArgb(47, 102, 144);
    private static readonly Color Ink = Color.FromArgb(31, 41, 51);

    private void ConfigureMonthGrid()
    {
        Ui.Grid(calendar, ("Mon", 72), ("Tue", 72), ("Wed", 72), ("Thu", 72),
            ("Fri", 72), ("Sat", 72), ("Sun", 72));
        calendar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        calendar.ColumnHeadersHeight = LogicalToDeviceUnits(30);
        calendar.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        calendar.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        calendar.CellPainting += PaintDay;
        calendar.Resize += (_, _) => SizeWeeks();
        calendar.CurrentCellChanged += (_, _) =>
        {
            if (updating || calendar.CurrentCell?.Tag is not Tile tile) return;
            selected = tile.Day.Date;
            SelectedDayChanged();
        };
        calendar.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && calendar.CurrentCell?.Tag == null) FocusDate(selected);
        };
        calendar.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && calendar[e.ColumnIndex, e.RowIndex].Tag is Tile)
                EditDay();
        };
        calendar.KeyDown += GridKeyDown;
    }

    private void RenderGrid()
    {
        calendar.Rows.Clear();
        int weeks = (Offset + snapshot.Last.Day + 6) / 7;
        calendar.Rows.Add(weeks);
        var current = OfficeSession.Today;
        var scope = Scope;
        var exceptions = snapshot.Entries.Where(r => r.DepartmentId.HasValue)
            .GroupBy(r => r.Date).ToDictionary(group => group.Key, group => group.Count());
        for (int d = 1; d <= snapshot.Last.Day; d++)
        {
            var date = snapshot.First.AddDays(d - 1);
            var day = snapshot.Resolve(date, scope);
            int index = Offset + d - 1;
            var cell = calendar[index % 7, index / 7];
            string marker = "";
            if (scope == null && exceptions.TryGetValue(date, out int count))
                marker = count == 1 ? "1 dept." : $"{count} depts.";
            else if (day.Entry?.DepartmentId != null) marker = "Dept.";
            var tile = new Tile(day, day.Locked ? "Locked" : marker, date == current);
            cell.Tag = tile;
            cell.Style.BackColor = CalendarColors.For(day.Type);
            cell.Style.SelectionBackColor = cell.Style.BackColor;
            // Retain meaningful text for screen readers, copying and tooltips.
            cell.Value = string.Join("\n", new[] { date.ToString("dd MMM yyyy", Ui.Philippine), day.Type.Label(),
                day.Description, day.Entry?.Scope, tile.Marker }.Where(s => !string.IsNullOrWhiteSpace(s)));
            cell.ToolTipText = cell.Value.ToString();
        }
        SizeWeeks();
        FocusDate(selected);
        calendar.Invalidate();
    }

    private void SizeWeeks()
    {
        int count = calendar.RowCount;
        if (count == 0) return;
        int available = calendar.ClientSize.Height - calendar.ColumnHeadersHeight;
        for (int i = 0; i < count; i++)
            calendar.Rows[i].Height = Math.Max(4, available / count + (i < available % count ? 1 : 0));
    }

    private void FocusDate(DateOnly date)
    {
        int index = Offset + date.Day - 1;
        selected = date;
        calendar.CurrentCell = calendar[index % 7, index / 7];
        if (!updating) SelectedDayChanged();
    }

    private void GridKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Modifiers != Keys.None) return;
        if (e.KeyCode is Keys.PageUp or Keys.PageDown)
        {
            e.SuppressKeyPress = true;
            MoveMonth(e.KeyCode == Keys.PageUp ? -1 : 1);
            return;
        }
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            EditDay();
            return;
        }
        int change = e.KeyCode switch
        {
            Keys.Left => -1, Keys.Right => 1, Keys.Up => -7, Keys.Down => 7,
            Keys.Home => 1 - selected.Day, Keys.End => snapshot.Last.Day - selected.Day,
            _ => int.MinValue
        };
        if (change == int.MinValue) return;
        e.SuppressKeyPress = true;
        int day = selected.DayNumber + change;
        if (day < 0 || day > DateOnly.MaxValue.DayNumber) return;
        var date = DateOnly.FromDayNumber(day);
        if (date < snapshot.First || date > snapshot.Last) Navigate(date, Scope);
        else FocusDate(date);
    }

    private void PaintDay(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null) return;
        var cell = calendar[e.ColumnIndex, e.RowIndex];
        var bounds = e.CellBounds;
        var graphics = e.Graphics;
        e.Handled = true;
        if (cell.Tag is not Tile tile)
        {
            using var fill = new SolidBrush(BackColor);
            graphics.FillRectangle(fill, bounds);
            e.Paint(bounds, DataGridViewPaintParts.Border);
            return;
        }

        var day = tile.Day;
        e.Paint(bounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
        int gap = LogicalToDeviceUnits(5);
        int step = Font.Height + LogicalToDeviceUnits(2);
        var body = Rectangle.Inflate(bounds, -gap, -gap);
        var line = new Rectangle(body.X, body.Y, body.Width, step);
        const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.NoPadding |
            TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis |
            TextFormatFlags.VerticalCenter;
        var bold = calendar.ColumnHeadersDefaultCellStyle.Font ?? Font;
        var number = new Rectangle(line.X, line.Y, LogicalToDeviceUnits(25), step);
        if (tile.Today)
        {
            using var fill = new SolidBrush(Primary);
            graphics.FillRectangle(fill, number);
        }
        TextRenderer.DrawText(graphics, day.Date.Day.ToString(), bold, number,
            tile.Today ? Color.White : Ink, flags | TextFormatFlags.HorizontalCenter);
        if (tile.Marker.Length > 0)
        {
            var area = Rectangle.FromLTRB(number.Right, line.Top, line.Right, line.Bottom);
            TextRenderer.DrawText(graphics, tile.Marker, Font, area, Ui.Muted, flags | TextFormatFlags.Right);
        }

        line.Y += step + LogicalToDeviceUnits(2);
        string label = day.Type.Label();
        var ink = day.Entry == null ? Ui.Muted : Ink;
        if (TextRenderer.MeasureText(graphics, label, Font, Size.Empty, TextFormatFlags.NoPadding).Width > line.Width
            && label.Contains(' '))
        {
            int split = label.IndexOf(' ');
            TextRenderer.DrawText(graphics, label[..split], Font, line, ink, flags);
            line.Y += step;
            label = label[(split + 1)..];
        }
        TextRenderer.DrawText(graphics, label, Font, line, ink, flags);
        line.Y += step;
        if (day.Description != null && line.Bottom <= body.Bottom)
            TextRenderer.DrawText(graphics, day.Description, Font, line, Ink, flags);

        if (cell.Selected)
        {
            using var outline = new Pen(Primary, LogicalToDeviceUnits(2));
            graphics.DrawRectangle(outline, bounds.X + 1, bounds.Y + 1, bounds.Width - 3, bounds.Height - 3);
        }
    }
}
