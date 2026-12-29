using ClosedXML.Excel;

namespace AutomaticDtr.Services;

public static class ExcelReport
{
    public static void Write(OfficeReport report, Stream destination)
    {
        using var book = new XLWorkbook();
        var sheet = book.Worksheets.Add(report.Title);
        int width = report.Columns.Length;
        var navy = XLColor.FromHtml("#1F3A5F");
        var blue = XLColor.FromHtml("#D6E4F0");
        sheet.Style.Font.FontName = "Segoe UI";
        sheet.Style.Font.FontSize = 10;
        sheet.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        sheet.RowHeight = 20;
        void Banner(int row, string text, bool dark)
        {
            var block = sheet.Range(row, 1, row, width).Merge();
            block.FirstCell().Value = text;
            block.Style.Font.Bold = true;
            block.Style.Fill.BackgroundColor = dark ? navy : blue;
            block.Style.Font.FontColor = dark ? XLColor.White : navy;
            sheet.Row(row).Height = 24;
        }
        Banner(1, $"Automatic DTR     /     {report.Title}     /     {report.Status}", true);
        Banner(2, report.Person, false);
        Banner(3, $"{report.Department}     /     {report.Range}", false);
        for (int i = 0; i < width; i++)
        {
            var col = report.Columns[i];
            sheet.Column(i + 1).Width = Math.Max(11, col.Width / 4.6);
            if (col.Right) sheet.Column(i + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            sheet.Cell(5, i + 1).Value = col.Title;
        }
        var header = sheet.Range(5, 1, 5, width);
        header.Style.Fill.BackgroundColor = navy;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Font.Bold = true;
        int row = 6;
        foreach (var record in report.Rows.Append(report.Totals))
        {
            for (int i = 0; i < width; i++)
            {
                var cell = sheet.Cell(row, i + 1);
                switch (record[i])
                {
                    case null: break;
                    case decimal money:
                        cell.Value = money;
                        cell.Style.NumberFormat.Format = "#,##0.00";
                        break;
                    case TimeSpan time:
                        cell.Value = time;
                        // Excel built-in elapsed-time format preserves totals beyond 24 hours.
                        cell.Style.NumberFormat.NumberFormatId = 46;
                        break;
                    case DateOnly date:
                        cell.Value = date.ToDateTime(TimeOnly.MinValue);
                        cell.Style.NumberFormat.Format = "dd mmm yyyy";
                        break;
                    case DateTime timestamp:
                        cell.Value = timestamp;
                        cell.Style.NumberFormat.Format = "dd mmm hh:mm";
                        break;
                    default:
                        // Assign literal text even for notes that begin with '='.
                        string value = OfficeReport.Display(record[i]);
                        cell.Value = value;
                        cell.Style.Alignment.WrapText = true;
                        int chars = Math.Max(1, (int)sheet.Column(i + 1).Width - 3);
                        sheet.Row(row).Height = Math.Max(sheet.Row(row).Height, 18 * Math.Ceiling((double)value.Length / chars));
                        break;
                }
            }
            if (row % 2 == 0) sheet.Range(row, 1, row, width).Style.Fill.BackgroundColor = XLColor.FromHtml("#F4F5F7");
            row++;
        }
        var totals = sheet.Range(row - 1, 1, row - 1, width);
        totals.Style.Font.Bold = true;
        totals.Style.Fill.BackgroundColor = blue;
        Banner(row, report.Summary, true);
        if (!report.Landscape)
        {
            sheet.Cell(row + 1, 1).Value = "Net pay (PHP)";
            var net = sheet.Cell(row + 1, width);
            net.Value = (decimal)report.Totals[2]! - (decimal)report.Totals[3]!;
            net.Style.NumberFormat.Format = "#,##0.00";
            net.Style.Font.Bold = true;
        }
        else Banner(row + 1, "* Corrected day. Durations use hours, minutes and seconds. OT and night hours are included in worked time.", false);
        sheet.SheetView.FreezeRows(5);
        sheet.PageSetup.PageOrientation = report.Landscape ? XLPageOrientation.Landscape : XLPageOrientation.Portrait;
        sheet.PageSetup.PaperSize = XLPaperSize.A4Paper;
        sheet.PageSetup.SetRowsToRepeatAtTop(1, 5);
        sheet.PageSetup.FitToPages(1, 0);
        book.SaveAs(destination);
    }
}
