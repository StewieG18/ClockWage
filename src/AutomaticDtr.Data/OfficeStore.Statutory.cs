using AutomaticDtr.Models;
using Microsoft.Data.Sqlite;

namespace AutomaticDtr.Data;

internal sealed partial class OfficeStore
{
    private static long Cents(decimal pesos) => checked((long)(pesos * 100m));

    public StatutoryPolicy? Policy(DateOnly date) => QueryRows("""
        SELECT id,effective_month,frequency,days_per_year,split_fixed,december_close
        FROM statutory_policies WHERE effective_month <= $date
        ORDER BY effective_month DESC,id DESC LIMIT 1
        """, r => new StatutoryPolicy {
            Id = r.GetInt64(0), From = r.GetFieldValue<DateOnly>(1),
            Frequency = Enum.Parse<PayFrequency>(r.GetString(2)), DaysPerYear = r.GetInt32(3),
            SplitFixed = r.GetBoolean(4), DecemberClose = r.GetInt32(5)
        }, ("$date",date)).SingleOrDefault();

    public long SavePolicy(DateOnly month, StatutoryPolicy p, long actor) => Number("""
        INSERT INTO statutory_policies(effective_month,frequency,days_per_year,split_fixed,december_close,created_by)
        VALUES($date,$frequency,$days,$split,$close,$actor) RETURNING id
        """, ("$date",month), ("$frequency",p.Frequency.ToString()), ("$days",p.DaysPerYear),
        ("$split",p.SplitFixed), ("$close",p.DecemberClose), ("$actor",actor));

    public StatutoryProfile? Profile(long employee, DateOnly date) => QueryRows("""
        SELECT id,effective_month,sss,philhealth,pagibig,income_tax,minimum_wage,
            monthly_basic_centavos,fund_salary_centavos,opening_taxable_centavos,
            opening_tax_centavos,opening_periods,final_pay
        FROM statutory_profiles WHERE employee_id=$e AND effective_month <= $date
        ORDER BY effective_month DESC,id DESC LIMIT 1
        """, r => new StatutoryProfile {
            Id = r.GetInt64(0), From = r.GetFieldValue<DateOnly>(1),
            Sss = r.GetBoolean(2), Health = r.GetBoolean(3), Fund = r.GetBoolean(4),
            Tax = r.GetBoolean(5), MinimumWage = r.GetBoolean(6),
            Basic = r.IsDBNull(7) ? null : r.GetInt64(7)/100m,
            FundSalary = r.IsDBNull(8) ? null : r.GetInt64(8)/100m,
            OpeningTaxable = r.GetInt64(9)/100m, OpeningTax = r.GetInt64(10)/100m,
            OpeningPeriods = r.GetInt32(11), FinalPay = r.IsDBNull(12) ? null : r.GetDateTime(12)
        }, ("$e",employee), ("$date",date)).SingleOrDefault();

    public long SaveProfile(long employee, DateOnly month, StatutoryProfile p, long actor) => Number("""
        INSERT INTO statutory_profiles(employee_id,effective_month,sss,philhealth,pagibig,income_tax,
            minimum_wage,monthly_basic_centavos,fund_salary_centavos,opening_taxable_centavos,
            opening_tax_centavos,opening_periods,final_pay,created_by)
        VALUES($e,$date,$sss,$ph,$fund,$tax,$mwe,$mbs,$salary,$income,$withheld,$count,$last,$actor) RETURNING id
        """, ("$e",employee), ("$date",month), ("$sss",p.Sss), ("$ph",p.Health), ("$fund",p.Fund),
        ("$tax",p.Tax), ("$mwe",p.MinimumWage), ("$mbs",p.Basic is decimal b ? Cents(b) : null),
        ("$salary",p.FundSalary is decimal s ? Cents(s) : null), ("$income",Cents(p.OpeningTaxable)),
        ("$withheld",Cents(p.OpeningTax)), ("$count",p.OpeningPeriods),
        ("$last",p.FinalPay is DateTime end ? DateOnly.FromDateTime(end) : null), ("$actor",actor));

    public bool HasFinalPay(DateOnly month, long? employee) => Number("""
        SELECT EXISTS(SELECT 1 FROM payroll_periods p JOIN payslips s ON s.period_id=p.id
          WHERE p.finalized_utc IS NOT NULL AND p.ends_on >= $date AND ($e IS NULL OR s.employee_id=$e))
        """, ("$date",month), ("$e",employee)) != 0;

    public bool OutOfOrder(long employee, DateOnly end, DateOnly start) => Number("""
        SELECT EXISTS(SELECT 1 FROM payroll_periods p JOIN payslips s ON s.period_id=p.id
          WHERE s.employee_id=$e AND p.ends_on BETWEEN $start AND $last AND
          ((p.ends_on < $end AND p.finalized_utc IS NULL) OR (p.ends_on > $end AND p.finalized_utc IS NOT NULL)))
        """, ("$e",employee), ("$end",end), ("$start",start), ("$last",new DateOnly(end.Year,12,31))) != 0;

