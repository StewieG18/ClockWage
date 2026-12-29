using AutomaticDtr.Models;

namespace AutomaticDtr.Data;

internal sealed partial class OfficeStore
{
    public List<PayRules> Rules() => QueryRows("""
        SELECT id,
            effective_from, standard_minutes, ordinary_bp, rest_bp, special_bp, special_rest_bp,
            regular_holiday_bp, regular_holiday_rest_bp, double_pay_bp, unworked_regular_bp,
            require_preceding_workday, paid_leave_qualifies, unworked_special_bp, unworked_no_work_bp,
            ordinary_ot_bp, premium_ot_bp, night_extra_bp, night_start_minute, night_end_minute,
            half_day_minutes, half_day_pay_bp, monthly_divisor_hundredths
        FROM pay_rules ORDER BY effective_from DESC, id DESC
        """, r => new PayRules
        {
            Id = r.GetInt64(0), From = r.GetFieldValue<DateOnly>(1),
            Standard = r.GetInt32(2),
            Ordinary = r.GetInt64(3) / 100m,
            Rest = r.GetInt64(4) / 100m,
            Special = r.GetInt64(5) / 100m,
            SpecialRest = r.GetInt64(6) / 100m,
            Regular = r.GetInt64(7) / 100m,
            RegularRest = r.GetInt64(8) / 100m,
            DoublePay = r.GetInt64(9) / 100m,
            UnworkedRegular = r.GetInt64(10) / 100m,
            RequirePreceding = r.GetBoolean(11),
            PaidLeaveQualifies = r.GetBoolean(12),
            UnworkedSpecial = r.GetInt64(13) / 100m,
            NoWork = r.GetInt64(14) / 100m,
            OrdinaryOt = r.GetInt64(15) / 100m,
            PremiumOt = r.GetInt64(16) / 100m,
            NightExtra = r.GetInt64(17) / 100m,
            NightStart = TimeSpan.FromMinutes(r.GetInt32(18)),
            NightEnd = TimeSpan.FromMinutes(r.GetInt32(19)),
            HalfMinutes = r.IsDBNull(20) ? null : r.GetInt32(20),
            HalfPay = r.IsDBNull(21) ? null : r.GetInt64(21) / 100m,
            MonthlyDivisor = r.IsDBNull(22) ? null : r.GetInt64(22) / 100m
        });

    public long InsertRules(PayRules rule, DateOnly date, long actor)
    {
        static long? Units(decimal? value)
        {
            if (value == null) return null;
            decimal amount = value.Value * 100m;
            if (amount < 0 || amount != decimal.Truncate(amount))
                throw new ArgumentException("Use nonnegative percentages and divisors with up to two decimal places.");
            return checked((long)amount);
        }
        return Number("""
            INSERT INTO pay_rules (
                effective_from, standard_minutes, ordinary_bp, rest_bp, special_bp, special_rest_bp,
                regular_holiday_bp, regular_holiday_rest_bp, double_pay_bp, unworked_regular_bp,
                require_preceding_workday, paid_leave_qualifies, unworked_special_bp, unworked_no_work_bp,
                ordinary_ot_bp, premium_ot_bp, night_extra_bp, night_start_minute, night_end_minute,
                half_day_minutes, half_day_pay_bp, monthly_divisor_hundredths, created_by)
            VALUES (
                $date, $Standard, $Ordinary, $Rest, $Special, $SpecialRest, $Regular, $RegularRest, $DoublePay,
                $UnworkedRegular, $RequirePreceding, $PaidLeaveQualifies, $UnworkedSpecial, $NoWork, $OrdinaryOt,
                $PremiumOt, $NightExtra, $NightStart, $NightEnd, $HalfMinutes, $HalfPay, $MonthlyDivisor, $actor)
            RETURNING id
            """, ("$date", date), ("$actor", actor),
            ("$Standard", rule.Standard), ("$Ordinary", Units(rule.Ordinary)), ("$Rest", Units(rule.Rest)),
            ("$Special", Units(rule.Special)), ("$SpecialRest", Units(rule.SpecialRest)),
            ("$Regular", Units(rule.Regular)), ("$RegularRest", Units(rule.RegularRest)),
            ("$DoublePay", Units(rule.DoublePay)), ("$UnworkedRegular", Units(rule.UnworkedRegular)),
            ("$RequirePreceding", rule.RequirePreceding), ("$PaidLeaveQualifies", rule.PaidLeaveQualifies),
            ("$UnworkedSpecial", Units(rule.UnworkedSpecial)), ("$NoWork", Units(rule.NoWork)),
            ("$OrdinaryOt", Units(rule.OrdinaryOt)), ("$PremiumOt", Units(rule.PremiumOt)),
            ("$NightExtra", Units(rule.NightExtra)), ("$NightStart", (int)rule.NightStart.TotalMinutes),
            ("$NightEnd", (int)rule.NightEnd.TotalMinutes), ("$HalfMinutes", rule.HalfMinutes),
            ("$HalfPay", Units(rule.HalfPay)), ("$MonthlyDivisor", Units(rule.MonthlyDivisor)));
    }
}
