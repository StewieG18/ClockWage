namespace AutomaticDtr.Models;

public enum DtrAction { ReplaceTimes, NoPunches, PaidLeave, UnpaidLeave, RestoreOriginal }

public sealed record DtrPunch(long Id, DateTime At, string Direction, long Batch, int SourceRow);
public sealed record DtrCorrection(long Id, DateOnly Date, DateTime? TimeIn, DateTime? TimeOut,
    bool UseOriginal, string Reason, string Author, DateTime RecordedUtc, DtrAction Action);

public sealed record DtrRecord(long EmployeeId, DateOnly Date, long? CorrectionId,
    long? WageId, long RulesId, CalendarDayType DayType, bool RestDay, string Status,
    DateTime? TimeIn = null, DateTime? TimeOut = null, int Worked = 0, int Breaks = 0,
    int Late = 0, int Undertime = 0, int Overtime = 0, int Night = 0, int NightOvertime = 0);

internal sealed record DtrAssignment(DateOnly From, long DepartmentId, string Department, long ShiftId, int RestDay);
internal sealed record DtrRule(long Id, DateOnly From, int Standard, int? HalfDay, int NightStart, int NightEnd);
internal sealed record DtrInputs(
    List<DtrAssignment> Assignments, Dictionary<long, Shift> Shifts,
    List<(DateOnly From, long Id)> Wages, List<DtrRule> Rules, List<CalendarEntry> Calendar,
    List<DtrPunch> Punches, List<DtrCorrection> Corrections, Dictionary<DateOnly, bool> Leave,
    Dictionary<DateOnly, DtrRecord> Saved, List<(DateOnly Start, DateOnly End)> Locked);
