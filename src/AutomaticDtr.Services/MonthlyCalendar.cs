using AutomaticDtr.Data;
using AutomaticDtr.Models;

namespace AutomaticDtr.Services;

public sealed class MonthlyCalendar
{
    private readonly Dictionary<(DateOnly, long?), CalendarEntry> byScope;
    private readonly HashSet<DateOnly> locked;
    private readonly HashSet<long> departmentIds;

    public DateOnly First { get; }
    public DateOnly Last { get; }
    public IReadOnlyList<CalendarEntry> Entries { get; }
    public IReadOnlyList<CalendarDepartment> Departments { get; }

    internal MonthlyCalendar(OfficeStore store, DateOnly month)
    {
        First = new DateOnly(month.Year, month.Month, 1);
        Last = new DateOnly(month.Year, month.Month, DateTime.DaysInMonth(month.Year, month.Month));
        Departments = store.CalendarDepartments().AsReadOnly();
        Entries = store.CalendarEntries(First, Last).AsReadOnly();
        locked = store.LockedCalendarDates(First, Last);
        byScope = Entries.ToDictionary(item => (item.Date, item.DepartmentId));
        departmentIds = Departments.Select(item => item.Id).ToHashSet();
    }

    // Editing a department must target only its own row, even when a holiday
    // is inherited from the company calendar.
    public CalendarEntry? ExplicitEntry(DateOnly date, long? departmentId = null)
    {
        if (date < First || date > Last)
            throw new ArgumentOutOfRangeException(nameof(date), "Select a date in the displayed month.");
        if (departmentId.HasValue && !departmentIds.Contains(departmentId.Value))
            throw new ArgumentException("Choose an existing department.");
        return byScope.GetValueOrDefault((date, departmentId));
    }

    public CalendarDay Resolve(DateOnly date, long? departmentId = null)
    {
        var entry = ExplicitEntry(date, departmentId) ?? byScope.GetValueOrDefault((date, null));
        return new(date, entry, locked.Contains(date));
    }
}
