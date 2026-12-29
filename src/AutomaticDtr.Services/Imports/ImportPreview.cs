using AutomaticDtr.Models;

namespace AutomaticDtr.Services.Imports;

public enum PunchStatus { Ready, Duplicate, Rejected, Imported }

public sealed record PunchLine(int Row, PunchStatus Status, string? BiometricId, string? Employee,
    DateTime? LocalTime, string? Direction, string? Code, long? EmployeeId)
{
    public string Detail => Explain(Code);

    public static string Explain(string? code) => code switch
    {
        "Malformed" => "Invalid quoting or damaged row.",
        "MissingId" => "Missing biometric user ID.",
        "UnknownId" => "Biometric user ID not registered.",
        "Inactive" => "Employee is inactive.",
        "MissingTime" => "Missing date or clock time.",
        "InvalidTime" => "Check the date, time and format.",
        "AmbiguousDate" => "Choose a day-first or month-first format.",
        "InFile" => "Repeated in this export.",
        "InDatabase" => "Already recorded.",
        _ => code ?? ""
    };
}

public sealed class ImportPreview
{
    internal OfficeSession Owner { get; }
    internal ImportProfile? Profile { get; }
    public string FileName { get; }
    public string Format { get; }
    public IReadOnlyList<PunchLine> Lines { get; }
    public int Ready { get; }
    public int Duplicates { get; }
    public int Rejected { get; }

    internal ImportPreview(OfficeSession owner, AttendanceFile file, ImportProfile? profile, List<PunchLine> lines)
    {
        Owner = owner;
        Profile = profile;
        FileName = file.FileName;
        Format = file.Format;
        Lines = lines.AsReadOnly();
        Ready = lines.Count(x => x.Status == PunchStatus.Ready);
        Duplicates = lines.Count(x => x.Status == PunchStatus.Duplicate);
        Rejected = lines.Count(x => x.Status == PunchStatus.Rejected);
    }
}

public sealed record ImportResult(long BatchId, int Imported, int Duplicates, int Rejected,
    IReadOnlyList<PunchLine> Lines);
