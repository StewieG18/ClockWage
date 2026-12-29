using AutomaticDtr.Models;

namespace AutomaticDtr.Services.Imports;

public static class MappingProfiles
{
    public static bool Matches(this ImportProfile profile, AttendanceFile file, ColumnMapping mapping) =>
        profile == Create(file, mapping, profile.Name, profile.Id);

    public static ColumnMapping Resolve(this ImportProfile profile, AttendanceFile file)
    {
        int Index(string key) => file.Columns.FirstOrDefault(c => c.Key == key)?.Index
            ?? throw new InvalidDataException("A saved column is missing. Choose Auto-detect and review the mapping.");
        var map = new ColumnMapping(Index(profile.UserColumn), Index(profile.StampColumn),
            profile.TimeColumn == null ? null : Index(profile.TimeColumn),
            profile.DirectionColumn == null ? null : Index(profile.DirectionColumn), profile.TimestampFormat);
        if (profile != Create(file, map, profile.Name, profile.Id))
            throw new InvalidDataException("This profile uses a different file layout. Choose Auto-detect.");
        return map;
    }

    internal static ImportProfile Create(AttendanceFile file, ColumnMapping map, string name, long id)
    {
        var indexes = new int?[] { map.User, map.Timestamp, map.Time, map.Direction }.Where(c => c.HasValue).ToList();
        if (indexes.Distinct().Count() != indexes.Count)
            throw new ArgumentException("Choose a different column for each field.");
        string Key(int index) => file.Columns.FirstOrDefault(c => c.Index == index)?.Key
            ?? throw new ArgumentException("Choose a biometric ID column and a timestamp or date column.");
        PunchParser.ValidatePattern(map.TimestampFormat);
        return new(id, name, file.Format, file.Source, file.Delimiter, file.HeaderRows,
            Key(map.User), Key(map.Timestamp), map.Time == null ? null : Key(map.Time.Value),
            map.Direction == null ? null : Key(map.Direction.Value),
            string.IsNullOrWhiteSpace(map.TimestampFormat) ? null : map.TimestampFormat);
    }
}
