using AutomaticDtr.Data;

namespace AutomaticDtr.Services;

public sealed partial class OfficeSession
{
    public IReadOnlyList<AuditEntry> Activity(DateOnly from, DateOnly through)
    {
        using var store = Open(admin: true);
        if (from > through || from == DateOnly.MinValue || through == DateOnly.MaxValue)
            throw new ArgumentException("Select a valid date range.");
        return store.Activity(from.ToDateTime(TimeOnly.MinValue).AddHours(-8), through.ToDateTime(TimeOnly.MinValue).AddHours(16));
    }

    public void BackupDatabase(string path)
    {
        using (var read = Open(admin: true)) read.BackupTo(Path.GetFullPath(path));
        using var audit = Open(write: true, admin: true);
        audit.Audit(User.Id, "Backup", "Database", null, "Created a verified SQLite backup.");
        audit.Commit();
    }

    public string RestoreDatabase(string path)
    {
        RequireAdmin();
        var actor = Login;
        string recovery = database.RestoreCopy(path, actor);
        login = null;
        // The restoring account might not exist in the restored user table.
        try
        {
            using var audit = new OfficeStore(database, write: true);
            audit.Audit(null, "Restore", "Database", null, $"Restored by {actor.Account.Username}. Recovery file {Path.GetFileName(recovery)}");
            audit.Commit();
        }
        catch (Exception error)
        {
            throw new InvalidOperationException($"Restored, but the audit entry failed. Recovery file {recovery}", error);
        }
        return recovery;
    }
}
