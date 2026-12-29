using AutomaticDtr.Data;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class MaintenanceForm : Form
{
    private readonly OfficeSession session;
    private IReadOnlyList<AuditEntry> records = [];
    private bool loading;

    public MaintenanceForm(OfficeSession session, DatabaseService database)
    {
        session.RequireAdmin();
        this.session = session;
        InitializeComponent();
        pathLabel.Text = database.FilePath;
        through.Value = OfficeSession.Today.ToDateTime(TimeOnly.MinValue);
        from.Value = through.Value.AddDays(-30);
        Ui.Grid(grid, ("Time (PH)", 148), ("User", 104), ("Action", 124), ("Area", 118), ("ID", 64), ("Details", 332));
        grid.CurrentCellChanged += (_, _) => details.Text = (grid.CurrentRow?.Tag as AuditEntry)?.Summary ?? "";
        schema.Click += (_, _) => Ui.Try(this, () =>
        {
            session.RequireAdmin();
            using var form = new MainForm(database, database.Initialize());
            form.ShowDialog(this);
        });
        search.TextChanged += (_, _) => Filter();
        filter.SelectedIndexChanged += (_, _) => Filter();
        from.ValueChanged += (_, _) => RefreshLog();
        through.ValueChanged += (_, _) => RefreshLog();
        refresh.Click += (_, _) => RefreshLog();
        backup.Click += (_, _) => Backup();
        restore.Click += (_, _) => Restore();
        RefreshLog();
    }

    private void RefreshLog()
    {
        try
        {
            records = session.Activity(Ui.Day(from), Ui.Day(through));
            var before = filter.Text;
            loading = true;
            filter.Items.Clear();
            filter.Items.Add("All areas");
            filter.Items.AddRange(records.Select(r => r.Area).Distinct().Order().ToArray());
            filter.SelectedIndex = Math.Max(0, filter.Items.IndexOf(before));
            loading = false;
            Filter();
        }
        catch (Exception ex)
        {
            records = [];
            grid.Rows.Clear();
            status.ForeColor = Color.FromArgb(179, 38, 30);
            status.Text = ex.Message;
            if (session.SignedOut) DialogResult = DialogResult.Cancel;
        }
        finally { loading = false; }
    }

    private void Filter()
    {
        if (loading) return;
        grid.Rows.Clear();
        foreach (var row in records)
        {
            if (filter.SelectedIndex > 0 && filter.Text != row.Area) continue;
            if (!$"{row.Actor} {row.Area} {row.Key} {row.Action} {row.Summary}".Contains(search.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                continue;
            Ui.AddRow(grid, row, row.RecordedUtc.AddHours(8).ToString("dd MMM yyyy HH:mm:ss"),
                row.Actor, row.Action, row.Area, row.Key, row.Summary);
        }
        Ui.SelectRow(grid, 0);
        details.Text = (grid.CurrentRow?.Tag as AuditEntry)?.Summary ?? "";
        status.ForeColor = Ui.Muted;
        status.Text = $"{grid.RowCount} of {records.Count} events   ·   Philippine time";
    }

    private void Backup()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Automatic DTR backup (*.db)|*.db", DefaultExt = "db",
            FileName = $"AutomaticDTR-{DateTime.UtcNow.AddHours(8):yyyyMMdd-HHmmss}.db"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        Ui.Try(this, () =>
        {
            session.BackupDatabase(dialog.FileName);
            RefreshLog();
            status.ForeColor = Ui.Success;
            status.Text = $"Backup verified and saved to {dialog.FileName}";
        });
    }

    private void Restore()
    {
        using var dialog = new OpenFileDialog { Filter = "Automatic DTR backup (*.db)|*.db", CheckFileExists = true };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        if (MessageBox.Show(this,
                $"Replace the entire current database with this backup?\n\n{dialog.FileName}\n\n" +
                "All accounts, attendance, audit history and payroll will return to that snapshot. " +
                "A recovery copy will be kept beside the current database. Close other instances first. " +
                "Sign in again with credentials from the backup.",
                "Restore Automatic DTR", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
            != DialogResult.Yes) return;
        Ui.Try(this, () =>
        {
            string recovery = session.RestoreDatabase(dialog.FileName);
            MessageBox.Show(this, $"Restore complete. Your previous database is saved at\n{recovery}\n\nSign in again.",
                "Automatic DTR", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
        if (session.SignedOut) DialogResult = DialogResult.Cancel;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F5) { RefreshLog(); return true; }
        if (keyData == (Keys.Control | Keys.F)) { search.Focus(); search.SelectAll(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
