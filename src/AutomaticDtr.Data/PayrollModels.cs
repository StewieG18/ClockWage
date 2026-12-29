using System.ComponentModel;

namespace AutomaticDtr.Models;

public sealed record PayrollDay(DtrRecord Attendance, bool? HolidayQualified);

public sealed record PayRules
{
    [Browsable(false)] public long Id { get; init; }
    [Browsable(false)] public DateOnly From { get; init; }
    [Category("1  Workday and salary"), DisplayName("Standard minutes")]
    public int Standard { get; set; }
    [Category("2  Worked day rates"), DisplayName("Ordinary (%)")]
    public decimal Ordinary { get; set; }
    [Category("2  Worked day rates"), DisplayName("Rest day (%)")]
    public decimal Rest { get; set; }
    [Category("2  Worked day rates"), DisplayName("Special non-working (%)")]
    public decimal Special { get; set; }
    [Category("2  Worked day rates"), DisplayName("Special on rest day (%)")]
    public decimal SpecialRest { get; set; }
    [Category("2  Worked day rates"), DisplayName("Regular holiday (%)")]
    public decimal Regular { get; set; }
    [Category("2  Worked day rates"), DisplayName("Regular on rest day (%)")]
    public decimal RegularRest { get; set; }
    [Category("2  Worked day rates"), DisplayName("Company double pay (%)")]
    public decimal DoublePay { get; set; }
    [Category("3  Unworked days"), DisplayName("Regular holiday (%)")]
    public decimal UnworkedRegular { get; set; }
    [Category("3  Unworked days"), DisplayName("Require preceding workday")]
    public bool RequirePreceding { get; set; }
    [Category("3  Unworked days"), DisplayName("Paid leave qualifies")]
    public bool PaidLeaveQualifies { get; set; }
    [Category("3  Unworked days"), DisplayName("Special non-working (%)")]
    public decimal UnworkedSpecial { get; set; }
    [Category("3  Unworked days"), DisplayName("No work (%)")]
    public decimal NoWork { get; set; }
    [Category("4  Overtime and night hours"), DisplayName("Ordinary OT (%)")]
    public decimal OrdinaryOt { get; set; }
    [Category("4  Overtime and night hours"), DisplayName("OT on premium rate (%)")]
    public decimal PremiumOt { get; set; }
    [Category("4  Overtime and night hours"), DisplayName("Night differential (%)")]
    public decimal NightExtra { get; set; }
    [Category("4  Overtime and night hours"), DisplayName("Night start (HH:mm)")]
    public TimeSpan NightStart { get; set; }
    [Category("4  Overtime and night hours"), DisplayName("Night end (HH:mm)")]
    public TimeSpan NightEnd { get; set; }
    [Category("1  Workday and salary"), DisplayName("Half-day minutes")]
    public int? HalfMinutes { get; set; }
    [Category("1  Workday and salary"), DisplayName("Half-day pay (%)")]
    public decimal? HalfPay { get; set; }
    [Category("1  Workday and salary"), DisplayName("Monthly divisor (days)")]
    public decimal? MonthlyDivisor { get; set; }
}

public sealed record Cutoff(long Id, DateOnly From, DateOnly Through, DateTime? FinalizedUtc)
{
    public bool Locked => FinalizedUtc.HasValue;
    public override string ToString() => $"{From:dd MMM yyyy} – {Through:dd MMM yyyy}    {(Locked ? "Finalized" : "Draft")}";
}

public sealed record Payee(long Id, string Number, string Name, string Department, string Position)
{
    public override string ToString() => $"{Number}    {Name}";
}

public sealed record PayItem(string Category, string Description, decimal Amount, long? AdvanceId = null, long Id = 0)
{
    public bool Refund => Automatic && Category == "Allowance";
    public bool Deduct => Refund || Category is "Deduction" or "Advance Repayment";
    public decimal SignedAmount => Refund ? -Amount : Amount;
    public bool Automatic { get; init; }
    public bool Supplementary { get; init; }
    public bool ExemptTax { get; init; }
    public bool ExemptSss { get; init; }
    public bool Manual => !Automatic && Category is "Allowance" or "Deduction" or "Advance Repayment";
}

public sealed record Advance(long Id, DateOnly Issued, decimal Principal, decimal Remaining)
{
    public override string ToString() => $"#{Id}   {Issued:dd MMM yyyy}    PHP {Remaining:N2} available";
}
