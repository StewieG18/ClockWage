using AutomaticDtr.Models;
using System.Globalization;

namespace AutomaticDtr.Services;

public sealed record Payslip(Payee Employee, IReadOnlyList<PayItem> Items, IReadOnlyList<PayrollDay> Days,
    IReadOnlyList<string> Issues)
{
    public StatutoryResult? Statutory { get; init; }
    public decimal Gross => Items.Where(i => !i.Deduct).Sum(i => i.Amount);
    public decimal Deductions => Items.Where(i => i.Deduct).Sum(i => i.SignedAmount);
    public decimal Net => Gross - Deductions;
    public bool Ready => Issues.Count == 0 && Net >= 0;
    public string Problem => Issues.FirstOrDefault() ?? (Net < 0 ? "Deductions exceed gross pay." : "");
}

public sealed record Payroll(Cutoff Period, IReadOnlyList<Payslip> Slips)
{
    public bool AutomaticDeductions { get; init; }
    public bool Ready => !Period.Locked && Period.Through <= OfficeSession.Today &&
        Slips.Count > 0 && Slips.All(s => s.Ready);
}

internal static class PayrollCalculator
{
    internal static bool Scheduled(DtrRecord r) => !r.RestDay &&
        r.DayType is CalendarDayType.Ordinary or CalendarDayType.DoublePay or CalendarDayType.HalfDay;

    public static bool? Calculate(DtrRecord r, Wage wage, PayRules rules, Func<DtrRecord?> previous,
        List<PayItem> items)
    {
        decimal daily = wage.Type switch
        {
            RateType.Hourly => wage.Pesos * rules.Standard / 60m,
            RateType.Monthly => wage.Pesos / (rules.MonthlyDivisor ??
                throw new InvalidOperationException("An Admin must set the monthly divisor in Pay rules.")),
            _ => wage.Pesos
        };
        var kind = r.DayType;
        string dayLabel = kind == CalendarDayType.Ordinary && r.RestDay ? "Rest day" : kind.Label();
        if (r.RestDay && kind != CalendarDayType.Ordinary) dayLabel += " on rest day";
        void Credit(string category, string note, decimal amount)
        {
            decimal rounded = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
            if (rounded <= 0) return;
            Money.ToCentavos(rounded);
            items.Add(new(category, $"{r.Date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)}   {note}", rounded));
        }
        if (r.Status == "Paid Leave")
        {
            Credit("Basic", "Paid leave", daily * (kind == CalendarDayType.HalfDay ? rules.HalfPay ?? 50m : 100m) / 100m);
            return null;
        }
        if (r.Status != "Present")
        {
            bool? qualified = null;
            if (kind == CalendarDayType.RegularHoliday && r.Status == "Off")
            {
                qualified = true;
                if (rules.RequirePreceding)
                {
                    var prior = previous();
                    if (prior?.Status is "Incomplete" or "Pending")
                        throw new InvalidOperationException($"Review preceding workday {prior.Date:dd MMM yyyy}.");
                    qualified = prior?.Status == "Present" || rules.PaidLeaveQualifies && prior?.Status == "Paid Leave";
                }
            }
            decimal unworked = kind switch
            {
                CalendarDayType.RegularHoliday when qualified == true => rules.UnworkedRegular,
                CalendarDayType.SpecialNonWorking => rules.UnworkedSpecial,
                CalendarDayType.NoWork => rules.NoWork,
                _ => 0
            };
            if (r.Status == "Off") Credit("Holiday", $"Unworked {dayLabel}", daily * unworked / 100m);
            return qualified;
        }

        decimal factor = (kind switch
        {
            CalendarDayType.DoublePay => rules.DoublePay,
            CalendarDayType.RegularHoliday => r.RestDay ? rules.RegularRest : rules.Regular,
            CalendarDayType.SpecialNonWorking => r.RestDay ? rules.SpecialRest : rules.Special,
            _ => r.RestDay ? rules.Rest : rules.Ordinary
        }) / 100m;
        bool premium = r.RestDay || kind is CalendarDayType.RegularHoliday or
            CalendarDayType.SpecialNonWorking or CalendarDayType.DoublePay;
        decimal regularRate = daily / rules.Standard * factor;
        decimal otRate = daily / rules.Standard * (premium ? factor * rules.PremiumOt : rules.OrdinaryOt) / 100m;
        int regular = r.Worked - r.Overtime;
        decimal baseAmount = regularRate * regular;
        if (kind == CalendarDayType.HalfDay && rules.HalfMinutes is int target && rules.HalfPay is decimal halfPercent)
        {
            var halfAmount = daily * factor * halfPercent / 100m;
            baseAmount = halfAmount * Math.Min(regular, target) / target + regularRate * Math.Max(0, regular - target);
        }
        var rateText = kind == CalendarDayType.HalfDay && rules.HalfPay.HasValue
            ? $"{rules.HalfPay:0.##}% per {rules.HalfMinutes} min"
            : $"{factor * 100m:0.##}%";
        Credit(kind is CalendarDayType.Ordinary or CalendarDayType.HalfDay ? "Basic" : "Holiday",
            $"{dayLabel}   {regular} min at {rateText}", baseAmount);
        Credit("Overtime", $"{dayLabel}   {r.Overtime} min", r.Overtime * otRate);
        // The premium on night overtime uses the overtime rate. Night minutes
        // are already part of worked time, so only the differential is added.
        decimal night = (r.Night - r.NightOvertime) * regularRate + r.NightOvertime * otRate;
        Credit("Night Differential", $"{r.Night} min incl. {r.NightOvertime} OT", night * rules.NightExtra / 100m);
        return null;
    }
}
