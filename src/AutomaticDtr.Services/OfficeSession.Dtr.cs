using AutomaticDtr.Data;
using AutomaticDtr.Models;

namespace AutomaticDtr.Services;

public sealed class DtrSheet
{
    internal DtrSheet(long employeeId, DateOnly from, DateOnly through, IReadOnlyList<DtrDay> days)
    {
        EmployeeId = employeeId;
        From = from;
        Through = through;
        Days = days;
    }

    public long EmployeeId { get; }
    public DateOnly From { get; }
    public DateOnly Through { get; }
    public IReadOnlyList<DtrDay> Days { get; }
}

public sealed partial class OfficeSession
{
    public DtrSheet PreviewDtr(long employeeId, DateOnly from, DateOnly through)
    {
        using var store = Open();
        return ReadDtr(store, employeeId, from, through);
    }

    private static DtrSheet ReadDtr(OfficeStore store, long id, DateOnly from, DateOnly through)
    {
        if (from > through) throw new ArgumentException("The start date must be on or before the end date.");
        // Leave room for adjacent shifts and the overnight punch lookup.
        if (from == DateOnly.MinValue || through > DateOnly.MaxValue.AddDays(-3))
            throw new ArgumentException("Choose dates between 2 January 0001 and 28 December 9999.");
        if (through.DayNumber - from.DayNumber >= 366)
            throw new ArgumentException("Choose up to 366 days at a time.");
        var inputs = store.DtrInputs(id, from, through);
        return new DtrSheet(id, from, through, DtrCalculator.Calculate(id, from, through, inputs,
            DateTime.SpecifyKind(DateTime.UtcNow.AddHours(8), DateTimeKind.Unspecified)));
    }

    private const string StaleDtr = "Attendance or the schedule changed. Refresh the DTR and review it again.";

    public int GenerateDtr(DtrSheet preview)
    {
        using var store = Open(write: true);
        var current = ReadDtr(store, preview.EmployeeId, preview.From, preview.Through);
        if (current.Days.Count != preview.Days.Count ||
            current.Days.Where((day, i) => !day.SameInputs(preview.Days[i])).Any())
            throw new InvalidOperationException(StaleDtr);
        int written = 0;
        foreach (var day in current.Days.Where(d => d.NeedsSave))
        {
            store.WriteDtr(day.Record);
            written++;
        }
        if (written > 0) store.Audit(User.Id, "Generate", "Dtr", preview.EmployeeId,
            $"{preview.From:yyyy-MM-dd} to {preview.Through:yyyy-MM-dd} | {written} daily records saved.");
        store.Commit();
        return written;
    }

    public void CorrectDtr(DtrDay preview, DtrAction action, string reason, DateTime? timeIn = null, DateTime? timeOut = null)
    {
        reason = Required(reason, "reason for this change");
        if (reason.Length > 500 || reason.Any(char.IsControl))
            throw new ArgumentException("Use one line of up to 500 characters for the reason.");
        if (!Enum.IsDefined(action)) throw new ArgumentException("Choose a correction type.");
        var id = preview.Record.EmployeeId;
        var date = preview.Record.Date;
        using var store = Open(write: true);
        DtrDay Reload() => ReadDtr(store, id, date, date).Days.SingleOrDefault()
            ?? throw new InvalidOperationException(StaleDtr);
        var day = Reload();
        if (day.Locked) throw new InvalidOperationException("This DTR is finalized and cannot be changed.");
        if (day.Future) throw new InvalidOperationException("Future attendance is read-only until the work date.");
        if (!day.SameInputs(preview)) throw new InvalidOperationException(StaleDtr);
        if (action == DtrAction.ReplaceTimes)
        {
            if (timeIn == null || timeOut == null || timeOut <= timeIn)
                throw new ArgumentException("Enter both times. Time out must be after time in. Check the date for overnight work.");
            if (timeIn.Value.Ticks % TimeSpan.TicksPerSecond != 0 || timeOut.Value.Ticks % TimeSpan.TicksPerSecond != 0)
                throw new ArgumentException("Enter times to the nearest second.");
            if (timeIn < day.WindowStart || timeOut > day.WindowEnd || timeOut - timeIn > TimeSpan.FromDays(1))
                throw new ArgumentException($"Use a span of up to 24 hours within {day.WindowStart:dd MMM HH:mm} – {day.WindowEnd:dd MMM HH:mm}.");
            if (timeOut > DateTime.UtcNow.AddHours(8))
                throw new ArgumentException("Time out cannot be in the future.");
        }
        else if (timeIn != null || timeOut != null)
            throw new ArgumentException("Only a time replacement can have time in and time out.");

        long key = store.AppendCorrection(id, date, action, timeIn, timeOut, reason, User.Id);
        store.Audit(User.Id, action.ToString(), "DtrCorrection", key, $"Employee {id} | {date:yyyy-MM-dd} | {reason}");
        var revised = Reload();
        if (revised.Record.Status == "Pending") store.ClearPendingDtr(id, date);
        else store.WriteDtr(revised.Record);
        store.Commit();
    }
}
