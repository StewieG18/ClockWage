using AutomaticDtr.Models;

namespace AutomaticDtr.Data;

internal sealed partial class OfficeStore
{
    public List<Cutoff> Cutoffs() => QueryRows("""
        SELECT id,starts_on,ends_on,finalized_utc FROM payroll_periods ORDER BY starts_on DESC
        """, r => new Cutoff(r.GetInt64(0), r.GetFieldValue<DateOnly>(1), r.GetFieldValue<DateOnly>(2),
            r.IsDBNull(3) ? null : DateTime.SpecifyKind(r.GetDateTime(3), DateTimeKind.Utc)));

    public long AddCutoff(DateOnly from, DateOnly through) => Number("""
        INSERT INTO payroll_periods(starts_on,ends_on) VALUES ($first,$last) RETURNING id
        """, ("$first", from), ("$last", through));

    public void StorePayee(long period, Payee p) => Execute("""
        INSERT INTO payslips(period_id,employee_id,employee_no,full_name,department_name,position)
        VALUES ($period,$id,$number,$name,$dept,$position)
        ON CONFLICT(period_id,employee_id) DO UPDATE SET employee_no=excluded.employee_no,
            full_name=excluded.full_name,department_name=excluded.department_name,position=excluded.position
        """, ("$period", period), ("$id", p.Id), ("$number", p.Number), ("$name", p.Name),
        ("$dept", p.Department), ("$position", p.Position));

    public List<Payee> Payees(long period) => QueryRows("""
        SELECT employee_id,employee_no,full_name,department_name,position
        FROM payslips WHERE period_id=$period ORDER BY full_name COLLATE NOCASE,employee_id
        """, r => new Payee(r.GetInt64(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4)),
        ("$period", period));

    public void DropPayee(long period, long? employee)
    {
        Execute("""
            DELETE FROM payslip_lines WHERE period_id=$p AND ($e IS NULL OR employee_id=$e)
            """, ("$p", period), ("$e", employee));
        Execute("""
            DELETE FROM payslips WHERE period_id=$p AND ($e IS NULL OR employee_id=$e)
            """, ("$p", period), ("$e", employee));
        if (employee == null) Execute("DELETE FROM payroll_periods WHERE id=$p", ("$p", period));
    }

    public List<PayItem> PayItems(long period, long employee) => QueryRows("""
        SELECT category,description,amount_centavos,advance_id,id,automatic,exempt_tax,exempt_sss,supplementary FROM payslip_lines
        WHERE period_id=$period AND employee_id=$employee
        ORDER BY category IN ('Allowance','Deduction','Advance Repayment'),id
        """, r => new PayItem(r.GetString(0), r.GetString(1), r.GetInt64(2) / 100m,
            r.IsDBNull(3) ? null : r.GetInt64(3), r.GetInt64(4)) {
                Automatic = r.GetBoolean(5), ExemptTax = r.GetBoolean(6), ExemptSss = r.GetBoolean(7),
                Supplementary = r.GetBoolean(8)
            }, ("$period", period), ("$employee", employee));

    public long AddPayItem(long period, long employee, PayItem item) => Number("""
        INSERT INTO payslip_lines(period_id,employee_id,category,description,amount_centavos,advance_id,automatic,exempt_tax,exempt_sss,supplementary)
        VALUES ($period,$employee,$category,$description,$amount,$advance,$auto,$tax,$sss,$extra) RETURNING id
        """, ("$period", period), ("$employee", employee), ("$category", item.Category),
        ("$description", item.Description), ("$amount", checked((long)(item.Amount * 100m))),
        ("$advance", item.AdvanceId), ("$auto", item.Automatic), ("$tax", item.ExemptTax),
        ("$sss", item.ExemptSss), ("$extra", item.Supplementary));

    public void RemovePayItem(long period, long employee, long item) => Execute("""
        DELETE FROM payslip_lines WHERE id=$id AND period_id=$p AND employee_id=$e
        """, ("$p", period), ("$e", employee), ("$id", item));

    public long IssueAdvance(long employee, DateOnly date, long cents, long actor) => Number("""
        INSERT INTO cash_advances(employee_id,issued_on,amount_centavos,issued_by)
        VALUES ($id,$date,$cents,$actor) RETURNING id
        """, ("$id", employee), ("$date", date), ("$cents", cents), ("$actor", actor));

    public List<Advance> Advances(long employee) => QueryRows("""
        SELECT a.id,a.issued_on,a.amount_centavos,a.amount_centavos-coalesce(sum(l.amount_centavos),0)
        FROM cash_advances a LEFT JOIN payslip_lines l ON a.id=l.advance_id
        WHERE a.employee_id=$e GROUP BY a.id ORDER BY a.issued_on,a.id
        """, r => new Advance(r.GetInt64(0), r.GetFieldValue<DateOnly>(1),
            r.GetInt64(2)/100m, r.GetInt64(3)/100m), ("$e", employee));

    public void DeleteAdvance(long employee, long advance) => Execute("""
        DELETE FROM cash_advances WHERE id=$id AND employee_id=$e
        """, ("$e", employee), ("$id", advance));

    public void LinkDtr(long period, DtrRecord record, bool? qualified)
    {
        WriteDtr(record);
        Execute("""
            UPDATE daily_time_records SET period_id=$p,holiday_qualified=$qualified
             WHERE employee_id=$employee AND work_date=$date
            """, ("$p", period), ("$employee", record.EmployeeId), ("$date", record.Date), ("$qualified", qualified));
    }

    public void CloseCutoff(long period, long actor) => Execute("""
        UPDATE payroll_periods SET finalized_utc=CURRENT_TIMESTAMP,finalized_by=$actor WHERE id=$p
        """, ("$p", period), ("$actor", actor));
}
