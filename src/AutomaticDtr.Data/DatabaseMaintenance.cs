using Microsoft.Data.Sqlite;

namespace AutomaticDtr.Data;

public sealed record AuditEntry(long Id, DateTime RecordedUtc, string Actor, string Action, string Area, string Key, string Summary);

internal sealed partial class OfficeStore
{
    public List<AuditEntry> Activity(DateTime fromUtc, DateTime untilUtc) => QueryRows("""
        SELECT l.id,l.occurred_utc,coalesce(u.username,'System'),l.action,l.entity_type,
            coalesce(l.entity_key,''),l.summary FROM audit_log l LEFT JOIN users u ON u.id=l.actor_id
            WHERE l.occurred_utc >= $start AND l.occurred_utc < $end ORDER BY l.id DESC
        """, r => new AuditEntry(r.GetInt64(0), DateTime.SpecifyKind(r.GetDateTime(1), DateTimeKind.Utc),
            r.GetString(2), r.GetString(3), r.GetString(4), r.GetString(5), r.GetString(6)),
        ("$start", LocalStamp(fromUtc)), ("$end", LocalStamp(untilUtc)));

    public void BackupTo(string path) => DtrDatabase.WriteCopy(connection, path);
}

public sealed partial class DtrDatabase
{
    // Create a new file only. SQLite's backup API includes committed journal
    // contents and avoids copying a live database as a plain file.
    internal static void WriteCopy(SqliteConnection source, string path)
    {
        using (new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { }
        try
        {
            var target = new DtrDatabase(path);
            using (var copy = target.OpenConnection()) source.BackupDatabase(copy);
            target.VerifyIntegrity();
        }
        catch
        {
            File.Delete(path);
            throw;
        }
    }

    private static List<string> SchemaSignature(SqliteConnection connection, SqliteTransaction? transaction = null)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            SELECT sql FROM sqlite_schema WHERE name NOT GLOB 'sqlite_*' AND sql IS NOT NULL ORDER BY type,name
            """;
        using var r = command.ExecuteReader();
        var definitions = new List<string>();
        while (r.Read()) definitions.Add(r.GetString(0).ReplaceLineEndings("\n"));
        return definitions;
    }

    internal string RestoreCopy(string path, LoginRecord identity)
    {
        if (Path.GetFullPath(path).Equals(FilePath, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Choose a backup file separate from the live database.");
        using var source = new DtrDatabase(path).Open(SqliteOpenMode.ReadOnly);
        using var snapshot = source.BeginTransaction(deferred: true);
        using var verify = source.CreateCommand();
        verify.Transaction = snapshot;
        verify.CommandText = "PRAGMA application_id";
        if (Convert.ToInt32(verify.ExecuteScalar()) != ApplicationId) throw new InvalidDataException("Choose an Automatic DTR backup.");
        verify.CommandText = "PRAGMA user_version";
        int version = Convert.ToInt32(verify.ExecuteScalar());
        if (version == 1)
        {
            // Upgrade a private copy. Keep the original backup read-only and
            // apply every normal restore check to the resulting v2 database.
            var temp = Path.Combine(Path.GetDirectoryName(FilePath)!, $"upgrade-{Guid.NewGuid():N}.db");
            WriteCopy(source, temp);
            try
            {
                new DtrDatabase(temp).Initialize();
                return RestoreCopy(temp, identity);
            }
            finally { File.Delete(temp); }
        }
        if (version != SchemaVersion) throw new InvalidDataException("The backup has a different schema version.");
        verify.CommandText = "PRAGMA integrity_check";
        if (verify.ExecuteScalar() as string != "ok") throw new InvalidDataException("The backup failed its integrity check.");
        verify.CommandText = "PRAGMA foreign_key_check";
        if (verify.ExecuteScalar() != null) throw new InvalidDataException("The backup contains invalid references.");

        using var live = OpenConnection();
        // Retain the exclusive database lock between the recovery snapshot
        // and the atomic SQLite backup into the live file.
        using var command = live.CreateCommand();
        command.CommandText = "PRAGMA locking_mode=EXCLUSIVE; BEGIN EXCLUSIVE; COMMIT;";
        command.ExecuteNonQuery();
        if (!SchemaSignature(source, snapshot).SequenceEqual(SchemaSignature(live)))
            throw new InvalidDataException("The backup structure does not match this database.");
        verify.CommandText = "SELECT count(*) FROM users WHERE is_active=1 AND role='Admin'";
        if (Convert.ToInt64(verify.ExecuteScalar()) == 0)
            throw new InvalidDataException("A backup must contain an active Admin account.");
        command.CommandText = """
            SELECT count(*) FROM users WHERE id=$id AND username=$name AND password_hash=$hash
                AND is_active=1 AND role='Admin'
            """;
        command.Parameters.AddWithValue("$id", identity.Account.Id);
        command.Parameters.AddWithValue("$name", identity.Account.Username);
        command.Parameters.AddWithValue("$hash", identity.PasswordHash);
        if (Convert.ToInt64(command.ExecuteScalar()) != 1) throw new UnauthorizedAccessException("Sign in again as Admin.");

        var recovery = Path.Combine(Path.GetDirectoryName(FilePath)!, $"before-restore-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.db");
        WriteCopy(live, recovery);
        source.BackupDatabase(live);
        return recovery;
    }
}
