using System.Drawing.Printing;
using AutomaticDtr.Services;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace AutomaticDtr.UI;

// The preview, print driver and PDF all consume the same measured page layout.
internal sealed class ReportPages
{
    private sealed record Row(string[][] Lines, double Height);
    private readonly List<List<Row>> pages = [[]];
    private readonly OfficeReport report;
    private readonly int width, height;
    private const int Margin = 32;
    private readonly double[] widths;
    private readonly XFont body;
    private readonly XFont bold;
    private readonly XFont small = new("Segoe UI", 8);
    private readonly XFont title = new("Segoe UI", 19, XFontStyleEx.Bold);
    private readonly XFont subtitle = new("Segoe UI", 12, XFontStyleEx.Bold);
    private readonly XBrush ink = new XSolidBrush(XColor.FromArgb(31, 41, 51));
    private readonly XBrush navy = new XSolidBrush(XColor.FromArgb(31, 58, 95));
    private readonly XBrush muted = new XSolidBrush(XColor.FromArgb(95, 107, 122));
    private readonly XBrush pale = new XSolidBrush(XColor.FromArgb(223, 235, 245));
    private readonly XBrush stripe = new XSolidBrush(XColor.FromArgb(244, 245, 247));
    private readonly XPen border = new(XColor.FromArgb(208, 213, 221), 0.65);
    private int Usable => width - Margin * 2;
    public int Count => pages.Count;

    public ReportPages(OfficeReport report)
    {
        this.report = report;
        (width, height) = report.Landscape ? (842, 595) : (595, 842);
        body = new XFont("Segoe UI", report.Landscape ? 8 : 9);
        bold = new XFont("Segoe UI", report.Landscape ? 8 : 9, XFontStyleEx.Bold);
        int sum = report.Columns.Sum(c => c.Width);
        widths = report.Columns.Select(c => (double)Usable * c.Width / sum).ToArray();
        using var measure = XGraphics.CreateMeasureContext(new XSize(width, height), XGraphicsUnit.Point, XPageDirection.Downwards);
        double y = 128;
        foreach (var row in report.Rows)
        {
            string[][] lines = row.Select((cell, i) => Wrap(measure, OfficeReport.Display(cell), widths[i] - 10)).ToArray();
            double space = (report.Landscape ? 17 : 22) + (lines.Max(c => c.Length) - 1) * 12;
            if (y + space > height - 117 && pages[^1].Count > 0)
            {
                pages.Add([]);
                y = 128;
            }
            pages[^1].Add(new Row(lines, space));
            y += space;
        }
    }

    private string[] Wrap(XGraphics g, string text, double size)
    {
        var lines = new List<string>();
        while (g.MeasureString(text, body).Width > size && text.Length > 1)
        {
            int cut = text.Length - 1;
            while (cut > 1 && g.MeasureString(text[..cut], body).Width > size) cut--;
            int space = text.LastIndexOf(' ', cut);
            if (space > 0) cut = space;
            lines.Add(text[..cut]);
            text = text[cut..].TrimStart();
        }
        lines.Add(text);
        return lines.ToArray();
    }

