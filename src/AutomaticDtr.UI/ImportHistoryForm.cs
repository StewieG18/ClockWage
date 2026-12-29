using AutomaticDtr.Models;
using AutomaticDtr.Services;
using AutomaticDtr.Services.Imports;

namespace AutomaticDtr.UI;

internal partial class ImportHistoryForm : Form
{
    private readonly OfficeSession session;
    private readonly IReadOnlyList<ImportBatch> history;
    private IReadOnlyList<Rejection> rejected = [];
    private IReadOnlyList<RecordedPunch> punches = [];
    private bool updating;

    public ImportHistoryForm(OfficeSession session)
    {
        InitializeComponent();
        this.session = session;
        history = session.ImportHistory();
        Ui.Grid(batches, ("Batch", 56), ("File", 176), ("Type", 58), ("Imported (PH)", 140),
            ("Operator", 108), ("Punches", 80), ("Duplicates", 96), ("Rejected", 80));
        Ui.Grid(rows, ("Row", 70), ("Biometric ID", 124), ("Local date and time", 172),
            ("Direction", 100), ("Reason", 320));
        rows.VirtualMode = true;
        rows.CellValueNeeded += ReadCell;
        filter.Items.AddRange(["Rejected rows", "Imported punches"]);
        filter.SelectedIndex = 0;
        filter.SelectedIndexChanged += (_, _) => LoadDetails();
        search.TextChanged += (_, _) => FilterBatches();
        batches.CurrentCellChanged += (_, _) =>
        {
            if (!updating) LoadDetails();
        };
        FilterBatches();
    }

    private void FilterBatches()
    {
        updating = true;
        string text = search.Text.Trim();
        batches.Rows.Clear();
        foreach (var item in history)
        {
            if (!item.FileName.Contains(text, StringComparison.OrdinalIgnoreCase) &&
                !item.Username.Contains(text, StringComparison.OrdinalIgnoreCase) &&
                !item.Id.ToString().Contains(text)) continue;
            Ui.AddRow(batches, item, item.Id, item.FileName, item.Format,
                item.ImportedUtc.AddHours(8).ToString("dd MMM yyyy HH:mm"), item.Username,
                item.Imported, item.Duplicates, item.Rejected);
        }
        Ui.SelectRow(batches, 0);
        updating = false;
        LoadDetails();
    }

    private void LoadDetails()
    {
        rows.RowCount = 0;
        punches = [];
        rejected = [];
        detail.Text = "";
        info.Text = history.Count == 0 ? "No attendance files have been imported." : "No matching batches.";
        if (batches.CurrentRow?.Tag is not ImportBatch item) return;
        bool errors = filter.SelectedIndex == 0;
        rows.Columns[4].Visible = errors;
        for (int i = 1; i <= 3; i++) rows.Columns[i].Visible = !errors;
        detail.Text = $"Batch {item.Id}    {item.FileName}";
        Ui.Try(this, () =>
        {
            if (errors) rejected = session.ImportRejections(item.Id);
            else punches = session.ImportedPunches(item.Id);
            rows.RowCount = errors ? rejected.Count : punches.Count;
            info.Text = errors
                ? $"{rejected.Count:N0} rejected rows. Correct these in the source export and import again."
                : $"{punches.Count:N0} punches saved. Duplicate punches were skipped.";
        });
    }

    private void ReadCell(object? sender, DataGridViewCellValueEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (e.RowIndex < rejected.Count)
        {
            var item = rejected[e.RowIndex];
            e.Value = e.ColumnIndex == 0 ? item.Row.ToString() : PunchLine.Explain(item.Code);
        }
        else if (e.RowIndex < punches.Count)
        {
            var item = punches[e.RowIndex];
            e.Value = e.ColumnIndex switch
            {
                0 => item.Row, 1 => item.BiometricId, 2 => item.LocalTime.ToString("yyyy-MM-dd HH:mm:ss"),
                3 => item.Direction, _ => null
            };
        }
    }
}
