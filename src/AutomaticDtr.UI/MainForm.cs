using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

public partial class MainForm : Form
{
    private readonly DatabaseService service;
    private readonly IReadOnlyList<FieldInfo> fields;

    public MainForm(DatabaseService service, IReadOnlyList<FieldInfo> fields)
    {
        this.service = service;
        this.fields = fields;
        InitializeComponent();
        versionLabel.Text = $"Schema version {service.Version}";
        filePath.Text = service.FilePath;
        areaList.Items.Add("All areas");
        foreach (var area in fields.Select(f => f.Area).Distinct().Order())
            areaList.Items.Add(area);
        areaList.SelectedIndex = 0;
        ActiveControl = searchBox;
    }

    private IEnumerable<FieldInfo> SelectedArea() => areaList.SelectedIndex <= 0
        ? fields
        : fields.Where(field => field.Area == areaList.SelectedItem as string);

    private void AreaChanged(object? sender, EventArgs e)
    {
        tableFilter.BeginUpdate();
        tableFilter.Items.Clear();
        tableFilter.Items.Add("All tables");
        foreach (var name in SelectedArea().Select(f => f.Table).Distinct())
            tableFilter.Items.Add(name);
        tableFilter.SelectedIndex = 0;
        tableFilter.EndUpdate();
    }

    private void FilterChanged(object? sender, EventArgs e)
    {
        var search = searchBox.Text.Trim();
        bool Matches(string value) => value.Contains(search, StringComparison.OrdinalIgnoreCase);
        var rows = SelectedArea()
            .Where(f => tableFilter.SelectedIndex <= 0 || f.Table == tableFilter.SelectedItem as string)
            .Where(f => Matches(f.Table) || Matches(f.Column) || Matches(f.References))
            .ToList();
        grid.DataSource = rows;
        var count = rows.Select(f => f.Table).Distinct().Count();
        resultLabel.Text = rows.Count == 0
            ? "No matching fields"
            : $"{count} {(count == 1 ? "table" : "tables")}    {rows.Count} {(rows.Count == 1 ? "field" : "fields")}";
    }

    private async void CheckDatabase(object? sender, EventArgs e)
    {
        checkButton.Enabled = false;
        checkResult.ForeColor = Color.FromArgb(95, 107, 122);
        checkResult.Text = "Checking database…";
        try
        {
            await service.VerifyAsync();
            if (IsDisposed) return;
            checkResult.ForeColor = Color.FromArgb(46, 125, 79);
            checkResult.Text = "Database checks passed";
        }
        catch (Exception error)
        {
            if (IsDisposed) return;
            checkResult.ForeColor = Color.FromArgb(179, 38, 30);
            checkResult.Text = "Database check failed";
            MessageBox.Show(this, error.Message, "Database check failed",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) checkButton.Enabled = true;
        }
    }

    private void DrawArea(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;
        var selected = e.State.HasFlag(DrawItemState.Selected);
        using var fill = new SolidBrush(selected ? Color.FromArgb(47, 102, 144) : areaList.BackColor);
        e.Graphics.FillRectangle(fill, e.Bounds);
        var bounds = Rectangle.Inflate(e.Bounds, -LogicalToDeviceUnits(16), 0);
        TextRenderer.DrawText(e.Graphics, areaList.Items[e.Index].ToString(), areaList.Font,
            bounds, Color.White, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        e.DrawFocusRectangle();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.F))
        {
            searchBox.Focus();
            searchBox.SelectAll();
            return true;
        }
        if (keyData == Keys.Escape)
        {
            searchBox.Clear();
            areaList.SelectedIndex = 0;
            tableFilter.SelectedIndex = 0;
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
