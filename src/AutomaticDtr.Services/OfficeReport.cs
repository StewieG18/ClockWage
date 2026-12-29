using AutomaticDtr.Models;
using System.Globalization;

namespace AutomaticDtr.Services;

public sealed record ReportColumn(string Title, int Width, bool Right = false);

public sealed record OfficeReport(string Title, string Status, Payee Employee, DateOnly From, DateOnly Through,
    ReportColumn[] Columns, List<object?[]> Rows, object?[] Totals, string Summary, bool Landscape)
{
    private static readonly CultureInfo Ph = CultureInfo.GetCultureInfo("en-PH");
    public string Range => $"{From.ToString("dd MMM yyyy", Ph)} - {Through.ToString("dd MMM yyyy", Ph)}";
    public string Person => $"{Employee.Number}   /   {Employee.Name}";
    public string Department => $"{Employee.Department}   /   {Employee.Position}";

    public static string Display(object? value) => value switch
    {
        DateOnly d => d.ToString("dd MMM yy", Ph),
        DateTime t => t.ToString("dd MMM HH:mm", Ph),
        TimeSpan duration => $"{(int)duration.TotalHours}:{duration.Minutes:00}",
        decimal amount => amount.ToString("N2", Ph),
        _ => value?.ToString() ?? ""
    };
}

public sealed partial class OfficeSession
{
    public void CheckReportAccess()
    {
        using var store = Open();
    }

    public void LogReport(OfficeReport report, string action)
    {
        if (action is not ("ExportPDF" or "ExportExcel" or "Print"))
            throw new ArgumentException("Choose a report output.");
        using var store = Open(write: true);
        store.Audit(User.Id, action, "Report", report.Employee.Id, $"{report.Title} | {report.Status} | {report.Range}");
        store.Commit();
    }

    public IReadOnlyList<Payee> ReportEmployees(long? period, DateOnly asOf)
    {
        using var store = Open();
        if (period != null) return store.Payees(period.Value);
        return store.Employees(asOf).Where(e => e.Assignment != null).Select(Identity).ToArray();
    }

    public OfficeReport DtrReport(long employee, DateOnly start, DateOnly end)
    {
        using var store = Open();
        var sheet = ReadDtr(store, employee, start, end);
        if (sheet.Days.Count == 0) throw new InvalidOperationException("No scheduled dates for this employee in that range.");
        var who = Identity(store.Employees(end).Single(e => e.Id == employee));
        if (sheet.Days.All(d => d.Locked))
        {
            var cutoff = store.Cutoffs().FirstOrDefault(p => p.Locked && p.From <= start && p.Through >= end);
            if (cutoff != null) who = store.Payees(cutoff.Id).FirstOrDefault(p => p.Id == employee) ?? who;
        }
        string status = sheet.Days.All(d => d.Locked) ? "Finalized" :
            sheet.Days.Any(d => d.NeedsSave || d.Record.Status == "Pending") ? "Preview" : "Saved";
        var rows = new List<object?[]>();
        foreach (var d in sheet.Days)
        {
            var r = d.Record;
            string day = r.RestDay ? (r.DayType == CalendarDayType.Ordinary ? "Rest day" : r.DayType.Label() + " / rest")
                : r.DayType.Label();
            rows.Add([r.Date, day, r.Status + (d.Corrected ? " *" : ""), r.TimeIn, r.TimeOut,
                TimeSpan.FromMinutes(r.Worked), TimeSpan.FromMinutes(r.Breaks), TimeSpan.FromMinutes(r.Late),
                TimeSpan.FromMinutes(r.Undertime), TimeSpan.FromMinutes(r.Overtime), TimeSpan.FromMinutes(r.Night),
                TimeSpan.FromMinutes(r.NightOvertime)]);
        }
        int Count(string status) => sheet.Days.Count(d => d.Record.Status == status);
        TimeSpan Total(Func<DtrRecord, int> pick) => TimeSpan.FromMinutes(sheet.Days.Sum(d => pick(d.Record)));
        return new("Daily time record", status, who, start, end,
            [new("Work date", 64), new("Day type", 106), new("Status", 76), new("In", 79), new("Out", 79),
             new("Worked", 57, true), new("Break", 48, true), new("Late", 43, true), new("Under", 49, true),
             new("OT", 43, true), new("Night", 48, true), new("Night OT", 58, true)],
            rows, ["Totals", null, null, null, null, Total(r => r.Worked), Total(r => r.Breaks), Total(r => r.Late),
                Total(r => r.Undertime), Total(r => r.Overtime), Total(r => r.Night), Total(r => r.NightOvertime)],
            $"Present {Count("Present")}     Absent {Count("Absent")}     Incomplete {Count("Incomplete")}     Pending {Count("Pending")}     Paid leave {Count("Paid Leave")}     Unpaid leave {Count("Unpaid Leave")}", true);
    }

    public OfficeReport PayslipReport(long period, long employee)
    {
        var payroll = ReviewPayroll(period);
        var slip = payroll.Slips.SingleOrDefault(s => s.Employee.Id == employee)
            ?? throw new ArgumentException("Select an employee included in the cutoff.");
        if (!slip.Ready) throw new InvalidOperationException(slip.Problem);
        var rows = new List<object?[]>();
        foreach (var item in slip.Items)
            rows.Add([item.Refund ? "Refund" : item.Category, item.Description,
                item.Deduct ? null : item.Amount, item.Deduct ? item.SignedAmount : null]);
        return new("Payslip", payroll.Period.Locked ? "Finalized" : "Draft", slip.Employee,
            payroll.Period.From, payroll.Period.Through, [new("Item", 107), new("Description", 222),
            new("Earnings (PHP)", 102, true), new("Deductions (PHP)", 108, true)],
            rows, ["Totals", null, slip.Gross, slip.Deductions],
            $"Net pay   PHP {OfficeReport.Display(slip.Net)}", false);
    }
}
