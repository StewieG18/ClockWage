using System.Globalization;
using AutomaticDtr.Models;
using Microsoft.Data.Sqlite;

namespace AutomaticDtr.Data;

internal sealed partial class OfficeStore
{
    private static string? LocalStamp(DateTime? value) =>
        value?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

    private List<T> QueryRows<T>(string sql, Func<SqliteDataReader, T> map,
        params (string Name, object? Value)[] args)
    {
        using var cmd = Command(sql, args);
        using var reader = cmd.ExecuteReader();
        var rows = new List<T>();
        while (reader.Read()) rows.Add(map(reader));
        return rows;
    }

    public DtrInputs DtrInputs(long employee, DateOnly start, DateOnly end)
    {
        RequireEmployee(employee);
        (string, object?)[] range = [("$id", employee), ("$start", start), ("$end", end)];
        var assignments = QueryRows("""
            SELECT a.effective_from,a.department_id,d.name,a.shift_id,a.rest_day_iso
            FROM employee_assignments a JOIN departments d ON d.id=a.department_id
            WHERE a.employee_id=$id AND a.effective_from <= $next ORDER BY a.effective_from DESC
            """, r => new DtrAssignment(r.GetFieldValue<DateOnly>(0), r.GetInt64(1), r.GetString(2),
                r.GetInt64(3), r.GetInt32(4)), ("$id", employee), ("$next", end.AddDays(1)));
        var wages = QueryRows("""
            SELECT effective_from,id FROM wage_history WHERE employee_id=$id AND effective_from <= $end
            ORDER BY effective_from DESC,id DESC
            """, r => (r.GetFieldValue<DateOnly>(0), r.GetInt64(1)), ("$id", employee), ("$end", end));
        var rules = QueryRows("""
            SELECT id,effective_from,standard_minutes,half_day_minutes,night_start_minute,night_end_minute
            FROM pay_rules WHERE effective_from <= $end ORDER BY effective_from DESC,id DESC
            """, r => new DtrRule(r.GetInt64(0), r.GetFieldValue<DateOnly>(1), r.GetInt32(2),
                r.IsDBNull(3) ? null : r.GetInt32(3), r.GetInt32(4), r.GetInt32(5)), ("$end", end));
        // Read outside the date range for early arrivals and overnight departures.
        var punches = QueryRows("""
            SELECT id,punched_at,direction,batch_id,source_row FROM raw_punches
            WHERE employee_id=$id AND punched_at >= $from AND punched_at < $until
            ORDER BY punched_at, direction='Out' DESC, id
            """, r => new DtrPunch(r.GetInt64(0), r.GetDateTime(1), r.GetString(2), r.GetInt64(3), r.GetInt32(4)),
            ("$id", employee), ("$from", start.AddDays(-1)), ("$until", end.AddDays(3)));
        var changes = QueryRows("""
            SELECT c.id,c.work_date,c.time_in,c.time_out,c.use_original,c.reason,u.username,c.corrected_utc,
                (SELECT action FROM audit_log WHERE entity_type='DtrCorrection' AND entity_key=CAST(c.id AS TEXT)
                 ORDER BY id DESC LIMIT 1)
            FROM dtr_corrections c JOIN users u ON u.id=c.corrected_by
            WHERE c.employee_id=$id AND c.work_date BETWEEN $start AND $end ORDER BY c.id DESC
            """, r => new DtrCorrection(r.GetInt64(0), r.GetFieldValue<DateOnly>(1),
                r.IsDBNull(2) ? null : r.GetDateTime(2), r.IsDBNull(3) ? null : r.GetDateTime(3),
                r.GetBoolean(4), r.GetString(5), r.GetString(6), DateTime.SpecifyKind(r.GetDateTime(7), DateTimeKind.Utc),
                !r.IsDBNull(8) && Enum.TryParse<DtrAction>(r.GetString(8), out var action) ? action :
                    r.GetBoolean(4) ? DtrAction.RestoreOriginal : r.IsDBNull(2) ? DtrAction.NoPunches : DtrAction.ReplaceTimes), range);
        var leave = QueryRows("""
            SELECT work_date,is_paid FROM leave_days WHERE employee_id=$id AND work_date BETWEEN $start AND $end
            """, r => (Date: r.GetFieldValue<DateOnly>(0), Paid: r.GetBoolean(1)), range);
        var locked = QueryRows("""
            SELECT starts_on,ends_on FROM finalized_employee_periods
            WHERE employee_id=$id AND starts_on <= $end AND ends_on >= $start
            """, r => (r.GetFieldValue<DateOnly>(0), r.GetFieldValue<DateOnly>(1)), range);
        var saved = QueryRows("""
            SELECT work_date,correction_id,wage_id,pay_rules_id,day_type,is_rest_day,status,time_in,time_out,
                   worked_minutes,break_minutes,late_minutes,undertime_minutes,overtime_minutes,night_minutes,night_ot_minutes
            FROM daily_time_records WHERE employee_id=$id AND work_date BETWEEN $start AND $end
            """, r => ReadDay(employee, r), range);
        return new DtrInputs(assignments, Shifts().ToDictionary(s => s.Id), wages, rules, CalendarEntries(start, end),
            punches, changes, leave.ToDictionary(x => x.Date, x => x.Paid), saved.ToDictionary(x => x.Date), locked);
    }

