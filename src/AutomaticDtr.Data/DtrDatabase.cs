using Microsoft.Data.Sqlite;

namespace AutomaticDtr.Data;

public sealed partial class DtrDatabase
{
    private const int ApplicationId = 0x41445452; // ADTR
    public const int SchemaVersion = 2;
    public string FilePath { get; }

    public DtrDatabase(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        FilePath = Path.GetFullPath(filePath);
    }

    public void Initialize()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        using var connection = Open(SqliteOpenMode.ReadWriteCreate);
        // Take the writer lock before checking the version. A second launch
        // will see the committed schema on its turn, even on the first run.
        using var transaction = connection.BeginTransaction(deferred: false);
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "PRAGMA application_id;";
        var applicationId = Convert.ToInt32(command.ExecuteScalar());
        command.CommandText = "PRAGMA user_version;";
        var version = Convert.ToInt32(command.ExecuteScalar());

        if (version == 0 && applicationId == 0)
        {
            command.CommandText = "SELECT EXISTS(SELECT 1 FROM sqlite_schema);";
            if (Convert.ToInt32(command.ExecuteScalar()) != 0)
                throw new InvalidDataException("The selected file already contains another database.");

            using var stream = typeof(DtrDatabase).Assembly.GetManifestResourceStream(
                "AutomaticDtr.Data.Migrations.001_Initial.sql")
                ?? throw new InvalidOperationException("Missing the initial database migration.");
            using var reader = new StreamReader(stream);
            command.CommandText = reader.ReadToEnd();
            command.ExecuteNonQuery();
            version = 1;
        }
        else if (applicationId != ApplicationId)
        {
            throw new InvalidDataException("The selected file is not an Automatic DTR database.");
        }
        if (version == 1)
        {
            using var migration = typeof(DtrDatabase).Assembly.GetManifestResourceStream(
                "AutomaticDtr.Data.Migrations.002_Statutory.sql")
                ?? throw new InvalidOperationException("Missing the statutory deductions migration.");
            using var reader = new StreamReader(migration);
            command.CommandText = reader.ReadToEnd();
            command.ExecuteNonQuery();
        }
        else if (version != SchemaVersion)
        {
            throw new InvalidDataException(
                $"This database uses schema version {version}. This build supports version {SchemaVersion}.");
        }

        transaction.Commit();
    }

    public SqliteConnection OpenConnection() => Open(SqliteOpenMode.ReadWrite);

    private SqliteConnection Open(SqliteOpenMode mode)
    {
        var options = new SqliteConnectionStringBuilder
        {
            DataSource = FilePath,
            Mode = mode,
            ForeignKeys = true,
            RecursiveTriggers = true,
            DefaultTimeout = 10,
            Pooling = false
        };
        var connection = new SqliteConnection(options.ConnectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public IReadOnlyList<SchemaColumn> ReadSchema()
    {
        using var connection = Open(SqliteOpenMode.ReadOnly);
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT t.name, c.name, c.type, c."notnull" OR c.pk, c.pk,
                   (SELECT group_concat(target, ', ') FROM (
                       SELECT DISTINCT f."table" || '.' || f."to" AS target
                       FROM pragma_foreign_key_list(t.name) AS f WHERE f."from" = c.name
                   ))
            FROM sqlite_schema AS t, pragma_table_info(t.name) AS c
            WHERE t.type = 'table' AND t.name NOT GLOB 'sqlite_*'
            ORDER BY t.name, c.cid;
            """;
        using var reader = command.ExecuteReader();
        var columns = new List<SchemaColumn>();
        while (reader.Read())
        {
            columns.Add(new(reader.GetString(0), reader.GetString(1), reader.GetString(2),
                reader.GetBoolean(3), reader.GetInt32(4), reader.IsDBNull(5) ? "" : reader.GetString(5)));
        }
        return columns;
    }

    public void VerifyIntegrity()
    {
        using var connection = Open(SqliteOpenMode.ReadOnly);
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA integrity_check;";
        if (!string.Equals(command.ExecuteScalar() as string, "ok", StringComparison.Ordinal))
            throw new InvalidDataException("SQLite reported a database integrity error.");
        command.CommandText = "PRAGMA foreign_key_check;";
        if (command.ExecuteScalar() is string table)
            throw new InvalidDataException($"A record in {table} references a missing record.");
    }
}

public sealed record SchemaColumn(string Table, string Name, string DataType, bool Required,
    int PrimaryKeyOrder, string References);
