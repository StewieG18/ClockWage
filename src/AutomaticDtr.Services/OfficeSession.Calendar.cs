using AutomaticDtr.Data;
using AutomaticDtr.Models;

namespace AutomaticDtr.Services;

public sealed partial class OfficeSession
{
    public MonthlyCalendar Calendar(DateOnly month)
    {
        using var store = Open();
        return new MonthlyCalendar(store, month);
    }

    // A null target list means the company default. An empty selection is an
    // error, so clearing every checkbox can never change the entire company.
    public int SaveCalendarDay(MonthlyCalendar snapshot, DateOnly date, CalendarDayType type,
        string? description, IReadOnlyCollection<long>? departmentIds = null)
    {
        if (!Enum.IsDefined(type)) throw new ArgumentException("Choose a valid day type.");
        if (departmentIds is { Count: 0 }) throw new ArgumentException("Check at least one department.");
        description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (description is { Length: > 200 } || description?.Any(char.IsControl) == true)
            throw new ArgumentException("Use a single line of up to 200 characters for the name or note.");
        long?[] targets = departmentIds == null ? [null] : departmentIds.Distinct().Select(id => (long?)id).ToArray();

        using var store = Open(write: true);
        var current = ValidateCalendarEdit(store, snapshot, date, targets);
        int changed = 0;
        foreach (var department in targets)
        {
            var previous = current.ExplicitEntry(date, department);
            if (previous?.Type == type && previous.Description == description) continue;
            long id = store.WriteCalendarDay(date, department, type, description, User.Id);
            var scope = department == null ? "Company-wide" : current.Departments.First(d => d.Id == department).Name;
            store.Audit(User.Id, previous == null ? "Create" : "Update", "CalendarDay", id,
                $"{date:yyyy-MM-dd} | {scope} | {Describe(previous)} → {Describe(type, description)}");
            changed++;
        }
        store.Commit();
        return changed;
    }

    public void RemoveCalendarDay(MonthlyCalendar snapshot, DateOnly date, long? departmentId = null)
    {
        using var store = Open(write: true);
        var current = ValidateCalendarEdit(store, snapshot, date, [departmentId]);
        var item = current.ExplicitEntry(date, departmentId)
            ?? throw new InvalidOperationException("There is no saved entry for this scope. Inherited days cannot be removed here.");
        store.DeleteCalendarDay(item.Id);
        store.Audit(User.Id, "Remove", "CalendarDay", item.Id,
            $"{date:yyyy-MM-dd} | {item.Scope} | Removed {Describe(item)}");
        store.Commit();
    }

    private static MonthlyCalendar ValidateCalendarEdit(OfficeStore store, MonthlyCalendar snapshot,
        DateOnly date, long?[] targets)
    {
        // This check runs after acquiring the write lock. A stale multi-department
        // save must not overwrite a second operator's changes, even partially.
        var current = new MonthlyCalendar(store, date);
        if (current.Resolve(date).Locked)
            throw new InvalidOperationException("This date belongs to a finalized payroll period.");
        foreach (var target in targets)
        {
            if (snapshot.ExplicitEntry(date, target) != current.ExplicitEntry(date, target)
                || snapshot.Resolve(date, target) != current.Resolve(date, target))
                throw new InvalidOperationException("The calendar changed. Refresh the month before saving.");
        }
        return current;
    }

    private static string Describe(CalendarEntry? item) =>
        item == null ? "No entry" : Describe(item.Type, item.Description);

    private static string Describe(CalendarDayType type, string? description) =>
        description == null ? type.Label() : $"{type.Label()} ({description})";
}
