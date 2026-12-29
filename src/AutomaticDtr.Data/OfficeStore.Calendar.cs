using AutomaticDtr.Models;

namespace AutomaticDtr.Data;

internal sealed partial class OfficeStore
{
    public List<CalendarDepartment> CalendarDepartments()
    {
        using var command = Command("SELECT id,name FROM departments ORDER BY name");
        using var reader = command.ExecuteReader();
        var result = new List<CalendarDepartment>();
        while (reader.Read()) result.Add(new(reader.GetInt64(0), reader.GetString(1)));
        return result;
    }

    public List<CalendarEntry> CalendarEntries(DateOnly start, DateOnly end)
    {
        using var command = Command("""
            SELECT c.id,c.work_date,c.department_id,d.name,c.day_type,c.description,c.changed_by,u.username
              FROM calendar_days c
              LEFT JOIN departments d ON d.id = c.department_id
              JOIN users u ON u.id = c.changed_by
             WHERE c.work_date BETWEEN $start AND $end
             ORDER BY c.work_date,d.name
            """, ("$start", start), ("$end", end));
        using var reader = command.ExecuteReader();
        var result = new List<CalendarEntry>();
        while (reader.Read())
        {
            result.Add(new(reader.GetInt64(0), reader.GetFieldValue<DateOnly>(1),
                reader.IsDBNull(2) ? null : reader.GetInt64(2), reader.IsDBNull(3) ? null : reader.GetString(3),
                CalendarDayNames.FromStorage(reader.GetString(4)), reader.IsDBNull(5) ? null : reader.GetString(5),
                reader.GetInt64(6), reader.GetString(7)));
        }
        return result;
    }

    public HashSet<DateOnly> LockedCalendarDates(DateOnly start, DateOnly end)
    {
        using var command = Command("""
            SELECT max(starts_on,$start), min(ends_on,$end) FROM finalized_periods
             WHERE starts_on <= $end AND ends_on >= $start
            """, ("$start", start), ("$end", end));
        using var reader = command.ExecuteReader();
        var dates = new HashSet<DateOnly>();
        while (reader.Read())
        {
            var first = reader.GetFieldValue<DateOnly>(0);
            var last = reader.GetFieldValue<DateOnly>(1);
            for (int day = first.DayNumber; day <= last.DayNumber; day++)
                dates.Add(DateOnly.FromDayNumber(day));
        }
        return dates;
    }

    public long WriteCalendarDay(DateOnly date, long? departmentId, CalendarDayType type,
        string? description, long actor)
    {
        // The two uniqueness rules cover named departments and the NULL company scope.
        // Updating in place keeps the original ID for the audit trail.
        return Number("""
            INSERT INTO calendar_days(work_date,department_id,day_type,description,changed_by)
            VALUES ($date,$department,$type,$description,$actor)
            ON CONFLICT DO UPDATE SET day_type=excluded.day_type,
                description=excluded.description,changed_by=excluded.changed_by
            RETURNING id
            """, ("$date", date), ("$department", departmentId), ("$type", type.Label()),
            ("$description", description), ("$actor", actor));
    }

    public void DeleteCalendarDay(long id) =>
        Execute("DELETE FROM calendar_days WHERE id=$id", ("$id", id));
}
