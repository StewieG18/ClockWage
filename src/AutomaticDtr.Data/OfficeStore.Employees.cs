using AutomaticDtr.Models;

namespace AutomaticDtr.Data;

internal sealed partial class OfficeStore
{
    public List<string> Departments()
    {
        using var cmd = Command("SELECT name FROM departments ORDER BY name");
        using var reader = cmd.ExecuteReader();
        var items = new List<string>();
        while (reader.Read()) items.Add(reader.GetString(0));
        return items;
    }

    public List<Shift> Shifts()
    {
        using var cmd = Command("""
            SELECT s.id,s.name,s.start_minute,s.end_minute,s.grace_minutes,
                   b.offset_minutes,b.duration_minutes,b.is_paid
              FROM shifts s LEFT JOIN shift_breaks b ON s.id=b.shift_id
             ORDER BY s.name,b.offset_minutes
            """);
        using var reader = cmd.ExecuteReader();
        var shifts = new List<Shift>();
        var breaks = new List<ShiftBreak>();
        while (reader.Read())
        {
            long id = reader.GetInt64(0);
            if (shifts.Count == 0 || shifts[^1].Id != id)
            {
                breaks = new List<ShiftBreak>();
                shifts.Add(new Shift(id, reader.GetString(1), TimeOnly.MinValue.AddMinutes(reader.GetInt32(2)),
                    TimeOnly.MinValue.AddMinutes(reader.GetInt32(3)), reader.GetInt32(4), breaks));
            }
            if (!reader.IsDBNull(5))
            {
                var start = shifts[^1].Start.AddMinutes(reader.GetInt32(5));
                breaks.Add(new ShiftBreak(start, start.AddMinutes(reader.GetInt32(6)), reader.GetBoolean(7)));
            }
        }
        return shifts;
    }

    public long InsertShift(Shift shift)
    {
        if (Number("SELECT count(*) FROM shifts WHERE name=$name", ("$name", shift.Name)) > 0)
            throw new ArgumentException("A shift with that name already exists.");
        var id = Number("""
            INSERT INTO shifts(name,start_minute,end_minute,grace_minutes)
            VALUES ($name,$start,$end,$grace) RETURNING id
            """, ("$name", shift.Name), ("$start", (int)shift.Start.ToTimeSpan().TotalMinutes),
            ("$end", (int)shift.End.ToTimeSpan().TotalMinutes), ("$grace", shift.GraceMinutes));
        foreach (var item in shift.Breaks)
        {
            Execute("""
                INSERT INTO shift_breaks(shift_id,offset_minutes,duration_minutes,is_paid)
                VALUES ($id,$offset,$duration,$paid)
                """, ("$id", id), ("$offset", (int)(item.Start - shift.Start).TotalMinutes),
                ("$duration", (int)(item.End - item.Start).TotalMinutes), ("$paid", item.Paid));
        }
        return id;
    }

    public List<EmployeeRow> Employees(DateOnly asOf)
    {
        // Find the last applicable assignment and wage independently. A missing
        // wage must never hide an employee created by HR.
        using var cmd = Command("""
            SELECT e.id,e.employee_no,e.biometric_user_id,e.full_name,e.is_active,
                   a.effective_from,d.name,a.position,a.shift_id,a.rest_day_iso,s.name,
                   w.effective_from,w.rate_type,w.rate_centavos
              FROM employees e
              LEFT JOIN employee_assignments a ON a.employee_id=e.id AND a.effective_from=(
                   SELECT max(effective_from) FROM employee_assignments
                    WHERE employee_id=e.id AND effective_from <= $date)
              LEFT JOIN departments d ON d.id=a.department_id
              LEFT JOIN shifts s ON s.id=a.shift_id
              LEFT JOIN wage_history w ON w.id=(
                   SELECT id FROM wage_history WHERE employee_id=e.id AND effective_from <= $date
                    ORDER BY effective_from DESC,id DESC LIMIT 1)
             ORDER BY e.full_name COLLATE NOCASE,e.employee_no
            """, ("$date", asOf));
        using var reader = cmd.ExecuteReader();
        var rows = new List<EmployeeRow>();
        while (reader.Read())
        {
            var assignment = reader.IsDBNull(5) ? null : new Assignment(reader.GetFieldValue<DateOnly>(5),
                reader.GetString(6), reader.GetString(7), reader.GetInt64(8), reader.GetInt32(9));
            var rate = reader.IsDBNull(11) ? null : new Wage(reader.GetFieldValue<DateOnly>(11),
                Enum.Parse<RateType>(reader.GetString(12)), reader.GetInt64(13) / 100m);
            rows.Add(new EmployeeRow(reader.GetInt64(0), reader.GetString(1), reader.GetString(2),
                reader.GetString(3), reader.GetBoolean(4), assignment,
                reader.IsDBNull(10) ? null : reader.GetString(10), rate));
        }
        return rows;
    }

