using System.Globalization;

namespace AutomaticDtr.Services.Imports;

internal static class ColumnDetection
{
    private static readonly string[] IdNames =
        ["biometricuserid", "biometricid", "biometricno", "userid", "userno", "pin", "enrollnumber",
         "enrollno", "enrollmentno", "enrolno", "enno", "badge", "badgeno", "acno", "personid", "employeeid",
         "employeeno", "employeecode", "empid", "empno", "deviceuserid", "user", "id"];
    private static readonly string[] StampNames =
        ["timestamp", "checktime", "datetime", "punchtime", "logtime", "punchdatetime",
         "attendancetime", "transactiontime", "recordtime", "logdatetime", "dateandtime", "scantime"];
    private static readonly string[] DateNames = ["date", "logdate", "punchdate", "checkdate", "attendancedate"];
    private static readonly string[] TimeNames = ["time", "clocktime", "hourofday"];
    private static readonly string[] DirectionNames =
        ["direction", "checktype", "inout", "inoutmode", "iomd", "punchstate", "punchtype", "state", "status", "iostate"];

    public static string Token(string name) => new(name.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());

    public static bool Sensitive(string name)
    {
        var token = Token(name);
        return token.Contains("template") || token.Contains("fingerprint") || token.Contains("fingertmp")
            || token.Contains("fingertemplate") || token.Contains("faceprint") || token.Contains("password")
            || token.Contains("biometricdata") || token.Contains("facial") || token.Contains("photo")
            || token.Contains("image") || token.Contains("blob") || token.StartsWith("fptemp", StringComparison.Ordinal)
            || token is "fp" or "finger" or "fingers" or "face" or "faces" or "pin2data" or "pwd";
    }

    public static int HeaderCount(List<InputRow> rows)
    {
        for (int i = 0; i < Math.Min(20, rows.Count); i++)
        {
            var names = rows[i].Cells.Select(Token).ToArray();
            if (names.Intersect(IdNames).Any() || names.Intersect(StampNames).Any() ||
                names.Intersect(DateNames).Any() && names.Intersect(TimeNames).Any()) return i + 1;
        }
        return 0;
    }

    public static (Column[] Columns, ColumnMapping Mapping) Detect(string[] headers, IReadOnlyList<InputRow> rows,
        HashSet<int> blocked)
    {
        int width = Math.Max(headers.Length, rows.Take(50).Select(x => x.Cells.Length).DefaultIfEmpty().Max());
        var columns = new List<Column>();
        var tokens = new string[width];
        var samples = new string[width];
        for (int index = 0; index < width; index++)
        {
            var header = index < headers.Length ? headers[index] : "";
            if (blocked.Contains(index)) continue;
            var token = Token(header);
            tokens[index] = token;
            string value = rows.Take(12).Select(row => row.At(index)).FirstOrDefault(v => v != "") ?? "";
            samples[index] = value;
            bool named = header.Length is > 0 and <= 64 && header.Any(char.IsLetter)
                && headers.Count(h => Token(h) == token) == 1;
            string key = named ? "name:" + token : "index:" + index.ToString(CultureInfo.InvariantCulture);
            // Only short, attendance-shaped sample values are suitable for UI hints.
            string hint = value.Length is > 0 and <= 25 && (value.All(c => char.IsAsciiDigit(c) || "-/:. TAMP".Contains(c))
                || PunchParser.Direction(value) != "Unknown")
                ? $"  ({value})" : "";
            columns.Add(new(index, key, $"{index + 1}. {(named ? header : "Column")}{hint}"));
        }
        int Find(string[] options)
        {
            foreach (var name in options)
            {
                var index = Array.IndexOf(tokens, name);
                if (index >= 0) return index;
            }
            return -1;
        }
        int id = Find(IdNames), stamp = Find(StampNames), date = Find(DateNames), time = Find(TimeNames);
        int direction = Find(DirectionNames);
        if (date >= 0 && (time >= 0 || stamp >= 0 && IsClock(samples[stamp])))
        {
            if (time < 0) time = stamp;
            stamp = date;
        }
        else
        {
            if (stamp < 0) stamp = date >= 0 ? date : time;
            time = -1;
        }
        if (stamp < 0)
            stamp = Array.FindIndex(samples, s => s != null && s.Length >= 8 && s.Any(char.IsDigit)
                && (s.Count(c => c == '-') >= 2 || s.Count(c => c == '/') >= 2));
        if (id < 0 && headers.Length == 0)
            id = columns.Select(c => c.Index).FirstOrDefault(i => i != stamp && !IsClock(samples[i]), -1);
        if (time < 0 && stamp >= 0 && !samples[stamp].Contains(':') && stamp + 1 < width && IsClock(samples[stamp + 1]))
            time = stamp + 1;
        if (headers.Length == 0 && stamp >= 0)
        {
            int next = (time >= 0 ? time : stamp) + 1;
            if (next == width - 1 && PunchParser.Direction(samples[next]) != "Unknown") direction = next;
        }
        return (columns.ToArray(), new ColumnMapping(id, stamp, time >= 0 ? time : null,
            direction >= 0 ? direction : null));
    }

    private static bool IsClock(string? value) => value?.Contains(':') == true && !value.Contains('-') && !value.Contains('/');
}
