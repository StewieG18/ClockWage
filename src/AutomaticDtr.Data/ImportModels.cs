namespace AutomaticDtr.Models;

// Bind named fields by header, falling back to a one-based position for headerless logs.
public sealed record ImportProfile(long Id, string Name, string Format, string? Source, string? Delimiter,
    int HeaderRows, string UserColumn, string StampColumn, string? TimeColumn,
    string? DirectionColumn, string? TimestampFormat);

public sealed record ImportBatch(long Id, string FileName, string Format, DateTime ImportedUtc,
    string Username, long Imported, long Duplicates, long Rejected);

public sealed record Rejection(int Row, string Code);
public sealed record RecordedPunch(int Row, string BiometricId, DateTime LocalTime, string Direction);
internal sealed record ImportEmployee(long Id, string Name, bool Active);
