using AutomaticDtr.Models;

namespace AutomaticDtr.Services;

// Private-sector employees. The schedule sources and pay-date conventions
// are listed in README. The calculator accepts and returns PHP, never floats.
public static class StatutoryCalculator
{
    private readonly record struct Band(decimal Threshold, decimal BaseTax, decimal Rate);

    // BIR Annex E, effective 1 January 2023. Use the published base amounts,
    // including their rounding differences between payroll frequencies.
    private static readonly Band[] Daily = [
        new(685,0,.15m), new(1096,61.65m,.20m), new(2192,280.85m,.25m),
        new(5479,1102.60m,.30m), new(21918,6034.30m,.35m)];
    private static readonly Band[] Weekly = [
        new(4808,0,.15m), new(7692,432.60m,.20m), new(15385,1971.20m,.25m),
        new(38462,7740.45m,.30m), new(153846,42355.65m,.35m)];
    private static readonly Band[] SemiMonthly = [
        new(10417,0,.15m), new(16667,937.50m,.20m), new(33333,4270.70m,.25m),
        new(83333,16770.70m,.30m), new(333333,91770.70m,.35m)];
    private static readonly Band[] Monthly = [
        new(20833,0,.15m), new(33333,1875,.20m), new(66667,8541.80m,.25m),
        new(166667,33541.80m,.30m), new(666667,183541.80m,.35m)];
    private static readonly Band[] Annual = [
        new(250000,0,.15m), new(400000,22500,.20m), new(800000,102500,.25m),
        new(2000000,402500,.30m), new(8000000,2202500,.35m)];

