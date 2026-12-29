using AutomaticDtr.Models;

namespace AutomaticDtr.UI;

internal static class CalendarColors
{
    public static Color For(CalendarDayType type) => type switch
    {
        CalendarDayType.RegularHoliday => Color.FromArgb(246, 213, 211),
        CalendarDayType.SpecialNonWorking => Color.FromArgb(252, 232, 195),
        CalendarDayType.DoublePay => Color.FromArgb(213, 232, 218),
        CalendarDayType.HalfDay => Color.FromArgb(214, 228, 240),
        CalendarDayType.NoWork => Color.FromArgb(228, 231, 235),
        CalendarDayType.Ordinary => Color.White,
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