    private static DtrRecord ReadDay(long employee, SqliteDataReader r) => new(employee, r.GetFieldValue<DateOnly>(0),
        r.IsDBNull(1) ? null : r.GetInt64(1), r.IsDBNull(2) ? null : r.GetInt64(2),
        r.GetInt64(3), CalendarDayNames.FromStorage(r.GetString(4)), r.GetBoolean(5), r.GetString(6),
        r.IsDBNull(7) ? null : r.GetDateTime(7), r.IsDBNull(8) ? null : r.GetDateTime(8),
        r.GetInt32(9), r.GetInt32(10), r.GetInt32(11), r.GetInt32(12), r.GetInt32(13),
        r.GetInt32(14), r.GetInt32(15));

    public IReadOnlyList<PayrollDay> FrozenDays(long period, long employee) => QueryRows("""
        SELECT work_date,correction_id,wage_id,pay_rules_id,day_type,is_rest_day,status,time_in,time_out,
               worked_minutes,break_minutes,late_minutes,undertime_minutes,overtime_minutes,night_minutes,
               night_ot_minutes,holiday_qualified
        FROM daily_time_records WHERE employee_id=$employee AND period_id=$period ORDER BY work_date
        """, r => new PayrollDay(ReadDay(employee, r), r.IsDBNull(16) ? null : r.GetBoolean(16)),
        ("$employee", employee), ("$period", period)).AsReadOnly();

    public long AppendCorrection(long employee, DateOnly date, DtrAction action,
        DateTime? timeIn, DateTime? timeOut, string reason, long actor)
    {
        long id = Number("""
            INSERT INTO dtr_corrections(employee_id,work_date,time_in,time_out,use_original,reason,corrected_by)
            VALUES ($employee,$date,$in,$out,$reset,$reason,$actor) RETURNING id
            """, ("$employee", employee), ("$date", date), ("$in", LocalStamp(timeIn)), ("$out", LocalStamp(timeOut)),
            ("$reset", action == DtrAction.RestoreOriginal), ("$reason", reason), ("$actor", actor));
        if (action is DtrAction.PaidLeave or DtrAction.UnpaidLeave)
            Execute("""
                INSERT INTO leave_days(employee_id,work_date,is_paid,recorded_by) VALUES ($id,$date,$paid,$actor)
                ON CONFLICT(employee_id,work_date) DO UPDATE SET is_paid=excluded.is_paid,recorded_by=excluded.recorded_by
                """, ("$id", employee), ("$date", date), ("$paid", action == DtrAction.PaidLeave), ("$actor", actor));
        else
            Execute("DELETE FROM leave_days WHERE employee_id=$id AND work_date=$date",
                ("$id", employee), ("$date", date));
        return id;
    }

    public void ClearPendingDtr(long employee, DateOnly date) =>
        Execute("DELETE FROM daily_time_records WHERE employee_id=$id AND work_date=$date AND period_id IS NULL",
            ("$id", employee), ("$date", date));

    public void WriteDtr(DtrRecord row) =>
        Execute("""
            INSERT INTO daily_time_records(employee_id,work_date,correction_id,wage_id,pay_rules_id,
                day_type,is_rest_day,status,time_in,time_out,worked_minutes,break_minutes,late_minutes,
                undertime_minutes,overtime_minutes,night_minutes,night_ot_minutes)
            VALUES ($employee,$date,$correction,$wage,$rules,$type,$rest,$status,$in,$out,
                $worked,$break,$late,$under,$over,$night,$nightOt)
            ON CONFLICT(employee_id,work_date) DO UPDATE SET
                correction_id=excluded.correction_id,wage_id=excluded.wage_id,pay_rules_id=excluded.pay_rules_id,
                day_type=excluded.day_type,is_rest_day=excluded.is_rest_day,status=excluded.status,
                time_in=excluded.time_in,time_out=excluded.time_out,worked_minutes=excluded.worked_minutes,
                break_minutes=excluded.break_minutes,late_minutes=excluded.late_minutes,
                undertime_minutes=excluded.undertime_minutes,overtime_minutes=excluded.overtime_minutes,
                night_minutes=excluded.night_minutes,night_ot_minutes=excluded.night_ot_minutes,
                holiday_qualified=NULL
            """, ("$employee", row.EmployeeId), ("$date", row.Date), ("$correction", row.CorrectionId),
            ("$wage", row.WageId), ("$rules", row.RulesId), ("$type", row.DayType.Label()), ("$rest", row.RestDay),
            ("$status", row.Status), ("$in", LocalStamp(row.TimeIn)), ("$out", LocalStamp(row.TimeOut)),
            ("$worked", row.Worked), ("$break", row.Breaks), ("$late", row.Late),
            ("$under", row.Undertime), ("$over", row.Overtime), ("$night", row.Night), ("$nightOt", row.NightOvertime));
}
