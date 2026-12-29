using AutomaticDtr.Data;
using AutomaticDtr.Models;
using AutomaticDtr.Services.Imports;

namespace AutomaticDtr.Services;

public sealed partial class OfficeSession
{
    public IReadOnlyList<ImportProfile> ImportProfiles()
    {
        using var store = Open();
        return store.Profiles();
    }

    public ImportProfile SaveImportProfile(string name, AttendanceFile file, ColumnMapping mapping, long id = 0)
    {
        name = Required(name, "a profile name");
        if (name.Length > 80) throw new ArgumentException("Use up to 80 characters for the profile name.");
        var profile = MappingProfiles.Create(file, mapping, name, id);
        using var store = Open(write: true);
        if (store.Profiles().Any(p => p.Id != id && p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("This name is already used. Select the saved profile to update it.");
        var saved = store.SaveProfile(profile, User.Id);
        store.Audit(User.Id, id == 0 ? "Create" : "Update", "ImportProfile", saved, $"Saved {file.Format} mapping.");
        store.Commit();
        return profile with { Id = saved };
    }

    public ImportPreview PreviewImport(AttendanceFile file, ColumnMapping mapping, long? profileId = null,
        CancellationToken cancel = default)
    {
        using var store = Open();
        var profile = profileId is long id
            ? store.Profiles().SingleOrDefault(p => p.Id == id)
                ?? throw new InvalidOperationException("The mapping profile no longer exists.")
            : null;
        var definition = MappingProfiles.Create(file, mapping, profile?.Name ?? "", profile?.Id ?? 0);
        if (profile != null && profile != definition)
            throw new InvalidOperationException("Profile changed. Reload the mapping before previewing.");
        if (file.Rows.Count == 0) throw new InvalidDataException("No attendance rows. Check the sheet and header count.");

        var employees = store.ImportEmployees();
        using var punches = store.Punches();
        var seen = new HashSet<(string Id, DateTime Time)>();
        var lines = new List<PunchLine>(file.Rows.Count);
        foreach (var row in file.Rows)
        {
            cancel.ThrowIfCancellationRequested();
            string bio = row.At(mapping.User);
            employees.TryGetValue(bio, out var employee);
            string? reason = row.Malformed ? "Malformed" : bio.Length == 0 ? "MissingId"
                : employee == null ? "UnknownId" : !employee.Active ? "Inactive" : null;
            DateTime stamp = default;
            reason ??= PunchParser.ParseStamp(row.At(mapping.Timestamp),
                mapping.Time is int time ? row.At(time) : null, mapping.TimestampFormat,
                file.Format is "XLS" or "XLSX", out stamp);
            if (reason != null)
            {
                // No rejected source field is persisted. Show only recognized IDs
                // or a short numeric device identifier to help match employees.
                var safeId = employee != null || bio.Length <= 16 && bio.All(char.IsAsciiDigit) ? bio : null;
                lines.Add(new(row.Number, PunchStatus.Rejected, safeId, employee?.Name, null, null, reason, employee?.Id));
                continue;
            }
            string direction = mapping.Direction is int d ? PunchParser.Direction(row.At(d)) : "Unknown";
            string? duplicate = !seen.Add((bio, stamp)) ? "InFile" : punches.Exists(bio, stamp) ? "InDatabase" : null;
            lines.Add(new(row.Number, duplicate == null ? PunchStatus.Ready : PunchStatus.Duplicate,
                bio, employee!.Name, stamp, direction, duplicate, employee.Id));
        }
        return new(this, file, profile, lines);
    }

    public ImportResult CommitImport(ImportPreview preview, CancellationToken cancel = default)
    {
        if (!ReferenceEquals(preview.Owner, this))
            throw new UnauthorizedAccessException("Preview the file in the current session.");
        using var store = Open(write: true);
        if (preview.Profile != null && !store.Profiles().Contains(preview.Profile))
            throw new InvalidOperationException("The saved mapping changed. Preview the file again.");
        var employees = store.ImportEmployees();
        var batch = store.BeginBatch(preview.FileName, preview.Format, preview.Profile?.Id, User.Id);
        using var punches = store.Punches();
        int imported = 0, duplicates = 0;
        var results = new List<PunchLine>(preview.Lines.Count);
        foreach (var line in preview.Lines)
        {
            cancel.ThrowIfCancellationRequested();
            if (line.Status == PunchStatus.Rejected)
            {
                punches.Reject(batch, line.Row, line.Code!);
                results.Add(line);
            }
            else if (line.Status == PunchStatus.Duplicate)
            {
                duplicates++;
                results.Add(line);
            }
            else
            {
                string bio = line.BiometricId!;
                if (!employees.TryGetValue(bio, out var employee) || !employee.Active || employee.Id != line.EmployeeId)
                    throw new InvalidOperationException("An employee changed. Nothing was imported. Preview the file again.");
                if (punches.Insert(batch, line.Row, employee.Id, bio, line.LocalTime!.Value, line.Direction!))
                {
                    imported++;
                    results.Add(line with { Status = PunchStatus.Imported });
                }
                else
                {
                    // Another operator may have imported the same punch after preview.
                    duplicates++;
                    results.Add(line with { Status = PunchStatus.Duplicate, Code = "InDatabase" });
                }
            }
        }
        store.FinishBatch(batch, duplicates);
        store.Audit(User.Id, "Import", "ImportBatch", batch,
            $"{preview.Format}. Imported {imported}, duplicates {duplicates}, rejected {preview.Rejected}.");
        cancel.ThrowIfCancellationRequested();
        store.Commit();
        return new(batch, imported, duplicates, preview.Rejected, results.AsReadOnly());
    }

    public IReadOnlyList<ImportBatch> ImportHistory()
    {
        using var store = Open();
        return store.ImportHistory();
    }

    public IReadOnlyList<RecordedPunch> ImportedPunches(long batchId)
    {
        using var store = Open();
        return store.BatchPunches(batchId);
    }

    public IReadOnlyList<Rejection> ImportRejections(long batchId)
    {
        using var store = Open();
        return store.Rejections(batchId);
    }
}
