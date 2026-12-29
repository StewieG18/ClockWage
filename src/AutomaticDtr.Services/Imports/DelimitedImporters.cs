using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace AutomaticDtr.Services.Imports;

public sealed class CsvImporter : DelimitedImporter
{
    public override bool Supports(string format) => format == "CSV";
}

public sealed class DatTextImporter : DelimitedImporter
{
    public override bool Supports(string format) => format is "DAT" or "TXT";
}

public abstract class DelimitedImporter : IAttendanceImporter
{
    public abstract bool Supports(string format);

    public AttendanceFile Read(string path, string format, SourceOptions options)
    {
        if (ColumnDetection.Token(Path.GetFileNameWithoutExtension(path)).Contains("template"))
            throw new InvalidDataException("Select a punch log. Fingerprint or template files cannot be imported.");
        using var stream = File.OpenRead(path);
        byte[] sample = new byte[Math.Min(stream.Length, 32768)];
        stream.ReadExactly(sample);
        Encoding encoding = DetectEncoding(sample);
        var prefix = encoding.GetString(sample);
        CheckText(prefix);
        var separator = options.Delimiter ?? GuessDelimiter(prefix);
        if (separator is not ("\t" or "," or ";" or "|" or " "))
            throw new InvalidDataException("Choose a supported delimiter.");
        stream.Position = 0;
        using var parser = new TextFieldParser(stream, encoding, true)
        {
            HasFieldsEnclosedInQuotes = true,
            TrimWhiteSpace = true
        };
        parser.SetDelimiters(separator);
        var rows = new List<InputRow>();
        while (!parser.EndOfData)
        {
            options.Cancellation.ThrowIfCancellationRequested();
            int number = checked((int)parser.LineNumber);
            try
            {
                var fields = parser.ReadFields();
                if (fields == null) break;
                if (separator == " ") fields = fields.Where(s => s.Length > 0).ToArray();
                for (int i = 0; i < fields.Length; i++)
                {
                    CheckText(fields[i]);
                    fields[i] = AttendanceFile.Scalar(fields[i]);
                }
                AttendanceFile.Add(rows, number, fields);
            }
            catch (MalformedLineException)
            {
                AttendanceFile.Add(rows, checked((int)parser.ErrorLineNumber), [], true);
            }
        }
        return new(path, format, options with { Delimiter = separator, Source = null }, rows);
    }

    private static void CheckText(string value)
    {
        if (value.Any(c => c < ' ' && c is not ('\r' or '\n' or '\t')))
            throw new InvalidDataException("Binary data detected. Export a text attendance log from the device.");
    }

    private static Encoding DetectEncoding(byte[] bytes)
    {
        if (bytes.AsSpan().StartsWith(Encoding.Unicode.GetPreamble())) return Encoding.Unicode;
        if (bytes.AsSpan().StartsWith(Encoding.BigEndianUnicode.GetPreamble())) return Encoding.BigEndianUnicode;
        try
        {
            var utf8 = new UTF8Encoding(false, true);
            utf8.GetDecoder().GetCharCount(bytes, 0, bytes.Length, false);
            return utf8;
        }
        catch (DecoderFallbackException) { return Encoding.GetEncoding(1252); }
    }

    private static string GuessDelimiter(string sample)
    {
        var lines = sample.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Take(20).ToArray();
        static int CountOutsideQuotes(string line, char separator)
        {
            bool quoted = false;
            int count = 0;
            foreach (var c in line)
            {
                if (c == '"') quoted = !quoted;
                else if (c == separator && !quoted) count++;
            }
            return count;
        }
        var candidates = new[] { '\t', ',', ';', '|' }
            .Select(c => (Delimiter: c, Counts: lines.Select(s => CountOutsideQuotes(s, c)).Where(n => n > 0).ToArray()))
            .OrderByDescending(x => x.Counts.Length)
            .ThenByDescending(x => x.Counts.Sum()).First();
        return candidates.Counts.Length == 0 ? " " : candidates.Delimiter.ToString();
    }
}
