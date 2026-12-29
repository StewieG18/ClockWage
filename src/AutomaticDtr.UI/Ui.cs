using System.Globalization;
using AutomaticDtr.Models;

namespace AutomaticDtr.UI;

internal static class Ui
{
    public static readonly string[] Days =
        ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];
    public static readonly CultureInfo Philippine = CultureInfo.GetCultureInfo("en-PH");
    public static readonly Color Muted = Color.FromArgb(95, 107, 122);
    public static readonly Color Warning = Color.FromArgb(161, 92, 0);
    public static readonly Color Success = Color.FromArgb(46, 125, 79);

    public static void Grid(DataGridView grid, params (string Title, int Width)[] columns)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 239, 244);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 51);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = grid.ColumnHeadersDefaultCellStyle.BackColor;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = grid.ColumnHeadersDefaultCellStyle.ForeColor;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
        grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 228, 240);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 41, 51);
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.RowTemplate.Height = grid.LogicalToDeviceUnits(26);
        foreach (var (title, width) in columns)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = title,
                MinimumWidth = grid.LogicalToDeviceUnits(width),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = width,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }
    }

    public static DataGridViewRow AddRow(DataGridView grid, object tag, params object?[] values)
    {
        var row = grid.Rows[grid.Rows.Add(values)];
        row.Tag = tag;
        return row;
    }

    public static void SelectRow(DataGridView grid, int index)
    {
        if (index >= 0 && index < grid.Rows.Count)
            grid.CurrentCell = grid.Rows[index].Cells[0];
    }

    public static void Try(Form owner, Action action)
    {
        try { action(); }
        catch (Exception ex)
        {
            MessageBox.Show(owner, ex.Message, "Automatic DTR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    public static DateOnly Day(DateTimePicker picker) => DateOnly.FromDateTime(picker.Value);
    public static TimeOnly Time(DateTimePicker picker) => new(picker.Value.Hour, picker.Value.Minute);

    public static Wage ReadRate(DateTimePicker effective, ComboBox type, TextBox amount)
    {
        if (!decimal.TryParse(amount.Text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
                out var value) || value <= 0)
            throw new ArgumentException("Enter a positive PHP amount without commas, for example 650.50.");
        return new Wage(Day(effective), (RateType)type.SelectedItem!, value);
    }

    public static string Php(decimal amount) => amount.ToString("N2", Philippine);

    public static void OnEnter(DataGridView grid, Action open)
    {
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) open(); };
        grid.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            open();
        };
    }
}
