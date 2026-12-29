using ExcelDataReader;

namespace AutomaticDtr.Services.Imports;

public sealed class ExcelImporter : IAttendanceImporter
{
    public bool Supports(string format) => format is "XLS" or "XLSX";

    public AttendanceFile Read(string path, string format, SourceOptions options)
    {
        using var stream = File.OpenRead(path);
        using var reader = ExcelReaderFactory.CreateReader(stream);
        var names = new List<string>();
        do
        {
            options.Cancellation.ThrowIfCancellationRequested();
            if (!ColumnDetection.Sensitive(reader.Name) && reader.VisibleState == "visible")
                names.Add(reader.Name);
        } while (reader.NextResult());
        string source = AttendanceFile.ChooseSource(names.ToArray(), options.Source);
        reader.Reset();
        while (reader.Name != source)
            if (!reader.NextResult()) throw new InvalidDataException("The worksheet is unavailable.");

        var rows = new List<InputRow>();
        var hidden = new HashSet<int>();
        if (reader.FieldCount > 256)
            throw new InvalidDataException("The worksheet has more than 256 columns. Export the punch table separately.");
        int row = 0;
        while (reader.Read())
        {
            options.Cancellation.ThrowIfCancellationRequested();
            row++;
            var fields = new string[reader.FieldCount];
            bool anyValue = false;
            for (int i = 0; i < fields.Length; i++)
            {
                var cell = hidden.Contains(i) ? null : reader.GetValue(i);
                var value = AttendanceFile.Scalar(cell, cell is double ? reader.GetNumberFormatString(i) : null);
                if (row == (options.HeaderRows ?? 1) && ColumnDetection.Sensitive(value)) hidden.Add(i);
                fields[i] = value;
                anyValue |= cell != null;
            }
            if (anyValue) AttendanceFile.Add(rows, row, fields);
        }
        return new(path, format, options with { Source = source, Delimiter = null }, rows, names.ToArray());
    }
}