    private static decimal Round(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    private static Band[] Table(PayFrequency frequency) => frequency switch
    {
        PayFrequency.Daily => Daily, PayFrequency.Weekly => Weekly,
        PayFrequency.SemiMonthly => SemiMonthly, PayFrequency.Monthly => Monthly,
        _ => throw new ArgumentOutOfRangeException(nameof(frequency))
    };

    private static decimal ComputeTax(decimal taxable, Band[] table)
    {
        var band = table.LastOrDefault(b => taxable >= b.Threshold);
        return Round(band.BaseTax + (taxable - band.Threshold) * band.Rate);
    }

    public static decimal Withholding(decimal taxable, PayFrequency frequency) => ComputeTax(taxable, Table(frequency));
    public static decimal AnnualTax(decimal taxable) => ComputeTax(taxable, Annual);

    // SSS 2024-006. The mandatory provident fund component is included in
    // the full credit. EC belongs to the employer only.
    public static (decimal Credit, decimal Employee, decimal Employer, decimal Ec) Sss(decimal earnings)
    {
        if (earnings <= 0) return default;
        decimal credit = Math.Clamp(decimal.Floor((earnings + 250m) / 500m) * 500m, 5000m, 35000m);
        return (credit, credit * .05m, credit * .10m, credit < 15000m ? 10m : 30m);
    }

    public static (decimal Employee, decimal Employer) PhilHealth(decimal monthlyBasic)
    {
        if (monthlyBasic <= 0) return default;
        decimal premium = Round(Math.Clamp(monthlyBasic, 10000m, 100000m) * .05m);
        decimal employee = decimal.Floor(premium * 50m) / 100m;
        return (employee, premium - employee);
    }

    public static (decimal Employee, decimal Employer) PagIbig(decimal fundSalary)
    {
        if (fundSalary <= 0) return default;
        decimal capped = Math.Min(fundSalary, 10000m);
        return (Round(capped * (capped <= 1500m ? .01m : .02m)), Round(capped * .02m));
    }

    internal static StatutoryResult Calculate(DateOnly end, StatutoryPolicy policy, StatutoryProfile profile,
        Wage wage, int standardMinutes, List<PayItem> items, List<(DateOnly End, StatutoryResult Result)> history)
    {
        bool final = (end.Month == 12 && end.Day == policy.DecemberClose) ||
            profile.FinalPay == end.ToDateTime(TimeOnly.MinValue);
        if (end.Month == 12 && end.Day > policy.DecemberClose)
            throw new InvalidOperationException("Cutoff is after the company’s last December payday. Check the closing date.");
        if (history.Any(h => h.Result.Method == "Annual") ||
            profile.FinalPay is DateTime last && end > DateOnly.FromDateTime(last))
            throw new InvalidOperationException("The final pay date has passed. Review the employee’s annual adjustment.");

        var month = history.Where(h => h.End.Month == end.Month).Select(h => h.Result).ToArray();
        if (policy.Frequency == PayFrequency.Monthly && month.Length != 0 ||
            policy.Frequency == PayFrequency.SemiMonthly &&
            history.Any(h => h.End.Month == end.Month && (h.End.Day <= 15) == (end.Day <= 15)))
            throw new InvalidOperationException("A cutoff already closed in this pay cycle. Check the BIR frequency and dates.");
        bool payable = items.Any(i => !i.Deduct && i.Amount > 0);
        decimal compensation = items.Where(i => !i.Deduct && !i.ExemptSss).Sum(i => i.Amount);
        decimal running = month.Sum(r => r.Compensation) + compensation;
        decimal daily = wage.Type == RateType.Hourly ? wage.Pesos * standardMinutes / 60m : wage.Pesos;
        decimal basic = profile.Basic ?? (wage.Type == RateType.Monthly
            ? wage.Pesos : Round(daily * policy.DaysPerYear / 12m));
        decimal salary = profile.FundSalary ?? basic;
        var s = Sss(profile.Sss ? running : 0);
        var ph = PhilHealth(profile.Health ? basic : 0);
        var hd = PagIbig(profile.Fund ? salary : 0);

        bool firstHalf = policy.SplitFixed && policy.Frequency == PayFrequency.SemiMonthly && end.Day <= 15 && !final;
        decimal Due(decimal target, Func<StatutoryResult, decimal> select, bool fixedPremium = false)
        {
            if (!payable) return 0;
            if (firstHalf && fixedPremium) target = Round(target / 2);
            decimal balance = target - month.Sum(select);
            if (balance < 0)
                throw new InvalidOperationException("Monthly premium fell below the amount collected. Review the monthly salary base.");
            return balance;
        }
        decimal sss = Due(s.Employee, r => r.Sss);
        decimal health = Due(ph.Employee, r => r.Health, true);
        decimal fund = Due(hd.Employee, r => r.Fund, true);
        decimal mandatory = sss + health + fund;

        var income = items.Where(i => !i.Deduct && !i.ExemptTax &&
            (!profile.MinimumWage || i.Category == "Allowance")).ToArray();
        decimal supplementary = income.Where(i => i.Category is "Overtime" or "Night Differential" || i.Supplementary).Sum(i => i.Amount);
        decimal taxable = profile.Tax ? Math.Max(0, income.Sum(i => i.Amount) - mandatory) : 0;
        decimal regular = Math.Max(0, taxable - supplementary);
        decimal yearTaxable = profile.OpeningTaxable + history.Sum(h => h.Result.Taxable) + taxable;
        decimal priorTax = profile.OpeningTax + history.Sum(h => h.Result.Tax);
        var table = Table(policy.Frequency);
        bool average = profile.OpeningPeriods > 0 || history.Any(h => h.Result.Method == "Cumulative") ||
            supplementary > 0 && (regular <= table[0].Threshold || supplementary >= regular);
        int count = profile.OpeningPeriods + history.Count + 1;
        string method = !profile.Tax ? "Exempt" : final ? "Annual" : average ? "Cumulative" : policy.Frequency.ToString();
        decimal tax = !profile.Tax ? 0 : final ? AnnualTax(yearTaxable) - priorTax :
            !payable ? 0 : average ? Math.Max(0, ComputeTax(yearTaxable / count, table) * count - priorTax)
            : ComputeTax(taxable, table);

        void Charge(string label, decimal value)
        {
            if (value != 0) items.Add(new PayItem(value < 0 ? "Allowance" : "Deduction",
                label, Math.Abs(value)) { Automatic = true });
        }
        var result = new StatutoryResult(policy.Id, profile.Id == 0 ? null : profile.Id, compensation, running, s.Credit, basic, salary,
            sss, health, fund, Due(s.Employer, r => r.EmployerSss), Due(s.Ec, r => r.EmployerEc),
            Due(ph.Employer, r => r.EmployerHealth, true), Due(hd.Employer, r => r.EmployerFund, true),
            taxable, yearTaxable, priorTax, tax, method);
        Charge("SSS", sss);
        Charge("PhilHealth", health);
        Charge("Pag-IBIG", fund);
        Charge(tax < 0 ? "Withholding tax refund" : "Withholding tax", tax);
        return result;
    }
}
