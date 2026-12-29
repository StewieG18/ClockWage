using System.Globalization;
using AutomaticDtr.Models;
using Microsoft.Data.Sqlite;

namespace AutomaticDtr.Data;

internal sealed partial class OfficeStore
{
    public List<ImportProfile> Profiles()
    {
        using var cmd = Command("""
            SELECT id,name,format,sheet_or_table,delimiter,header_rows,user_id_column,timestamp_column,
                   time_column,direction_column,timestamp_format FROM import_profiles ORDER BY name
            """);
        using var r = cmd.ExecuteReader();
        string? Optional(int i) => r.IsDBNull(i) ? null : r.GetString(i);
        var list = new List<ImportProfile>();
        while (r.Read())
            list.Add(new(r.GetInt64(0), r.GetString(1), r.GetString(2), Optional(3), Optional(4),
                r.GetInt32(5), r.GetString(6), r.GetString(7), Optional(8), Optional(9), Optional(10)));
        return list;
    }

    public long SaveProfile(ImportProfile p, long actor)
    {
        const string insert = """
            INSERT INTO import_profiles(name,format,sheet_or_table,delimiter,header_rows,user_id_column,
                timestamp_column,time_column,direction_column,timestamp_format,created_by)
            VALUES ($name,$format,$source,$delimiter,$headers,$user,$stamp,$time,$direction,$pattern,$actor)
            RETURNING id
            """;
        const string update = """
            UPDATE import_profiles SET name=$name,format=$format,sheet_or_table=$source,
                delimiter=$delimiter,header_rows=$headers,user_id_column=$user,timestamp_column=$stamp,
                time_column=$time,direction_column=$direction,timestamp_format=$pattern
            WHERE id=$id RETURNING id
            """;
        using var cmd = Command(p.Id == 0 ? insert : update,
            ("$name", p.Name), ("$format", p.Format), ("$source", p.Source), ("$delimiter", p.Delimiter),
            ("$headers", p.HeaderRows), ("$user", p.UserColumn), ("$stamp", p.StampColumn),
            ("$time", p.TimeColumn), ("$direction", p.DirectionColumn), ("$pattern", p.TimestampFormat));
        if (p.Id == 0) cmd.Parameters.AddWithValue("$actor", actor);
        else cmd.Parameters.AddWithValue("$id", p.Id);
        return cmd.ExecuteScalar() is long id ? id : throw new InvalidOperationException("Profile no longer exists.");
    }

    public Dictionary<string, ImportEmployee> ImportEmployees()
    {
        using var cmd = Command("SELECT biometric_user_id,id,full_name,is_active FROM employees");
        using var r = cmd.ExecuteReader();
        var map = new Dictionary<string, ImportEmployee>(StringComparer.Ordinal);
        while (r.Read()) map.Add(r.GetString(0), new(r.GetInt64(1), r.GetString(2), r.GetBoolean(3)));
        return map;
    }

    public long BeginBatch(string fileName, string format, long? profileId, long actor) =>
        Number("""
            INSERT INTO import_batches(file_name,format,profile_id,imported_by)
            VALUES ($file,$format,$profile,$actor) RETURNING id
            """, ("$file", fileName), ("$format", format), ("$profile", profileId), ("$actor", actor));

    public void FinishBatch(long id, int duplicates) =>
        Execute("UPDATE import_batches SET duplicate_count=$count WHERE id=$id", ("$id", id), ("$count", duplicates));

    // Reuse the indexed lookup and insert statements for every punch in the file.
    public PunchCommands Punches() => new(this);

    internal sealed class PunchCommands : IDisposable
    {
        private readonly SqliteCommand lookup, insert, reject;

