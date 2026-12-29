using AutomaticDtr.Data;
using AutomaticDtr.Models;

namespace AutomaticDtr.Services;

public sealed partial class OfficeSession
{
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(8));

    private static string Required(string text, string label)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException($"Enter {label}.");
        return text.Trim();
    }

    public Roster Roster(DateOnly asOf)
    {
        using var store = Open();
        return new Roster(store.Employees(asOf), store.Departments(), store.Shifts());
    }

    public IReadOnlyList<Shift> Shifts()
    {
        using var store = Open();
        return store.Shifts();
    }

    public long CreateShift(string name, TimeOnly start, TimeOnly end, int graceMinutes,
        IEnumerable<ShiftBreak> breaks)
    {
        static void WholeMinute(TimeOnly time)
        {
            if (time.Ticks % TimeSpan.TicksPerMinute != 0)
                throw new ArgumentException("Enter shift and break times to the nearest minute.");
        }
        name = Required(name, "a shift name");
        WholeMinute(start);
        WholeMinute(end);
        if (start == end) throw new ArgumentException("Start and end times must differ.");
        var span = end - start; // TimeOnly subtraction wraps at midnight.
        if (graceMinutes < 0 || graceMinutes >= span.TotalMinutes)
            throw new ArgumentException("Grace minutes must be shorter than the shift.");

        var ordered = breaks.OrderBy(b => b.Start - start).ToArray();
        TimeSpan lastEnd = TimeSpan.Zero, totalBreak = TimeSpan.Zero;
        foreach (var b in ordered)
        {
            WholeMinute(b.Start);
            WholeMinute(b.End);
            var offset = b.Start - start;
            var duration = b.End - b.Start;
            if (duration == TimeSpan.Zero || offset + duration > span)
                throw new ArgumentException("Each break must start and finish within the shift.");
            if (offset < lastEnd) throw new ArgumentException("Breaks cannot overlap.");
            lastEnd = offset + duration;
            totalBreak += duration;
        }
        if (totalBreak >= span) throw new ArgumentException("Leave working time outside the breaks.");
        using var store = Open(write: true);
        long id = store.InsertShift(new Shift(0, name, start, end, graceMinutes, ordered));
        store.Audit(User.Id, "Create", "Shift", id, $"Created shift with {ordered.Length} break(s).");
        store.Commit();
        return id;
    }

    public long SaveEmployee(long? id, EmployeeEdit edit, Wage? initialRate = null)
    {
        using var store = Open(write: true, admin: initialRate != null);
        if (id.HasValue && initialRate != null)
            throw new ArgumentException("Use Wage history to change an existing employee’s rate.");

        var a = edit.Assignment;
        if (a.RestDayIso is < 1 or > 7) throw new ArgumentException("Choose a rest day.");
        var clean = edit with
        {
            EmployeeNo = Required(edit.EmployeeNo, "the employee ID"),
            BiometricId = Required(edit.BiometricId, "the biometric user ID"),
            FullName = Required(edit.FullName, "the employee’s name"),
            Assignment = a with
            {
                Department = Required(a.Department, "a department"),
                Position = Required(a.Position, "a position")
            }
        };
        long savedId = store.SaveEmployee(id, clean);
        store.Audit(User.Id, id.HasValue ? "Edit" : "Create", "Employee", savedId,
            $"Assignment effective {a.From:yyyy-MM-dd}. Employee {(clean.Active ? "active" : "inactive")}.");
        if (initialRate != null) RecordWage(store, savedId, initialRate);
        store.Commit();
        return savedId;
    }

    public IReadOnlyList<WageEntry> WageHistory(long employeeId)
    {
        using var store = Open();
        store.RequireEmployee(employeeId);
        return store.Wages(employeeId);
    }

    public void AddWage(long employeeId, Wage rate)
    {
        using var store = Open(write: true, admin: true);
        store.RequireEmployee(employeeId);
        RecordWage(store, employeeId, rate);
        store.Commit();
    }

    private void RecordWage(OfficeStore store, long employeeId, Wage rate)
    {
        if (!Enum.IsDefined(rate.Type)) throw new ArgumentException("Choose a rate type.");
        if (rate.Pesos <= 0 || rate.Pesos > Money.ToPesos(long.MaxValue))
            throw new ArgumentException("Enter a positive PHP amount within the supported range.");
        long id = store.AddWage(employeeId, rate.From, rate.Type, Money.ToCentavos(rate.Pesos), User.Id);
        store.Audit(User.Id, "AddWage", "Wage", id,
            $"Employee {employeeId}, {rate.Type} rate effective {rate.From:yyyy-MM-dd}.");
    }
}