    private void Draw(XGraphics g, int index)
    {
        void Text(string value, XFont font, XBrush brush, double x, double y, double w, double h, bool right = false)
        {
            if (value.Length == 0) return;
            // Keep identifiers and totals inside their field even on a long record.
            double measured = g.MeasureString(value, font).Width;
            if (measured > w) font = new XFont("Segoe UI", font.Size * w / measured, font.Style);
            g.DrawString(value, font, brush, new XRect(x, y, w, h),
                right ? XStringFormats.CenterRight : XStringFormats.CenterLeft);
        }
        g.DrawRectangle(navy, Margin, 24, Usable, 3);
        Text(report.Title, title, navy, Margin, 32, Usable - 200, 30);
        Text(report.Status.ToUpperInvariant(), bold, navy, width - Margin - 170, 32, 170, 16, true);
        Text(report.Range, body, ink, width - Margin - 200, 47, 200, 16, true);
        Text(report.Person, subtitle, ink, Margin, 63, Usable, 18);
        Text(report.Department, body, muted, Margin, 82, Usable, 16);
        g.DrawRectangle(navy, Margin, 106, Usable, 22);
        double x = Margin;
        for (int i = 0; i < widths.Length; i++)
        {
            var column = report.Columns[i];
            Text(column.Title, bold, XBrushes.White, x + 5, 106, widths[i] - 10, 22, column.Right);
            x += widths[i];
        }
        double y = 128;
        int number = 0;
        foreach (var row in pages[index])
        {
            if (number++ % 2 == 1) g.DrawRectangle(stripe, Margin, y, Usable, row.Height);
            x = Margin;
            for (int i = 0; i < widths.Length; i++)
            {
                var lines = row.Lines[i];
                var top = y + (row.Height - lines.Length * 12) / 2;
                foreach (string line in lines)
                {
                    Text(line, body, ink, x + 5, top, widths[i] - 10, 12, report.Columns[i].Right);
                    top += 12;
                }
                x += widths[i];
            }
            y += row.Height;
        }
        if (index == Count - 1)
        {
            g.DrawRectangle(pale, Margin, y, Usable, 24);
            x = Margin;
            for (int i = 0; i < widths.Length; i++)
            {
                Text(OfficeReport.Display(report.Totals[i]), bold, navy, x + 5, y, widths[i] - 10, 24, report.Columns[i].Right);
                x += widths[i];
            }
            Text(report.Summary, report.Landscape ? bold : subtitle, navy, Margin, y + 30, Usable, 22, !report.Landscape);
            if (report.Landscape)
                Text("* Corrected day. Durations use hours and minutes. Worked time includes OT and night hours.",
                    small, muted, Margin, y + 52, Usable, 14);
        }
        else Text("Continued on the next page", small, muted, Margin, y + 5, Usable, 16);
        g.DrawLine(border, Margin, height - 40, width - Margin, height - 40);
        Text("Automatic DTR    /    Confidential", small, muted, Margin, height - 37, 230, 18);
        Text($"Page {index + 1} of {Count}", small, muted, width - Margin - 120, height - 37, 120, 18, true);
    }

    public Bitmap Page(int index, double scale = 2)
    {
        var image = new Bitmap((int)Math.Ceiling(width * scale), (int)Math.Ceiling(height * scale));
        image.SetResolution(72, 72);
        using var graphics = Graphics.FromImage(image);
        graphics.Clear(Color.White);
        using var g = XGraphics.FromGraphics(graphics, new XSize(image.Width, image.Height));
        g.ScaleTransform(scale);
        Draw(g, index);
        return image;
    }

    public void Pdf(Stream output)
    {
        using var pdf = new PdfDocument();
        pdf.Info.Title = report.Title;
        pdf.Info.Author = "Automatic DTR";
        for (int i = 0; i < Count; i++)
        {
            var page = pdf.AddPage();
            page.Width = XUnit.FromPoint(width);
            page.Height = XUnit.FromPoint(height);
            using var graphics = XGraphics.FromPdfPage(page);
            Draw(graphics, i);
        }
        pdf.Save(output, false);
    }

    public PrintDocument PrintDocument()
    {
        var document = new PrintDocument { DocumentName = report.Title };
        document.DefaultPageSettings.Landscape = report.Landscape;
        document.DefaultPageSettings.Margins = new Margins(30, 30, 30, 30);
        int index = 0;
        document.BeginPrint += (_, _) => index = 0;
        document.PrintPage += (_, e) =>
        {
            using var bitmap = Page(index++, 3.5);
            var area = e.MarginBounds;
            float scale = Math.Min((float)area.Width / width, (float)area.Height / height);
            e.Graphics!.DrawImage(bitmap, area.Left + (area.Width - width * scale) / 2, area.Top, width * scale, height * scale);
            e.HasMorePages = index < Count;
        };
        return document;
    }
}
