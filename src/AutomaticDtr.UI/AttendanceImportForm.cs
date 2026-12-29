using AutomaticDtr.Models;
using AutomaticDtr.Services;
using AutomaticDtr.Services.Imports;

namespace AutomaticDtr.UI;

internal partial class AttendanceImportForm : Form
{
    private readonly OfficeSession session;
    private static readonly string[] Delimiters = ["\t", ",", ";", "|", " "];
    private const string Auto = "Auto-detect";
    private AttendanceFile? source;
    private ImportPreview? preview;
    private IReadOnlyList<PunchLine> all = [], shown = [];
    private bool busy, filling, layoutChanged;
    private CancellationTokenSource? operation;
    private sealed record Option(ImportProfile Profile)
    {
        public override string ToString() => $"{Profile.Name}  ({Profile.Format})";
    }
    private ImportProfile? SelectedProfile => (profiles.SelectedItem as Option)?.Profile;

    public AttendanceImportForm(OfficeSession session)
    {
        this.session = session;
        InitializeComponent();
        separator.Items.AddRange(["Tab", "Comma", "Semicolon", "Pipe |", "Space"]);
        pattern.Items.AddRange([Auto, "yyyy-MM-dd HH:mm:ss", "MM/dd/yyyy HH:mm:ss",
            "dd/MM/yyyy HH:mm:ss", "M/d/yyyy h:mm:ss tt", "d/M/yyyy h:mm:ss tt",
            "MM/dd/yyyy HH:mm", "dd/MM/yyyy HH:mm", "yyyyMMddHHmmss"]);
        pattern.SelectedIndex = 0;
        filter.Items.AddRange(["All rows", "Ready", "Duplicate", "Rejected", "Imported"]);
        filter.SelectedIndex = 0;
        LoadProfiles();
        Ui.Grid(grid, ("Row", 56), ("Biometric ID", 108), ("Employee", 164), ("Local date and time", 164),
            ("Direction", 84), ("Result", 88), ("Reason", 250));
        grid.VirtualMode = true;
        grid.CellValueNeeded += ReadCell;
        grid.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex != 5 || e.RowIndex < 0 || e.RowIndex >= shown.Count) return;
            e.CellStyle!.ForeColor = shown[e.RowIndex].Status switch
            {
                PunchStatus.Rejected => Color.FromArgb(179, 38, 30),
                PunchStatus.Duplicate => Ui.Warning,
                _ => Ui.Success
            };
        };
        search.TextChanged += (_, _) => FilterRows();
        filter.SelectedIndexChanged += (_, _) => FilterRows();
        browse.Click += Browse;
        profiles.SelectionChangeCommitted += async (_, _) =>
        {
            profileName.Text = SelectedProfile?.Name ?? "";
            if (filePath.Text.Length > 0) await OpenFileAsync(filePath.Text);
        };
        foreach (var box in new[] { stampColumn, timeColumn, directionColumn, idColumn })
            box.SelectedIndexChanged += MappingChanged;
        pattern.TextChanged += MappingChanged;
        sheet.SelectedIndexChanged += LayoutChanged;
        separator.SelectedIndexChanged += LayoutChanged;
        headers.ValueChanged += LayoutChanged;
        applyLayout.Click += async (_, _) =>
        {
            var chosenSheet = sheet.SelectedItem as string;
            bool newSheet = chosenSheet != source?.Source;
            var options = new SourceOptions(chosenSheet,
                separator.SelectedIndex < 0 ? null : Delimiters[separator.SelectedIndex],
                newSheet ? null : (int)headers.Value);
            await OpenFileAsync(filePath.Text, options);
        };
        previewButton.Click += async (_, _) => await PreviewAsync();
        saveProfile.Click += SaveProfile;
        commit.Click += async (_, _) => await ImportAsync();
        historyButton.Click += (_, _) => Ui.Try(this, () =>
        {
            using var history = new ImportHistoryForm(session);
            history.ShowDialog(this);
        });
        close.Click += (_, _) => { if (busy) operation?.Cancel(); else Close(); };
        FormClosing += (_, e) =>
        {
            if (!busy) return;
            e.Cancel = true;
            operation?.Cancel();
        };
        UpdateActions();
    }

    private void LoadProfiles(long? select = null)
    {
        profiles.Items.Clear();
        profiles.Items.Add(Auto);
        int index = 0;
        foreach (var p in session.ImportProfiles())
        {
            int added = profiles.Items.Add(new Option(p));
            if (p.Id == select) index = added;
        }
        profiles.SelectedIndex = index;
    }

    private async void Browse(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Choose an attendance export",
            Filter = "Attendance logs|*.dat;*.txt;*.csv;*.xls;*.xlsx;*.mdb|Text logs|*.dat;*.txt;*.csv|Excel workbooks|*.xls;*.xlsx|Access databases|*.mdb",
            CheckFileExists = true,
            RestoreDirectory = true
        };
        if (dialog.ShowDialog(this) == DialogResult.OK) await OpenFileAsync(dialog.FileName);
    }

    private void UpdateActions()
    {
        files.Enabled = !busy;
        layout.Enabled = !busy && source != null;
        historyButton.Enabled = !busy;
        saveProfile.Enabled = previewButton.Enabled = !busy && source != null && !layoutChanged;
        commit.Enabled = !busy && preview != null;
        commit.BackColor = commit.Enabled ? Color.FromArgb(47, 102, 144) : Color.FromArgb(228, 231, 235);
        commit.Text = preview is { Ready: 0 } ? "Record &batch only" : "&Import punches";
        close.Text = busy ? "Cancel" : "Close";
    }

    private void Message(string text, bool error = false)
    {
        status.Text = text;
        status.ForeColor = error ? Color.FromArgb(179, 38, 30) : Ui.Muted;
    }

    private async Task WorkAsync(string text, Func<CancellationToken, Task> work)
    {
        if (busy) return;
        using var cts = new CancellationTokenSource();
        operation = cts;
        busy = true;
        UpdateActions();
        Message(text);
        try { await work(cts.Token); }
        catch (OperationCanceledException) { Message("Canceled. No changes were saved."); }
        catch (Exception ex) { Message(ex.Message, true); }
        finally
        {
            operation = null;
            busy = false;
            UpdateActions();
        }
    }

    private void ClearPreview()
    {
        preview = null;
        all = [];
        counts.Text = "";
        filter.SelectedIndex = 0;
        search.Clear();
        FilterRows();
        UpdateActions();
    }

    private void MappingChanged(object? sender, EventArgs e)
    {
        if (filling || busy) return;
        ClearPreview();
        Message(layoutChanged ? "Choose Read columns to apply the layout." : "Choose Preview to validate the new mapping.");
    }

    private void LayoutChanged(object? sender, EventArgs e)
    {
        if (filling || busy) return;
        layoutChanged = true;
        MappingChanged(sender, e);
    }

    internal Task OpenFileAsync(string path, SourceOptions? layoutOverride = null) =>
        WorkAsync("Reading the attendance export…", async cancel =>
        {
            ClearPreview();
            filePath.Text = path;
            filePath.SelectionStart = path.Length;
            filePath.ScrollToCaret();
            formatLabel.Text = "";
            if (layoutOverride == null) source = null;
            else layoutChanged = true;
            var profile = layoutOverride == null ? SelectedProfile : null;
            var options = layoutOverride ?? new SourceOptions(profile?.Source, profile?.Delimiter, profile?.HeaderRows);
            var file = await Task.Run(() => AttendanceFile.Open(path, options with { Cancellation = cancel }), cancel);
            cancel.ThrowIfCancellationRequested();
            var mapping = profile?.Resolve(file) ?? file.Suggested;
            source = file;
            FillLayout(file, mapping);
            if (mapping.User >= 0 && mapping.Timestamp >= 0)
                await CalculatePreview(cancel);
            else
                Message("Select the biometric ID and timestamp columns, then choose Preview.");
        });

    private void FillLayout(AttendanceFile file, ColumnMapping mapping)
    {
        filling = true;
        try
        {
            formatLabel.Text = file.Format;
            sheet.Items.Clear();
            sheet.Items.AddRange(file.Sources.ToArray());
            if (file.Source != null) sheet.SelectedItem = file.Source;
            sheet.Enabled = file.Sources.Count > 1;
            separator.SelectedIndex = Array.IndexOf(Delimiters, file.Delimiter);
            separator.Enabled = file.Delimiter != null;
            headers.Enabled = file.Format != "MDB";
            headers.Value = file.HeaderRows;
            void Fill(ComboBox box, int? index, bool optional = false)
            {
                box.Items.Clear();
                box.Items.Add(optional ? "None" : "Select column");
                box.Items.AddRange(file.Columns.ToArray());
                box.SelectedIndex = 0;
                if (file.Columns.FirstOrDefault(c => c.Index == index) is { } col) box.SelectedItem = col;
                box.DropDownWidth = Math.Max(box.Width, LogicalToDeviceUnits(320));
            }
            Fill(idColumn, mapping.User);
            Fill(stampColumn, mapping.Timestamp);
            Fill(timeColumn, mapping.Time, true);
            Fill(directionColumn, mapping.Direction, true);
            pattern.Text = mapping.TimestampFormat ?? Auto;
            layoutChanged = false;
        }
        finally { filling = false; }
    }

    private ColumnMapping Mapping()
    {
        static int? Index(ComboBox box) => (box.SelectedItem as Column)?.Index;
        string value = pattern.Text.Trim();
        return new(Index(idColumn) ?? -1, Index(stampColumn) ?? -1, Index(timeColumn),
            Index(directionColumn), value is "" or Auto ? null : value);
    }

    private void SaveProfile(object? sender, EventArgs e)
    {
        if (source == null || layoutChanged) return;
        try
        {
            string name = profileName.Text.Trim();
            long id = SelectedProfile is { } current && current.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
                ? current.Id : 0;
            if (id != 0 && MessageBox.Show(this, $"Update the saved mapping for {name}?",
                "Update mapping", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            var profile = session.SaveImportProfile(name, source, Mapping(), id);
            LoadProfiles(profile.Id);
            ClearPreview();
            Message("Profile saved. Choose Preview to check this file before importing.");
        }
        catch (Exception ex) { Message(ex.Message, true); }
    }

    private Task PreviewAsync() => WorkAsync("Validating rows and checking for duplicates…", CalculatePreview);

    private async Task CalculatePreview(CancellationToken cancel)
    {
        ClearPreview();
        if (source == null || layoutChanged) return;
        var mapping = Mapping();
        var file = source;
        long? profileId = null;
        if (SelectedProfile is { } selected && selected.Matches(file, mapping))
            profileId = selected.Id;
        var result = await Task.Run(() => session.PreviewImport(file, mapping, profileId, cancel), cancel);
        cancel.ThrowIfCancellationRequested();
        preview = result;
        all = result.Lines;
        counts.Text = $"Ready {result.Ready:N0}      Duplicates {result.Duplicates:N0}      Rejected {result.Rejected:N0}";
        FilterRows();
        Message(result.Ready == 0
            ? "No new punches. Review the reasons or record just the batch and rejected row numbers."
            : "Preview only. Check the ID, time and direction. Import saves all ready rows, including rows hidden by filters.");
    }

    private Task ImportAsync() => WorkAsync("Saving attendance…", async cancel =>
    {
        if (preview == null) return;
        var snapshot = preview;
        var result = await Task.Run(() => session.CommitImport(snapshot, cancel), cancel);
        preview = null;
        all = result.Lines;
        filter.SelectedIndex = 0;
        search.Clear();
        FilterRows();
        counts.Text = $"Imported {result.Imported:N0}      Duplicates {result.Duplicates:N0}      Rejected {result.Rejected:N0}";
        Message($"Batch {result.BatchId} saved. Filter by Rejected to review rows that need attention.");
        status.ForeColor = result.Rejected == 0 ? Ui.Success : Ui.Warning;
    });

    private void FilterRows()
    {
        var text = search.Text.Trim();
        var statusFilter = filter.SelectedIndex > 0 ? (PunchStatus?)(filter.SelectedIndex - 1) : null;
        bool Match(string? value) => value?.Contains(text, StringComparison.OrdinalIgnoreCase) == true;
        shown = statusFilter == null && text == "" ? all :
            all.Where(row => (statusFilter == null || row.Status == statusFilter) &&
                (text.Length == 0 || Match(row.Row.ToString()) || Match(row.BiometricId) ||
                    Match(row.Employee) || Match(row.Detail))).ToArray();
        grid.RowCount = shown.Count;
        grid.Invalidate();
        rowCount.Text = all.Count == 0 ? "" : $"Showing {shown.Count:N0} of {all.Count:N0} rows";
    }

    private void ReadCell(object? sender, DataGridViewCellValueEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= shown.Count) return;
        var row = shown[e.RowIndex];
        e.Value = e.ColumnIndex switch
        {
            0 => row.Row, 1 => row.BiometricId, 2 => row.Employee,
            3 => row.LocalTime?.ToString("yyyy-MM-dd HH:mm:ss"), 4 => row.Direction,
            5 => row.Status.ToString(), 6 => row.Detail, _ => null
        };
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.F)) { search.Focus(); search.SelectAll(); return true; }
        if (keyData == Keys.Escape) { close.PerformClick(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
