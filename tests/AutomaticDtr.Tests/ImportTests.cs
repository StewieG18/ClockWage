using AutomaticDtr.Models;
using AutomaticDtr.Services;
using AutomaticDtr.Services.Imports;
using Xunit;

namespace AutomaticDtr.Tests;

public sealed class ImportTests : IDisposable
{
    private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory("DtrImport-");
    private readonly OfficeSession admin;
    private readonly OfficeSession hr;
    private readonly long employee;
    private readonly EmployeeEdit edit;
    private readonly DatabaseService db;

    public ImportTests()
    {
        db = new DatabaseService(Path.Combine(directory.FullName, "test.db"));
        db.Initialize();
        var access = new AccessService(db);
        access.CreateFirstAdmin("Admin", "Admin1!");
        admin = access.SignIn("Admin", "Admin1!");
        admin.CreateAccount("Staff", "Staff1!", UserRole.HR);
        hr = access.SignIn("Staff", "Staff1!");
        long shift = hr.CreateShift("Day", new(8, 0), new(17, 0), 0, []);
        edit = new EmployeeEdit("E-0001", "0041", "Sample employee", true,
            new Assignment(new(2025, 1, 1), "Office", "Clerk", shift, 7));
        employee = hr.SaveEmployee(null, edit);
    }

    public void Dispose()
    {
        hr.Dispose();
        admin.Dispose();
        directory.Delete(true);
    }

    internal static string Sample(string extension) =>
        Path.Combine(AppContext.BaseDirectory, "samples", $"attendance.{extension}");

    private AttendanceFile ReadText(string content, string name = "test.csv", SourceOptions? options = null)
    {
        string path = Path.Combine(directory.FullName, name);
        File.WriteAllText(path, content);
        return AttendanceFile.Open(path, options);
    }

    [Fact]
    public void MappingProfileResolvesReorderedHeadersAndAmbiguousDates()
    {
        var file = ReadText("Report\nPIN;Date;Time;CheckType\n0041;03/04/2026;01:30:00 PM;O\n");
        Assert.Equal(2, file.HeaderRows);
        Assert.Equal(";", file.Delimiter);
        Assert.Equal("AmbiguousDate", Assert.Single(hr.PreviewImport(file, file.Suggested).Lines).Code);
        var map = file.Suggested with { TimestampFormat = "dd/MM/yyyy hh:mm:ss tt" };
        var profile = hr.SaveImportProfile("Device A", file, map);
        Assert.Equal(profile, Assert.Single(admin.ImportProfiles()));
        var reordered = ReadText("Report\nTime;CheckType;Date;PIN\n01:30:00 PM;O;03/04/2026;0041\n");
        var preview = hr.PreviewImport(reordered, profile.Resolve(reordered), profile.Id);
        var line = Assert.Single(preview.Lines);
        Assert.Equal(new DateTime(2026, 4, 3, 13, 30, 0), line.LocalTime);
        Assert.Equal(3, line.Row);
        Assert.Equal("Out", line.Direction);
        Assert.Throws<ArgumentException>(() => hr.SaveImportProfile("device a", file, map));
        Assert.Throws<InvalidDataException>(() => profile.Resolve(ReadText("PIN,Date\n0041,2026-01-10\n")));
        hr.SaveImportProfile("Device A", file, file.Suggested, profile.Id);
        Assert.Throws<InvalidOperationException>(() => hr.CommitImport(preview));
        Assert.Empty(hr.ImportHistory());
    }

    [Fact]
    public void HeaderlessPositionalMappingSurvivesReloadAndHandlesOvernightPunches()
    {
        const string text = "terminal  0041  2026-01-10 22:00\nterminal 0041 2026-01-11 06:00";
        var file = ReadText(text, "reader.dat");
        var map = new ColumnMapping(1, 2, 3);
        var saved = admin.SaveImportProfile("Clock", file, map);
        var opened = AttendanceFile.Open(Path.Combine(directory.FullName, "reader.dat"),
            new(saved.Source, saved.Delimiter, saved.HeaderRows));
        Assert.Equal(map, saved.Resolve(opened));
        var preview = hr.PreviewImport(opened, map, saved.Id);
        Assert.Equal(2, preview.Ready);
        var result = hr.CommitImport(preview);
        var rows = admin.ImportedPunches(result.BatchId);
        Assert.Equal(TimeSpan.FromHours(8), rows[1].LocalTime - rows[0].LocalTime);
        Assert.All(rows, p => Assert.Equal("Unknown", p.Direction));
    }

    [Fact]
    public void QuoteHandlingRejectionReasonsAndSensitiveFieldExclusion()
    {
        var file = ReadText("User ID,Timestamp,Direction,Note,FPTemplate\n" +
            "0041,2026-01-15 08:00,IN,\"two, words\",hidden\n" +
            "0002,2026-01-15 08:01,IN,x,hidden\n" +
            "0041,2026-02-30 16:00,OUT,x,hidden\n" +
            "0041,2026-01-15,OUT,x,hidden\n" +
            "0041,,OUT,x,hidden\n" +
            "0041,2026-01-15 09:00,OUT,\"broken\"extra,hidden\n");
        Assert.DoesNotContain(file.Columns, col => col.Index == 4);
        Assert.Throws<ArgumentException>(() => hr.PreviewImport(file, new(4, 1)));
        var overrideFile = AttendanceFile.Open(Path.Combine(directory.FullName, "test.csv"), new(HeaderRows: 0));
        Assert.DoesNotContain(overrideFile.Columns, col => col.Index == 4);
        Assert.Throws<ArgumentException>(() => hr.PreviewImport(overrideFile, new(4, 1)));
        Assert.Throws<ArgumentException>(() => hr.PreviewImport(file, new(0, 0)));
        var preview = hr.PreviewImport(file, file.Suggested);
        Assert.Equal(1, preview.Ready);
        var result = hr.CommitImport(preview);
        Assert.Equal(new[] { "UnknownId", "InvalidTime", "InvalidTime", "MissingTime", "Malformed" },
            admin.ImportRejections(result.BatchId).Select(r => r.Code));
        Assert.Throws<InvalidDataException>(() => ReadText("0041\0\0\u0001test", "binary.dat"));
        Assert.Throws<InvalidDataException>(() => ReadText("0041,2026-01-01 12:00", "template.dat"));
    }

