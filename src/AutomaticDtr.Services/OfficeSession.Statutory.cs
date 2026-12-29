using AutomaticDtr.Data;
using AutomaticDtr.Models;

namespace AutomaticDtr.Services;

public sealed partial class OfficeSession
{
    public StatutoryPolicy? DeductionPolicy(DateOnly date)
    {
        using var store = Open();
        return store.Policy(date);
    }

    public StatutoryProfile DeductionProfile(long employee, DateOnly date)
    {
        using var store = Open();
        store.RequireEmployee(employee);
        return store.Profile(employee, date)?.ForYear(date.Year) ?? new();
    }

    private static void ValidateMonth(OfficeStore store, DateOnly month, long? employee)
    {
        if (month.Year < 2025 || month.Day != 1)
            throw new ArgumentException("Choose a month from January 2025 onwards.");
        if (store.HasFinalPay(month, employee))
            throw new InvalidOperationException("Choose a month after the last finalized pay. Past payroll is locked.");
    }

    public long SaveDeductionPolicy(DateOnly month, StatutoryPolicy policy)
    {
        using var store = Open(write: true, admin: true);
        ValidateMonth(store, month, null);
        if (!Enum.IsDefined(policy.Frequency) || policy.DaysPerYear is < 1 or > 366)
            throw new ArgumentException("Select a pay frequency and 1 to 366 paid days per year.");
        if (policy.DecemberClose is < 1 or > 31)
            throw new ArgumentException("Enter the day of the last December payday, from 1 to 31.");
        var id = store.SavePolicy(month, policy, User.Id);
        store.Audit(User.Id, "Create", "DeductionPolicy", id,
            $"From {month:yyyy-MM} | {policy.Frequency} | {policy.DaysPerYear} days | Split {policy.SplitFixed} | December {policy.DecemberClose}");
        store.Commit();
        return id;
    }

    public long SaveDeductionProfile(long employee, DateOnly month, StatutoryProfile profile)
    {
        using var store = Open(write: true, admin: true);
        store.RequireEmployee(employee);
        // Termination can occur after a first, already finalized payday.
        // In that case permit only a new last-pay date after the locked pay.
        var active = store.Profile(employee, month)?.ForYear(month.Year) ?? new();
        bool justClosing = profile.FinalPay is DateTime final && month.Day == 1 && month.Year >= 2025 &&
            (profile with { FinalPay = active.FinalPay, Id = active.Id, From = active.From }) == active &&
            !store.HasFinalPay(DateOnly.FromDateTime(final), employee);
        if (!justClosing) ValidateMonth(store, month, employee);
        if (profile.Basic is decimal b) PositiveAmount(b);
        if (profile.FundSalary is decimal f) PositiveAmount(f);
        if (profile.OpeningTaxable < 0 || profile.OpeningTax < 0 || profile.OpeningPeriods is < 0 or > 366 ||
            (profile.OpeningTaxable > 0 || profile.OpeningTax > 0) && profile.OpeningPeriods == 0)
            throw new ArgumentException("Use non-negative opening amounts and enter the number of previous pay periods.");
        Money.ToCentavos(profile.OpeningTaxable);
        Money.ToCentavos(profile.OpeningTax);
        if (profile.FinalPay is DateTime last && (last.Year != month.Year || DateOnly.FromDateTime(last) < month))
            throw new ArgumentException("Choose a final pay date in or after the selected month, in the same year.");
        var id = store.SaveProfile(employee, month, profile, User.Id);
        store.Audit(User.Id, "Create", "DeductionProfile", id,
            $"Employee {employee} | From {month:yyyy-MM} | SSS {profile.Sss} | PhilHealth {profile.Health} | Pag-IBIG {profile.Fund} | Tax {profile.Tax} | MWE {profile.MinimumWage}");
        store.Commit();
        return id;
    }

    private static bool AgencyLine(PayItem item)
    {
        if (!item.Manual || item.Category != "Deduction") return false;
        var key = string.Concat(item.Description.Where(char.IsLetterOrDigit)).ToUpperInvariant();
        if (key.Contains("LOAN")) return false;
        return key is "TAX" or "WTAX" or "BIR" or "WHT" or "PHIC" or "HDMF" ||
            key.Contains("SSS") || key.Contains("PHILHEALTH") || key.Contains("PAGIBIG") ||
            key.Contains("WITHHOLDING") || key.Contains("INCOMETAX");
    }

    private static StatutoryResult ApplyDeductions(OfficeStore store, Cutoff cutoff, long employee,
        StatutoryPolicy policy, Wage wage, PayRules rules, List<PayItem> items)
    {
        if (items.Any(AgencyLine))
            throw new InvalidOperationException("Remove the manual statutory deduction before using automatic deductions.");
        var date = cutoff.Through;
        if (store.OutOfOrder(employee, date, new DateOnly(date.Year,1,1)))
            throw new InvalidOperationException("Finalize this employee’s cutoffs in date order. Check earlier drafts and later locks.");
        var profile = store.Profile(employee, date)?.ForYear(date.Year) ?? new();
        if (profile.Tax && store.ManualPayCount(employee, date) > profile.OpeningPeriods)
            throw new InvalidOperationException("Enter opening pay periods, taxable pay and tax withheld for earlier manual payroll.");
        var history = store.PriorResults(employee, date);
        return StatutoryCalculator.Calculate(date, policy, profile, wage, rules.Standard, items, history);
    }
}
