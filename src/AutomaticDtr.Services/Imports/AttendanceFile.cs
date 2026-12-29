using System.Globalization;
using System.Text;

namespace AutomaticDtr.Services.Imports;

public interface IAttendanceImporter
{
    bool Supports(string format);
    AttendanceFile Read(string path, string format, SourceOptions options);
}

public sealed record SourceOptions(string? Source = null, string? Delimiter = null, int? HeaderRows = null,
    CancellationToken Cancellation = default);
public sealed record Column(int Index, string Key, string Label)
{
    public override string ToString() => Label;
}
public sealed record ColumnMapping(int User, int Timestamp, int? Time = null, int? Direction = null,
    string? TimestampFormat = null);

internal sealed record InputRow(int Number, string[] Cells, bool Malformed = false)
{
    public string At(int index) => index >= 0 && index < Cells.Length ? Cells[index] : "";
}

public sealed class AttendanceFile
{
    private static readonly IAttendanceImporter[] Importers =
        [new DatTextImporter(), new CsvImporter(), new ExcelImporter(), new AccessImporter()];

    public string FileName { get; }
    public string Format { get; }
    public string? Source { get; }
    public string? Delimiter { get; }
    public int HeaderRows { get; }
    public IReadOnlyList<string> Sources { get; }
    public IReadOnlyList<Column> Columns { get; }
    public ColumnMapping Suggested { get; }
    internal IReadOnlyList<InputRow> Rows { get; }

    internal AttendanceFile(string path, string format, SourceOptions options, List<InputRow> rows,
        string[]? sources = null, string[]? fields = null)
    {
        FileName = Path.GetFileName(path);
        Format = format;
        Sources = sources ?? [];
        Source = options.Source;
        Delimiter = options.Delimiter;
        int detected = fields == null ? ColumnDetection.HeaderCount(rows) : 0;
        HeaderRows = fields != null ? 0 : options.HeaderRows ?? detected;
        if (HeaderRows < 0 || HeaderRows > rows.Count)
            throw new InvalidDataException("The header count exceeds the available rows.");
        string[] headers = fields ?? (HeaderRows > 0 ? rows[HeaderRows - 1].Cells : []);
        // A manual skip count must not re-enable columns excluded by the original header.
        var blocked = new HashSet<int>();
        void Exclude(string[] names)
        {
            for (int i = 0; i < names.Length; i++)
                if (ColumnDetection.Sensitive(names[i])) blocked.Add(i);
        }
        Exclude(headers);
        if (detected > 0) Exclude(rows[detected - 1].Cells);
        Rows = rows.Skip(HeaderRows).ToArray();
        if (blocked.Count != 0)
        {
            foreach (var row in Rows)
            {
                options.Cancellation.ThrowIfCancellationRequested();
                foreach (var i in blocked)
                    if (i < row.Cells.Length) row.Cells[i] = "";
            }
        }
        var schema = ColumnDetection.Detect(headers, Rows, blocked);
        Columns = schema.Columns;
        Suggested = schema.Mapping;
    }

    public static AttendanceFile Open(string path, SourceOptions? options = null)
    {
        options?.Cancellation.ThrowIfCancellationRequested();
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var format = DetectFormat(path);
        return Importers.First(reader => reader.Supports(format)).Read(path, format, options ?? new());
    }

    private static string DetectFormat(string path)
    {
        using var stream = File.OpenRead(path);
        Span<byte> head = stackalloc byte[32];
        var bytes = head[..stream.ReadAtLeast(head, 32, throwOnEndOfStream: false)];
        if (bytes.IsEmpty) throw new InvalidDataException("The file is empty.");
        if (bytes.Length > 18 && bytes[4..].StartsWith("Standard Jet DB"u8)) return "MDB";
        if (bytes.StartsWith("PK\u0003\u0004"u8)) return "XLSX";
        if (bytes.StartsWith(new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 })) return "XLS";
        string extension = Path.GetExtension(path).TrimStart('.').ToUpperInvariant();
        if (extension is "DAT" or "TXT" or "CSV") return extension;
        if (extension == "XLS") return "XLS"; // Older BIFF streams have no compound-file header.
        throw new InvalidDataException("Choose a DAT, TXT, CSV, XLS, XLSX or Access MDB attendance export.");
    }

    internal static string ChooseSource(string[] names, string? requested)
    {
        if (names.Length == 0) throw new InvalidDataException("No readable attendance sheets or tables found.");
        if (requested != null)
            return names.FirstOrDefault(n => n.Equals(requested, StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidDataException("The saved sheet or table is missing. Choose Auto-detect.");
        return names.FirstOrDefault(n => ColumnDetection.Token(n) is
            "checkinout" or "attlog" or "attendance" or "attendancelogs" or "punches" or "logs") ?? names[0];
    }

    internal static string Scalar(object? value, string? numberFormat = null)
    {
        if (value is null or DBNull or byte[]) return "";
        if (value is DateTime dt)
            return dt.ToString(dt.Year < 1901 ? "HH:mm:ss" : "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        if (value is TimeSpan ts) return ts.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture);
        if (value is double n && numberFormat is { Length: > 1 and <= 32 } && numberFormat.All(c => c == '0'))
            return n.ToString(numberFormat, CultureInfo.InvariantCulture);
        var text = Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? "";
        return text.Length <= 128 && !text.Any(char.IsControl) ? text : "";
    }

    internal static void Add(List<InputRow> rows, int number, string[] fields, bool malformed = false)
    {
        if (rows.Count >= 250_000) throw new InvalidDataException("Split the export into files of at most 250,000 rows.");
        if (fields.Length > 256) throw new InvalidDataException("Choose an attendance export with at most 256 columns.");
        rows.Add(new(number, fields, malformed));
    }
}