        public PunchCommands(OfficeStore store)
        {
            lookup = store.Command("""
                SELECT 1 FROM raw_punches WHERE biometric_user_id=$bio AND punched_at=$stamp
                """);
            insert = store.Command("""
                INSERT INTO raw_punches(batch_id,source_row,employee_id,biometric_user_id,punched_at,direction)
                VALUES ($batch,$row,$employee,$bio,$stamp,$direction)
                ON CONFLICT(biometric_user_id,punched_at) DO NOTHING
                """);
            reject = store.Command("""
                INSERT INTO import_rejections(batch_id,source_row,error_code) VALUES ($batch,$row,$code)
                """);
            foreach (var command in new[] { lookup, insert })
            {
                command.Parameters.Add("$bio", SqliteType.Text);
                command.Parameters.Add("$stamp", SqliteType.Text);
            }
            foreach (var command in new[] { insert, reject })
            {
                command.Parameters.Add("$batch", SqliteType.Integer);
                command.Parameters.Add("$row", SqliteType.Integer);
            }
            insert.Parameters.Add("$employee", SqliteType.Integer);
            insert.Parameters.Add("$direction", SqliteType.Text);
            reject.Parameters.Add("$code", SqliteType.Text);
        }

        private static string LocalTime(DateTime value) => value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

        public bool Exists(string bio, DateTime stamp)
        {
            lookup.Parameters["$bio"].Value = bio;
            lookup.Parameters["$stamp"].Value = LocalTime(stamp);
            return lookup.ExecuteScalar() != null;
        }

        public bool Insert(long batch, int row, long employee, string bio, DateTime stamp, string direction)
        {
            insert.Parameters["$batch"].Value = batch;
            insert.Parameters["$row"].Value = row;
            insert.Parameters["$employee"].Value = employee;
            insert.Parameters["$bio"].Value = bio;
            insert.Parameters["$stamp"].Value = LocalTime(stamp);
            insert.Parameters["$direction"].Value = direction;
            return insert.ExecuteNonQuery() == 1;
        }

        public void Reject(long batch, int row, string code)
        {
            reject.Parameters["$batch"].Value = batch;
            reject.Parameters["$row"].Value = row;
            reject.Parameters["$code"].Value = code;
            reject.ExecuteNonQuery();
        }

        public void Dispose()
        {
            lookup.Dispose();
            insert.Dispose();
            reject.Dispose();
        }
    }

    public List<ImportBatch> ImportHistory()
    {
        using var cmd = Command("""
            SELECT b.id,b.file_name,b.format,b.imported_utc,u.username,
                (SELECT count(*) FROM raw_punches p WHERE p.batch_id=b.id),
                b.duplicate_count,(SELECT count(*) FROM import_rejections r WHERE r.batch_id=b.id)
            FROM import_batches b JOIN users u ON u.id=b.imported_by ORDER BY b.id DESC
            """);
        using var r = cmd.ExecuteReader();
        var batches = new List<ImportBatch>();
        while (r.Read())
            batches.Add(new(r.GetInt64(0), r.GetString(1), r.GetString(2),
                DateTime.SpecifyKind(r.GetDateTime(3), DateTimeKind.Utc), r.GetString(4),
                r.GetInt64(5), r.GetInt64(6), r.GetInt64(7)));
        return batches;
    }

    public List<RecordedPunch> BatchPunches(long batchId)
    {
        using var cmd = Command("""
            SELECT source_row,biometric_user_id,punched_at,direction FROM raw_punches
            WHERE batch_id=$id ORDER BY source_row
            """, ("$id", batchId));
        using var r = cmd.ExecuteReader();
        var list = new List<RecordedPunch>();
        while (r.Read()) list.Add(new(r.GetInt32(0), r.GetString(1), r.GetDateTime(2), r.GetString(3)));
        return list;
    }

    public List<Rejection> Rejections(long batchId)
    {
        using var cmd = Command("""
            SELECT source_row,error_code FROM import_rejections WHERE batch_id=$id ORDER BY source_row
            """, ("$id", batchId));
        using var r = cmd.ExecuteReader();
        var list = new List<Rejection>();
        while (r.Read()) list.Add(new(r.GetInt32(0), r.GetString(1)));
        return list;
    }
}