    [Fact]
    public void SheetChoiceAndContentDetectionWorkWithoutTrustingTheExtension()
    {
        var renamed = Path.Combine(directory.FullName, "book.dat");
        File.Copy(Sample("xlsx"), renamed);
        var file = AttendanceFile.Open(renamed, new("SecondShift"));
        Assert.Equal(2, file.Sources.Count);
        Assert.Equal("XLSX", file.Format);
        Assert.Equal("SecondShift", file.Source);
        Assert.Equal(new DateTime(2026, 1, 16, 22, 0, 0), Assert.Single(hr.PreviewImport(file, file.Suggested).Lines).LocalTime);
        Assert.Throws<InvalidDataException>(() => AttendanceFile.Open(renamed, new("Missing")));
    }

    [Fact]
    public async Task CommitRejectsOtherSessionsAndRechecksConcurrentInserts()
    {
        var file = AttendanceFile.Open(Sample("csv"));
        var other = AttendanceFile.Open(Sample("txt"));
        var preview = hr.PreviewImport(file, file.Suggested);
        Assert.Throws<UnauthorizedAccessException>(() => admin.CommitImport(preview));
        admin.CommitImport(admin.PreviewImport(other, other.Suggested));
        var result = hr.CommitImport(preview);
        Assert.Equal(0, result.Imported);
        Assert.Equal(3, result.Duplicates);
        Assert.Equal(2, result.Rejected);
        await db.VerifyAsync();
    }

    [Fact]
    public void CancellationAndEmployeeChangesRollBackTheWholeBatch()
    {
        Assert.Throws<OperationCanceledException>(() => AttendanceFile.Open(Sample("csv"),
            new(Cancellation: new CancellationToken(true))));
        admin.SaveEmployee(null, edit with { EmployeeNo = "E-02", BiometricId = "0022" });
        var file = ReadText("User ID,Timestamp\n0022,2026-01-15 08:00\n0041,2026-01-15 09:00");
        var preview = hr.PreviewImport(file, file.Suggested);
        Assert.Throws<OperationCanceledException>(() => hr.CommitImport(preview, new CancellationToken(true)));
        admin.SaveEmployee(employee, edit with { Active = false });
        Assert.Throws<InvalidOperationException>(() => hr.CommitImport(preview));
        Assert.Empty(hr.ImportHistory());
        var next = hr.PreviewImport(file, file.Suggested);
        Assert.Equal(1, next.Ready);
        Assert.Equal("Inactive", next.Lines[1].Code);
    }

    [Theory]
    [InlineData("dat")]
    [InlineData("txt")]
    [InlineData("csv")]
    [InlineData("xls")]
    [InlineData("xlsx")]
    [InlineData("mdb")]
    public void ReadsSampleFromEachFormatAndSkipsReimports(string extension)
    {
        var source = AttendanceFile.Open(Sample(extension));
        Assert.Equal(extension.ToUpperInvariant(), source.Format);
        if (extension == "mdb") Assert.Equal("CHECKINOUT", Assert.Single(source.Sources));
        var preview = hr.PreviewImport(source, source.Suggested);
        Assert.Empty(hr.ImportHistory());
        Assert.True(preview.Ready == 2, string.Join(", ", preview.Lines.Select(x => $"{x.Row} {x.Status} {x.Detail}")));
        Assert.Equal("0041", preview.Lines[0].BiometricId);
        Assert.Equal("In", preview.Lines[0].Direction);
        Assert.Equal("Out", preview.Lines[1].Direction);
        Assert.Equal(new DateTime(2026, 1, 15, 8, 0, 0), preview.Lines[0].LocalTime);
        Assert.Equal(new DateTime(2026, 1, 15, 17, 0, 0), preview.Lines[1].LocalTime);
        var result = hr.CommitImport(preview);
        Assert.Equal(2, result.Imported);
        var batch = Assert.Single(admin.ImportHistory());
        Assert.Equal("Staff", batch.Username);
        Assert.Equal(2, batch.Imported);
        Assert.Equal(extension == "csv" ? 1 : 0, batch.Duplicates);
        Assert.Equal(extension == "csv" ? 2 : 0, batch.Rejected);
        Assert.Equal(batch.Rejected, hr.ImportRejections(batch.Id).Count);
        var repeat = admin.PreviewImport(source, source.Suggested);
        Assert.Equal(0, repeat.Ready);
        Assert.Equal(2 + result.Duplicates, repeat.Duplicates);
        Assert.Equal(0, admin.CommitImport(repeat).Imported);
        Assert.Equal(2, admin.ImportHistory().Sum(b => b.Imported));
    }
}