    public bool LaterAutomaticPay(long employee, DateOnly end) => Number("""
        SELECT EXISTS(SELECT 1 FROM payroll_periods p JOIN statutory_results r ON r.period_id=p.id
          WHERE r.employee_id=$e AND p.ends_on > $end AND p.ends_on <= $last)
        """, ("$e",employee), ("$end",end), ("$last",new DateOnly(end.Year,12,31))) != 0;

    public int ManualPayCount(long employee, DateOnly end) => (int)Number("""
        SELECT COUNT(*) FROM payroll_periods p JOIN payslips s ON s.period_id=p.id
        LEFT JOIN statutory_results r ON r.period_id=p.id AND r.employee_id=s.employee_id
        WHERE s.employee_id=$e AND p.ends_on >= $jan AND p.ends_on < $end AND p.finalized_utc IS NOT NULL
            AND r.period_id IS NULL AND EXISTS(SELECT 1 FROM payslip_lines l
                WHERE l.period_id=p.id AND l.employee_id=s.employee_id)
        """, ("$e",employee), ("$end",end), ("$jan",new DateOnly(end.Year,1,1)));

    private const string Results = """
        SELECT p.ends_on,r.policy_id,r.profile_id,r.compensation_centavos,r.month_compensation_centavos,
            r.salary_credit_centavos,r.basic_centavos,r.fund_salary_centavos,r.sss_centavos,r.health_centavos,
            r.fund_centavos,r.employer_sss_centavos,r.employer_ec_centavos,r.employer_health_centavos,
            r.employer_fund_centavos,r.taxable_centavos,r.ytd_taxable_centavos,r.prior_tax_centavos,
            r.tax_centavos,r.method
        FROM statutory_results r JOIN payroll_periods p ON p.id=r.period_id
        WHERE r.employee_id=$e
        """;

    private static StatutoryResult ReadResult(SqliteDataReader r)
    {
        decimal Amount(int i) => r.GetInt64(i)/100m;
        return new(r.GetInt64(1), r.IsDBNull(2) ? null : r.GetInt64(2),
            Amount(3), Amount(4), Amount(5), Amount(6), Amount(7), Amount(8),
            Amount(9), Amount(10), Amount(11), Amount(12), Amount(13), Amount(14),
            Amount(15), Amount(16), Amount(17), Amount(18), r.GetString(19));
    }

    public StatutoryResult? Result(long employee, long period) =>
        QueryRows(Results + " AND r.period_id=$p", ReadResult, ("$e",employee), ("$p",period)).SingleOrDefault();

    public List<(DateOnly End, StatutoryResult Result)> PriorResults(long employee, DateOnly end) =>
        QueryRows(Results + " AND p.finalized_utc IS NOT NULL AND p.ends_on >= $jan AND p.ends_on < $end ORDER BY p.ends_on",
            r => (r.GetFieldValue<DateOnly>(0), ReadResult(r)),
            ("$e",employee), ("$jan",new DateOnly(end.Year,1,1)), ("$end",end));

    public void RecordResult(long period, long employee, StatutoryResult r) => Execute("""
        INSERT INTO statutory_results(period_id,employee_id,policy_id,profile_id,compensation_centavos,
            month_compensation_centavos,salary_credit_centavos,basic_centavos,fund_salary_centavos,
            sss_centavos,health_centavos,fund_centavos,employer_sss_centavos,employer_ec_centavos,
            employer_health_centavos,employer_fund_centavos,taxable_centavos,ytd_taxable_centavos,
            prior_tax_centavos,tax_centavos,method)
        VALUES($p,$e,$policy,$profile,
            $Compensation, $MonthCompensation, $SalaryCredit, $MonthlyBasic, $FundSalary,
            $Sss, $Health, $Fund, $EmployerSss, $EmployerEc,
            $EmployerHealth, $EmployerFund, $Taxable, $YearTaxable, $PriorTax,
            $Tax,$method)
        """, ("$p",period), ("$e",employee), ("$policy",r.PolicyId), ("$profile",r.ProfileId),
        ("$Compensation", Cents(r.Compensation)), ("$MonthCompensation", Cents(r.MonthCompensation)),
        ("$SalaryCredit", Cents(r.SalaryCredit)), ("$MonthlyBasic", Cents(r.MonthlyBasic)),
        ("$FundSalary", Cents(r.FundSalary)), ("$Sss", Cents(r.Sss)),
        ("$Health", Cents(r.Health)), ("$Fund", Cents(r.Fund)),
        ("$EmployerSss", Cents(r.EmployerSss)), ("$EmployerEc", Cents(r.EmployerEc)),
        ("$EmployerHealth", Cents(r.EmployerHealth)), ("$EmployerFund", Cents(r.EmployerFund)),
        ("$Taxable", Cents(r.Taxable)), ("$YearTaxable", Cents(r.YearTaxable)),
        ("$PriorTax", Cents(r.PriorTax)), ("$Tax", Cents(r.Tax)), ("$method",r.Method));
}
