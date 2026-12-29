namespace AutomaticDtr.Models;

public enum CalendarDayType
{
    Ordinary,
    RegularHoliday,
    SpecialNonWorking,
    DoublePay,
    NoWork,
    HalfDay
}

public static class CalendarDayNames
{
    // These strings also form the storage contract of calendar_days.day_type.
    public static string Label(this CalendarDayType type) => type switch
    {
        CalendarDayType.Ordinary => "Ordinary",
        CalendarDayType.RegularHoliday => "Regular Holiday",
        CalendarDayType.SpecialNonWorking => "Special Non-Working",
        CalendarDayType.DoublePay => "Double Pay",
        CalendarDayType.NoWork => "No Work",
        CalendarDayType.HalfDay => "Half Day",
        _ => throw new ArgumentOutOfRangeException(nameof(type), "Select a valid day type.")
    };

    private static readonly Dictionary<string, CalendarDayType> ByName =
        Enum.GetValues<CalendarDayType>().ToDictionary(type => type.Label());

    internal static CalendarDayType FromStorage(string name) =>
        ByName.TryGetValue(name, out var type) ? type : throw new InvalidDataException("Invalid calendar day type.");
}

public sealed record CalendarDepartment(long Id, string Name)
{
    public override string ToString() => Name;
}

public sealed record CalendarEntry(long Id, DateOnly Date, long? DepartmentId, string? DepartmentName,
    CalendarDayType Type, string? Description, long ChangedBy, string ChangedByName)
{
    public string Scope => DepartmentName ?? "Company-wide";
}

public sealed record CalendarDay(DateOnly Date, CalendarEntry? Entry, bool Locked)
{
    public CalendarDayType Type => Entry?.Type ?? CalendarDayType.Ordinary;
    public string? Description => Entry?.Description;
}