    public void RequireEmployee(long id)
    {
        if (Number("SELECT count(*) FROM employees WHERE id=$id", ("$id", id)) == 0)
            throw new ArgumentException("The employee no longer exists. Refresh the list.");
    }

    public long SaveEmployee(long? id, EmployeeEdit edit)
    {
        if (id.HasValue) RequireEmployee(id.Value);
        if (Number("SELECT count(*) FROM employees WHERE employee_no=$no AND id IS NOT $id",
            ("$no", edit.EmployeeNo), ("$id", id)) > 0)
            throw new ArgumentException("Employee ID is already in use.");
        if (Number("SELECT count(*) FROM employees WHERE biometric_user_id=$bio AND id IS NOT $id",
            ("$bio", edit.BiometricId), ("$id", id)) > 0)
            throw new ArgumentException("Biometric user ID is already in use.");

        var a = edit.Assignment;
        if (Number("SELECT count(*) FROM shifts WHERE id=$shift", ("$shift", a.ShiftId)) == 0)
            throw new ArgumentException("Choose a valid shift.");

        long savedId;
        if (id.HasValue)
        {
            savedId = id.Value;
            Execute("""
                UPDATE employees SET employee_no=$no,biometric_user_id=$bio,full_name=$name,is_active=$active
                 WHERE id=$id
                """, ("$no", edit.EmployeeNo), ("$bio", edit.BiometricId), ("$name", edit.FullName),
                ("$active", edit.Active), ("$id", savedId));
        }
        else
        {
            savedId = Number("""
                INSERT INTO employees(employee_no,biometric_user_id,full_name,is_active)
                VALUES ($no,$bio,$name,$active) RETURNING id
                """, ("$no", edit.EmployeeNo), ("$bio", edit.BiometricId),
                ("$name", edit.FullName), ("$active", edit.Active));
        }
        Execute("INSERT INTO departments(name) VALUES ($name) ON CONFLICT(name) DO NOTHING",
            ("$name", a.Department));
        Execute("""
            INSERT INTO employee_assignments(employee_id,effective_from,department_id,position,shift_id,rest_day_iso)
            VALUES ($id,$date,(SELECT id FROM departments WHERE name=$department),$position,$shift,$rest)
            ON CONFLICT(employee_id,effective_from) DO UPDATE SET
                department_id=excluded.department_id,position=excluded.position,
                shift_id=excluded.shift_id,rest_day_iso=excluded.rest_day_iso
            """, ("$id", savedId), ("$date", a.From), ("$department", a.Department),
            ("$position", a.Position), ("$shift", a.ShiftId), ("$rest", a.RestDayIso));
        return savedId;
    }

    public List<WageEntry> Wages(long employeeId)
    {
        using var cmd = Command("""
            SELECT w.id,w.effective_from,w.rate_type,w.rate_centavos,u.username,w.created_utc
              FROM wage_history w JOIN users u ON u.id=w.created_by
             WHERE w.employee_id=$id ORDER BY w.effective_from DESC,w.id DESC
            """, ("$id", employeeId));
        using var reader = cmd.ExecuteReader();
        var rows = new List<WageEntry>();
        while (reader.Read())
        {
            var rate = new Wage(reader.GetFieldValue<DateOnly>(1), Enum.Parse<RateType>(reader.GetString(2)),
                reader.GetInt64(3) / 100m);
            rows.Add(new WageEntry(reader.GetInt64(0), rate, reader.GetString(4),
                DateTime.SpecifyKind(reader.GetDateTime(5), DateTimeKind.Utc)));
        }
        return rows;
    }

    public long AddWage(long employeeId, DateOnly from, RateType type, long centavos, long actorId) =>
        Number("""
            INSERT INTO wage_history(employee_id,effective_from,rate_type,rate_centavos,created_by)
            VALUES ($employee,$date,$type,$centavos,$actor) RETURNING id
            """, ("$employee", employeeId), ("$date", from), ("$type", type.ToString()),
            ("$centavos", centavos), ("$actor", actorId));
}
