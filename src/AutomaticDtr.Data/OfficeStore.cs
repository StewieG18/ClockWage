using System.Runtime.CompilerServices;
using AutomaticDtr.Models;
using Microsoft.Data.Sqlite;

[assembly: InternalsVisibleTo("AutomaticDtr.Services")]

namespace AutomaticDtr.Data;

internal sealed record LoginRecord(Account Account, string PasswordHash);

// A service operation uses a single snapshot. A write reserves the writer lock
// before checking permissions so authorization and audit cannot race the edit.
internal sealed partial class OfficeStore : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly SqliteTransaction transaction;

    public OfficeStore(DtrDatabase database, bool write = false)
    {
        connection = database.OpenConnection();
        try { transaction = connection.BeginTransaction(deferred: !write); }
        catch { connection.Dispose(); throw; }
    }

    public void Commit() => transaction.Commit();

    public void Dispose()
    {
        transaction.Dispose();
        connection.Dispose();
    }

    private SqliteCommand Command(string statement, params (string Name, object? Value)[] values)
    {
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = statement;
        foreach (var (name, value) in values)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return command;
    }

    private long Number(string sql, params (string, object?)[] values)
    {
        using var command = Command(sql, values);
        return (long)command.ExecuteScalar()!;
    }

    private void Execute(string sql, params (string, object?)[] values)
    {
        using var command = Command(sql, values);
        command.ExecuteNonQuery();
    }

    public void Audit(long? actorId, string action, string entity, long? key, string summary) =>
        Execute("""
            INSERT INTO audit_log(actor_id,action,entity_type,entity_key,summary)
            VALUES ($actor,$action,$entity,$key,$summary)
            """, ("$actor", actorId), ("$action", action), ("$entity", entity),
            ("$key", key), ("$summary", summary));

    public bool HasAccounts() => Number("SELECT EXISTS(SELECT 1 FROM users)") == 1;

    private static Account ReadAccount(SqliteDataReader reader) => new(reader.GetInt64(0),
        reader.GetString(1), Enum.Parse<UserRole>(reader.GetString(2)), reader.GetBoolean(3));

    public LoginRecord? FindLogin(string username)
    {
        using var cmd = Command("""
            SELECT id,username,role,is_active,password_hash FROM users WHERE username=$name
            """, ("$name", username));
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? new LoginRecord(ReadAccount(reader), reader.GetString(4)) : null;
    }

    public IReadOnlyList<Account> Accounts()
    {
        using var cmd = Command("SELECT id,username,role,is_active FROM users ORDER BY username");
        using var reader = cmd.ExecuteReader();
        var results = new List<Account>();
        while (reader.Read()) results.Add(ReadAccount(reader));
        return results;
    }

    public Account InsertAccount(string name, UserRole role, string hash)
    {
        if (FindLogin(name) != null)
            throw new ArgumentException("This username is already in use.");
        var id = Number("""
            INSERT INTO users(username,role,password_hash) VALUES ($name,$role,$hash) RETURNING id
            """, ("$name", name), ("$role", role.ToString()), ("$hash", hash));
        return new Account(id, name, role, true);
    }

    public void UpdatePassword(long id, string hash) =>
        Execute("UPDATE users SET password_hash=$hash WHERE id=$id", ("$hash", hash), ("$id", id));

    public void SetAccountActive(long id, bool active) =>
        Execute("UPDATE users SET is_active=$active WHERE id=$id", ("$active", active), ("$id", id));
}
