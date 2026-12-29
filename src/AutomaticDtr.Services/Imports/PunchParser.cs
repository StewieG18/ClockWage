using System.Globalization;

namespace AutomaticDtr.Services.Imports;

internal static class PunchParser
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    private static readonly string[] Times = ["H:mm", "H:mm:ss", "H:mm:ss.FFFFFFF", "h:mm tt", "h:mm:ss tt"];
    private static string[] Patterns(params string[] dates) =>
        dates.SelectMany(d => Times.Select(t => $"{d} {t}")).ToArray();
    private static readonly string[] YearFirst = Patterns("yyyy-M-d", "yyyy/M/d", "yyyyMMdd", "d MMM yyyy", "MMM d, yyyy");
    private static readonly string[] MonthFirst = Patterns("M/d/yyyy", "M-d-yyyy");
    private static readonly string[] DayFirst = Patterns("d/M/yyyy", "d-M-yyyy", "d.M.yyyy");

    public static string Direction(string? value) => value?.Trim().ToUpperInvariant() switch
    {
        "0" or "I" or "IN" or "CHECK IN" or "CHECK-IN" or "CHECKIN" or "ENTRY" or "CLOCK IN" => "In",
        "1" or "O" or "OUT" or "CHECK OUT" or "CHECK-OUT" or "CHECKOUT" or "EXIT" or "CLOCK OUT" => "Out",
        _ => "Unknown"
    };

    public static void ValidatePattern(string? pattern)
    {
        if (string.IsNullOrWhiteSpace(pattern)) return;
        if (pattern.Length > 80 || !pattern.Contains("yyyy") || !pattern.Contains('M') ||
            !pattern.Contains('d') || !pattern.Contains('m') || !pattern.Any(c => c is 'H' or 'h') ||
            pattern.Any(c => c is 'z' or 'K'))
            throw new ArgumentException("Use a local date and time format such as dd/MM/yyyy HH:mm:ss.");
        try
        {
            DateTime sample = new(2026, 11, 25, 17, 43, 12);
            if (!DateTime.TryParseExact(sample.ToString(pattern, Invariant), pattern, Invariant,
                DateTimeStyles.None, out var parsed) || parsed.Hour != sample.Hour) throw new FormatException();
        }
        catch (FormatException) { throw new ArgumentException("Check the timestamp format. Use HH for 24-hour time or h with tt for AM/PM."); }
    }

    // A missing date or clock must never be filled with today's date or midnight.
    public static string? ParseStamp(string date, string? time, string? pattern, bool excel, out DateTime stamp)
    {
        stamp = default;
        if (date == "" || time == "") return "MissingTime";
        if (excel && double.TryParse(date, NumberStyles.AllowDecimalPoint, Invariant, out double serial)
            && serial is >= 1 and < 2958466)
        {
            var dt = DateTime.FromOADate(serial);
            date = dt.ToString(time == null ? "yyyy-MM-dd HH:mm:ss" : "yyyy-MM-dd", Invariant);
        }
        if (time != null)
        {
            if (date.EndsWith(" 00:00:00", StringComparison.Ordinal)) date = date[..^9];
            if (excel && double.TryParse(time, NumberStyles.AllowDecimalPoint, Invariant, out double fraction)
                && fraction is >= 0 and < 1)
                time = DateTime.FromOADate(fraction).ToString("HH:mm:ss", Invariant);
            date += " " + time;
        }

        const DateTimeStyles styles = DateTimeStyles.AllowWhiteSpaces;
        if (!string.IsNullOrWhiteSpace(pattern))
        {
            if (!DateTime.TryParseExact(date, pattern, Invariant, styles, out stamp)) return "InvalidTime";
        }
        else
        {
            if (date.Length > 10 && date[10] == 'T') date = date[..10] + " " + date[11..];
            if (!DateTime.TryParseExact(date, YearFirst, Invariant, styles, out stamp))
            {
                bool month = DateTime.TryParseExact(date, MonthFirst, Invariant, styles, out var m);
                bool day = DateTime.TryParseExact(date, DayFirst, Invariant, styles, out var d);
                if (month && day && m != d) return "AmbiguousDate";
                if (!month && !day) return "InvalidTime";
                stamp = month ? m : d;
            }
        }
        stamp = new DateTime(stamp.Ticks - stamp.Ticks % TimeSpan.TicksPerSecond, DateTimeKind.Unspecified);
        return null;
    }
}
