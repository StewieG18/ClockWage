namespace AutomaticDtr.Models;

public enum UserRole { Admin, HR }
public enum RateType { Daily, Hourly, Monthly }

public sealed record Account(long Id, string Username, UserRole Role, bool Active);

public sealed record ShiftBreak(TimeOnly Start, TimeOnly End, bool Paid);
public sealed record Shift(long Id, string Name, TimeOnly Start, TimeOnly End, int GraceMinutes,
    IReadOnlyList<ShiftBreak> Breaks)
{
    public string Schedule => $"{Start:HH:mm} – {End:HH:mm}" + (End < Start ? " (+1 day)" : "");
    public string Display => $"{Name}   {Schedule}";
}

public sealed record Assignment(DateOnly From, string Department, string Position, long ShiftId, int RestDayIso);
public sealed record EmployeeEdit(string EmployeeNo, string BiometricId, string FullName, bool Active,
    Assignment Assignment);

public sealed record Wage(DateOnly From, RateType Type, decimal Pesos);
public sealed record WageEntry(long Id, Wage Rate, string Author, DateTime RecordedUtc);
public sealed record EmployeeRow(long Id, string EmployeeNo, string BiometricId, string FullName, bool Active,
    Assignment? Assignment, string? ShiftName, Wage? Rate);
public sealed record Roster(IReadOnlyList<EmployeeRow> Employees, IReadOnlyList<string> Departments,
    IReadOnlyList<Shift> Shifts);
