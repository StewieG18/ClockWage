using System.Data;
using System.Data.OleDb;
using System.Runtime.Versioning;

namespace AutomaticDtr.Services.Imports;

public sealed class AccessImporter : IAttendanceImporter
{
    public bool Supports(string format) => format == "MDB";

    public AttendanceFile Read(string path, string format, SourceOptions options)
    {
        if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("MDB import needs Windows.");
        return ReadAccess(path, format, options);
    }

    [SupportedOSPlatform("windows")]
    private static AttendanceFile ReadAccess(string path, string format, SourceOptions options)
    {
        var provider = new[] { "Microsoft.ACE.OLEDB.16.0", "Microsoft.ACE.OLEDB.12.0", "Microsoft.Jet.OLEDB.4.0" }
            .FirstOrDefault(p => Type.GetTypeFromProgID(p) != null);
        if (provider == null)
            throw new InvalidOperationException($"MDB import needs a {IntPtr.Size * 8}-bit Microsoft Access database engine. You can also export the punch table to CSV.");
        var builder = new OleDbConnectionStringBuilder
        {
            Provider = provider,
            DataSource = Path.GetFullPath(path),
            ["Mode"] = "Read",
            ["Persist Security Info"] = false
        };
        using var connection = new OleDbConnection(builder.ConnectionString);
        connection.Open();
        // Only local, physical user tables. Never execute a saved query or a
        // SQL statement composed from names in an uploaded file or profile.
        using var schema = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, [null, null, null, "TABLE"])
            ?? throw new InvalidDataException("No Access tables found.");
        var names = schema.Rows.Cast<DataRow>().Select(r => (string)r["TABLE_NAME"])
            .Where(n => !n.StartsWith("MSys", StringComparison.OrdinalIgnoreCase) && !ColumnDetection.Sensitive(n))
            .Order(StringComparer.OrdinalIgnoreCase).ToArray();
        string table = AttendanceFile.ChooseSource(names, options.Source);
        using var command = new OleDbCommand(table, connection) { CommandType = CommandType.TableDirect };
        using var reader = command.ExecuteReader(CommandBehavior.SequentialAccess);
        var indexes = Enumerable.Range(0, reader.FieldCount)
            .Where(i => !ColumnDetection.Sensitive(reader.GetName(i)) &&
                reader.GetFieldType(i) != typeof(byte[]) && reader.GetFieldType(i) != typeof(object))
            .ToArray();
        var headers = indexes.Select(reader.GetName).ToArray();
        var rows = new List<InputRow>();
        while (reader.Read())
        {
            options.Cancellation.ThrowIfCancellationRequested();
            var values = indexes.Select(i => AttendanceFile.Scalar(reader.GetValue(i))).ToArray();
            AttendanceFile.Add(rows, rows.Count + 1, values);
        }
        return new(path, format, new SourceOptions(table, Cancellation: options.Cancellation), rows, names, headers);
    }
}
