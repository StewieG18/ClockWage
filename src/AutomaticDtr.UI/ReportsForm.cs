using System.Drawing.Printing;
using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class ReportsForm : Form
{
    private readonly OfficeSession session;
    private OfficeReport? report;
    private ReportPages? pages;
    private int index;
    private bool fitPage, loading;
    private bool IsSlip => kind.SelectedIndex == 1;
    private Payee? Employee => staff.SelectedItem as Payee;

    public ReportsForm(OfficeSession session, long? employee = null)
    {
        this.session = session;
        InitializeComponent();
        var now = OfficeSession.Today;
        from.Value = new DateTime(now.Year, now.Month, 1);
        through.Value = now.ToDateTime(TimeOnly.MinValue);
        cutoff.Items.AddRange(session.Cutoffs().ToArray());
        if (cutoff.Items.Count != 0) cutoff.SelectedIndex = 0;
        kind.Items.AddRange(["Daily time record", "Payslip"]);
        kind.SelectedIndex = 0;
        Configure(employee);
        kind.SelectedIndexChanged += (_, _) => Configure(Employee?.Id);
        cutoff.SelectedIndexChanged += (_, _) => Configure(Employee?.Id);
        through.ValueChanged += (_, _) =>
        {
            if (Ui.Day(through) < Ui.Day(from)) from.Value = through.Value;
            Configure(Employee?.Id);
        };
        from.ValueChanged += (_, _) =>
        {
            if (Ui.Day(through) < Ui.Day(from)) through.Value = from.Value;
            else ClearPreview();
        };
        staff.SelectedIndexChanged += (_, _) => { if (!loading) ClearPreview(); };
        preview.Click += (_, _) => Preview();
        previous.Click += (_, _) => ShowPage(index - 1);
        next.Click += (_, _) => ShowPage(index + 1);
        zoom.Click += (_, _) => { fitPage = !fitPage; Fit(); };
        viewer.ClientSizeChanged += (_, _) => Fit();
        excel.Click += (_, _) => Export(false);
        pdf.Click += (_, _) => Export(true);
        print.Click += (_, _) => Print();
        FormClosed += (_, _) => page.Image?.Dispose();
        if (Employee != null) Preview();
    }

    private void Configure(long? select)
    {
        loading = true;
        try
        {
            from.Visible = fromLabel.Visible = through.Visible = throughLabel.Visible = !IsSlip;
            cutoff.Visible = cutoffLabel.Visible = IsSlip;
            staff.Items.Clear();
            ClearPreview();
            if (IsSlip && cutoff.SelectedItem == null)
            {
                hint.Text = "Create a cutoff in Payroll first.";
                return;
            }
            long? period = IsSlip ? ((Cutoff)cutoff.SelectedItem!).Id : null;
            var employees = session.ReportEmployees(period, Ui.Day(through));
            staff.Items.AddRange(employees.ToArray());
            if (employees.Count != 0) staff.SelectedItem = employees.FirstOrDefault(e => e.Id == select) ?? employees[0];
            hint.Text = employees.Count == 0 ? "No employees available for this period."
                : IsSlip ? "Draft payslips can change until finalization. Check the cutoff before printing."
                         : "Dates use Philippine time. A preview includes any unsaved daily records.";
        }
        catch (Exception ex) { ReportError(ex); }
        finally { preview.Enabled = Employee != null; loading = false; }
    }

    private void ClearPreview()
    {
        report = null;
        pages = null;
        var old = page.Image;
        page.Image = null;
        old?.Dispose();
        page.Visible = false;
        previous.Enabled = next.Enabled = zoom.Enabled = excel.Enabled = pdf.Enabled = print.Enabled = false;
        pageNo.Text = "";
        message.ForeColor = Ui.Muted;
        message.Text = "Choose Preview to load the selected report.";
    }

    private void Preview()
    {
        ClearPreview();
        if (Employee == null) return;
        try
        {
            report = IsSlip ? session.PayslipReport(((Cutoff)cutoff.SelectedItem!).Id, Employee.Id)
                : session.DtrReport(Employee.Id, Ui.Day(from), Ui.Day(through));
            pages = new ReportPages(report);
            ShowPage(0);
            zoom.Enabled = excel.Enabled = pdf.Enabled = print.Enabled = true;
            message.Text = $"{report.Status}    ·    {report.Person}    ·    {report.Range}";
        }
        catch (Exception ex) { ReportError(ex); }
    }

    private void ShowPage(int number)
    {
        if (pages == null || number < 0 || number >= pages.Count) return;
        var old = page.Image;
        page.Image = pages.Page(index = number);
        old?.Dispose();
        page.Visible = true;
        pageNo.Text = $"{index + 1} of {pages.Count}";
        previous.Enabled = index > 0;
        next.Enabled = index + 1 < pages.Count;
        Fit();
    }

    private void Fit()
    {
        if (page.Image == null || viewer.ClientSize.Width < 40 || viewer.ClientSize.Height < 40) return;
        // Reserve scrollbar space even before it appears to avoid a resize loop.
        int width = viewer.Width - SystemInformation.VerticalScrollBarWidth - 26, height = viewer.Height - 26;
        double ratio = (double)page.Image.Width / page.Image.Height;
        if (fitPage) width = Math.Min(width, (int)(height * ratio));
        viewer.AutoScrollPosition = Point.Empty;
        page.SetBounds((viewer.ClientSize.Width - width) / 2, 10, width, (int)(width / ratio));
        zoom.Text = fitPage ? "Fit width" : "Fit page";
    }

    private void Export(bool asPdf)
    {
        if (pages == null || report == null) return;
        string extension = asPdf ? "pdf" : "xlsx";
        using var dialog = new SaveFileDialog
        {
            Filter = asPdf ? "PDF document (*.pdf)|*.pdf" : "Excel workbook (*.xlsx)|*.xlsx",
            DefaultExt = extension, AddExtension = true, OverwritePrompt = true,
            FileName = $"{report.Title}-{report.Employee.Id}-{report.From:yyyyMMdd}-{report.Through:yyyyMMdd}.{extension}"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            if (!Path.GetExtension(dialog.FileName).Equals("." + extension, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Use the .{extension} file extension.");
            session.CheckReportAccess();
            using var buffer = new MemoryStream();
            if (asPdf) pages.Pdf(buffer);
            else ExcelReport.Write(report, buffer);
            File.WriteAllBytes(dialog.FileName, buffer.ToArray());
            LogOutput(asPdf ? "ExportPDF" : "ExportExcel");
            message.ForeColor = Ui.Success;
            message.Text = $"Saved {dialog.FileName}";
        }
        catch (Exception ex) { ReportError(ex); }
    }

    private void Print()
    {
        if (pages == null) return;
        try
        {
            using var document = pages.PrintDocument();
            using var dialog = new PrintDialog { Document = document, UseEXDialog = true };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            session.CheckReportAccess();
            document.Print();
            LogOutput("Print");
        }
        catch (Exception ex) { ReportError(ex); }
    }

    private void LogOutput(string action)
    {
        try { session.LogReport(report!, action); }
        catch (Exception ex) { throw new InvalidOperationException("Output completed but logging failed. " + ex.Message, ex); }
    }

    private void ReportError(Exception ex)
    {
        message.ForeColor = Color.FromArgb(179, 38, 30);
        message.Text = ex.Message;
        if (session.SignedOut) DialogResult = DialogResult.Cancel;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F5) { Preview(); return true; }
        if (keyData == (Keys.Control | Keys.P)) { Print(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
