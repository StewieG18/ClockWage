using System.Drawing.Printing;
using AutomaticDtr.Models;
using AutomaticDtr.Services;
using AutomaticDtr.UI;
using ClosedXML.Excel;
using PdfSharp.Pdf.IO;
using Xunit;
using static AutomaticDtr.Tests.FormTest;

namespace AutomaticDtr.Tests;

public sealed class ReportTests
{
    private static void VerifyFile(OfficeReport report, string sample)
    {
        var pages = new ReportPages(report);
        using var pdf = new MemoryStream();
        pages.Pdf(pdf);
        pdf.Position = 0;
        using (var read = PdfReader.Open(pdf, PdfDocumentOpenMode.Import))
        {
            Assert.Equal(pages.Count, read.PageCount);
            Assert.Equal(report.Landscape, read.Pages[0].Width.Point > read.Pages[0].Height.Point);
        }
        using var excel = new MemoryStream();
        ExcelReport.Write(report, excel);
        excel.Position = 0;
        using var book = new XLWorkbook(excel);
        var sheet = book.Worksheet(1);
        Assert.Contains("Sofia Santos", sheet.Cell(2, 1).GetString());
        if (report.Landscape)
        {
            Assert.Equal(TimeSpan.FromMinutes(2490), sheet.Cell(13, 6).GetTimeSpan());
            Assert.Equal(TimeSpan.FromMinutes(120), sheet.Cell(13, 10).GetTimeSpan());
        }
        else
        {
            Assert.Equal(4110.25m, sheet.Cell(8 + report.Rows.Count, 4).GetValue<decimal>());
            Assert.DoesNotContain(sheet.CellsUsed(), c => c.HasFormula);
        }
        using var print = pages.PrintDocument();
        if (PrinterSettings.InstalledPrinters.Count > 0)
        {
            print.PrinterSettings.PrinterName = PrinterSettings.InstalledPrinters[0];
            var controller = new PreviewPrintController();
            print.PrintController = controller;
            print.Print();
            var rendered = controller.GetPreviewPageInfo();
            Assert.Equal(pages.Count, rendered.Length);
            foreach (var page in rendered)
            {
                Assert.True(page.Image!.Size.Width > 0);
                page.Image.Dispose();
            }
        }
        if (Environment.GetEnvironmentVariable("DTR_TEST_PREVIEW") == "1")
        {
            File.WriteAllBytes(Path.Combine(AppContext.BaseDirectory, sample + ".pdf"), pdf.ToArray());
            File.WriteAllBytes(Path.Combine(AppContext.BaseDirectory, sample + ".xlsx"), excel.ToArray());
        }
    }

    [Fact]
    public Task PrintedPdfAndExcelAgreeWithFinalizedSlipAndDtr() => RunDesktop(database =>
    {
        var access = new AccessService(database);
        access.CreateFirstAdmin("Manager", "Test1!");
        using var session = access.SignIn("Manager", "Test1!");
        long id = DtrTests.CreateEmployee(session);
        var monday = DtrTests.Monday;
        session.AddWage(id, new(monday, RateType.Daily, 800));
        DtrTests.ImportSample(session);
        var wed = monday.AddDays(2);
        session.CorrectDtr(session.PreviewDtr(id, wed, wed).Days.Single(), DtrAction.ReplaceTimes, "Supervisor approved",
            wed.ToDateTime(new(8, 0)), wed.ToDateTime(new(17, 0)));
        var cutoff = session.CreateCutoff(monday, monday.AddDays(6));
        session.AddAdjustment(cutoff, id, "Allowance", "Meal allowance", 50.25m);
        session.AddAdjustment(cutoff, id, "Deduction", "Uniform", 40);
        long advance = session.IssueAdvance(id, monday, 500);
        session.AddAdjustment(cutoff, id, "Advance Repayment", "First installment", 100, advance);
        Assert.Equal("Draft", session.PayslipReport(cutoff, id).Status);
        session.FinalizePayroll(session.ReviewPayroll(cutoff));
        var dtr = session.DtrReport(id, monday, monday.AddDays(6));
        var slip = session.PayslipReport(cutoff, id);
        Assert.Equal("Finalized", dtr.Status);
        Assert.Equal("Finalized", slip.Status);
        Assert.Equal("Net pay   PHP 4,110.25", slip.Summary);
        VerifyFile(slip, "sample-payslip");
        VerifyFile(dtr, "sample-dtr");
        session.LogReport(dtr, "ExportExcel");
        Assert.Contains(session.Activity(OfficeSession.Today, OfficeSession.Today),
            row => row.Action == "ExportExcel" && row.Area == "Report");
        using var office = new EmployeesForm(session, database);
        OpenHidden(office);
        ClickDialog<ReportsForm>(Get<Button>(office, "reportsButton"), form =>
        {
            Get<DateTimePicker>(form, "through").Value = new DateTime(2025, 2, 28);
            Get<DateTimePicker>(form, "from").Value = new DateTime(2025, 1, 6);
            Get<Button>(form, "preview").PerformClick();
            Assert.True(Get<Button>(form, "pdf").Enabled, Get<Label>(form, "message").Text);
            Assert.True(Get<Button>(form, "next").Enabled);
            Get<Button>(form, "next").PerformClick();
            Assert.StartsWith("2 of", Get<Label>(form, "pageNo").Text);
            Get<Button>(form, "previous").PerformClick();
            Snapshot(form, "report-dtr");
            Get<ComboBox>(form, "kind").SelectedIndex = 1;
            Assert.False(Get<Button>(form, "excel").Enabled);
            Get<Button>(form, "preview").PerformClick();
            Get<Button>(form, "zoom").PerformClick();
            Assert.True(Get<Button>(form, "excel").Enabled);
            Assert.True(Get<Button>(form, "print").Enabled);
            Snapshot(form, "report-pay");
        });
    });

    [Fact]
    public Task LongNoteAndLiteralTextSurviveMultipageOutput() => RunDesktop(database =>
    {
        var access = new AccessService(database);
        access.CreateFirstAdmin("Manager", "Test1!");
        using var session = access.SignIn("Manager", "Test1!");
        var id = DtrTests.CreateEmployee(session);
        var first = DtrTests.Monday;
        session.AddWage(id, new(first, RateType.Hourly, 100));
        var p = session.CreateCutoff(first, first);
        string text = "=1+1 " + new string('a', 140);
        for (int i = 0; i < 24; i++) session.AddAdjustment(p, id, "Allowance", text, 1.25m);
        var report = session.PayslipReport(p, id);
        var pages = new ReportPages(report);
        Assert.True(pages.Count > 1);
        using var pdf = new MemoryStream();
        pages.Pdf(pdf);
        pdf.Position = 0;
        using var read = PdfReader.Open(pdf, PdfDocumentOpenMode.Import);
        Assert.Equal(pages.Count, read.PageCount);
        using var excel = new MemoryStream();
        ExcelReport.Write(report, excel);
        excel.Position = 0;
        using var book = new XLWorkbook(excel);
        Assert.False(book.Worksheet(1).Cell(6, 2).HasFormula);
        Assert.Equal(text, book.Worksheet(1).Cell(6, 2).GetString());
    });
}
