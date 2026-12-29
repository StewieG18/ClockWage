using System.ComponentModel;

namespace AutomaticDtr.Models;

public enum PayFrequency { Daily, Weekly, SemiMonthly, Monthly }

public sealed record StatutoryPolicy
{
    [Browsable(false)] public long Id { get; init; }
    [Browsable(false)] public DateOnly From { get; init; }
    [Category("Payroll"), DisplayName("BIR pay frequency")]
    [Description("Select the actual pay cycle. Each cutoff is one tax period. The cutoff end is the pay date.")]
    public PayFrequency Frequency { get; set; } = PayFrequency.SemiMonthly;
    [Category("Payroll"), DisplayName("Paid days per year")]
    [Description("For daily and hourly staff, multiply the standard day rate by this factor and divide by 12. Verify against your schedule or enter an employee override.")]
    public int DaysPerYear { get; set; } = 312;
    [Category("Payroll"), DisplayName("Split monthly premiums")]
    [Description("Semi-monthly only. Collect half of PhilHealth and Pag-IBIG by the 15th and the balance thereafter. Otherwise collect on first pay. SSS uses actual month-to-date pay.")]
    public bool SplitFixed { get; set; } = true;
    [Category("Payroll"), DisplayName("Last December payday")]
    [Description("Enter the day of December on which the final cutoff ends. This cutoff reconciles annual tax for all employees. Review this date each year.")]
    public int DecemberClose { get; set; } = 31;
}

public sealed record StatutoryProfile
{
    [Browsable(false)] public long Id { get; init; }
    [Browsable(false)] public DateOnly From { get; init; }

    [Category("1  Coverage"), DisplayName("SSS")] public bool Sss { get; set; } = true;
    [Category("1  Coverage"), DisplayName("PhilHealth")] public bool Health { get; set; } = true;
    [Category("1  Coverage"), DisplayName("Pag-IBIG")] public bool Fund { get; set; } = true;
    [Category("1  Coverage"), DisplayName("Withholding tax")] public bool Tax { get; set; } = true;
    [Category("1  Coverage"), DisplayName("Minimum wage earner")]
    [Description("Use only for verified eligibility. Exempts statutory wages, holiday pay, overtime and night differential. Taxable allowances remain taxable.")]
    public bool MinimumWage { get; set; }

    [Category("2  Monthly bases (PHP)"), DisplayName("Fixed monthly basic")]
    [Description("Optional. Leave blank to use the monthly wage or its equivalent. Used for PhilHealth and as the default Pag-IBIG fund salary.")]
    public decimal? Basic { get; set; }
    [Category("2  Monthly bases (PHP)"), DisplayName("Pag-IBIG fund salary")]
    [Description("Optional. Enter full monthly fund salary here if different from basic, including applicable mandated COLA.")]
    public decimal? FundSalary { get; set; }

    [Category("3  Before automatic payroll"), DisplayName("Taxable income (PHP)")]
    [Description("Taxable compensation for this year before automatic payroll, including previous employment. Exclude pay already in automatic cutoffs.")]
    public decimal OpeningTaxable { get; set; }
    [Category("3  Before automatic payroll"), DisplayName("Tax withheld (PHP)")]
    public decimal OpeningTax { get; set; }
    [Category("3  Before automatic payroll"), DisplayName("Prior periods")]
    [Description("Number of pay periods represented by the opening amounts. Use the company's pay frequency.")]
    public int OpeningPeriods { get; set; }
    [Category("4  Annual adjustment"), DisplayName("Last pay date")]
    [Description("Enter a cutoff end date for termination or the final December pay if earlier than 31 December. The last pay uses annual tax and may generate a refund.")]
    public DateTime? FinalPay { get; set; }

    public StatutoryProfile ForYear(int year) => From.Year == year ? this with { } :
        this with { OpeningTaxable = 0, OpeningTax = 0, OpeningPeriods = 0, FinalPay = null };
}

public sealed record StatutoryResult(long PolicyId, long? ProfileId, decimal Compensation,
    decimal MonthCompensation, decimal SalaryCredit, decimal MonthlyBasic, decimal FundSalary,
    decimal Sss, decimal Health, decimal Fund, decimal EmployerSss, decimal EmployerEc,
    decimal EmployerHealth, decimal EmployerFund, decimal Taxable, decimal YearTaxable,
    decimal PriorTax, decimal Tax, string Method)
{
    public decimal EmployeeTotal => Sss + Health + Fund + Tax;
    public decimal EmployerTotal => EmployerSss + EmployerEc + EmployerHealth + EmployerFund;
}
