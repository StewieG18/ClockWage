using AutomaticDtr.Models;

namespace AutomaticDtr.Services;

public sealed record DtrDay(DtrRecord Record, string Department, Shift Shift, DateTime Start, DateTime End,
    DateTime WindowStart, DateTime WindowEnd, string? CalendarNote, IReadOnlyList<DtrPunch> Punches,
    IReadOnlyList<DtrCorrection> History, bool Locked, bool Saved, bool Future)
{
    public bool Corrected => History.FirstOrDefault() is { UseOriginal: false };
    public bool NeedsSave => !Future && !Locked && !Saved && Record.Status != "Pending";

    internal bool SameInputs(DtrDay other) =>
        Record == other.Record && Department == other.Department && Shift.Id == other.Shift.Id &&
        Start == other.Start && End == other.End && WindowStart == other.WindowStart && WindowEnd == other.WindowEnd &&
        Future == other.Future && Locked == other.Locked && Punches.SequenceEqual(other.Punches);
}

internal static class DtrCalculator
{
    private readonly record struct Interval(DateTime Start, DateTime End)
    {
        public TimeSpan Length => End - Start;
        public TimeSpan Overlap(DateTime from, DateTime to)
        {
            var a = from > Start ? from : Start;
            var b = to < End ? to : End;
            return b > a ? b - a : TimeSpan.Zero;
        }
    }

    public static IReadOnlyList<DtrDay> Calculate(long employee, DateOnly from, DateOnly through,
        DtrInputs inputs, DateTime now)
    {
        var days = new List<DtrDay>();
        if (inputs.Assignments.Count == 0) return days;
        var entries = inputs.Calendar.ToDictionary(e => (e.Date, e.DepartmentId));
        var history = inputs.Corrections.ToLookup(c => c.Date);
        var punchIndex = 0;

        DtrAssignment? Assigned(DateOnly date) => inputs.Assignments.FirstOrDefault(a => a.From <= date);
        Shift Schedule(DateOnly date) => inputs.Shifts[(Assigned(date) ?? inputs.Assignments[^1]).ShiftId];

        // Two neighboring work dates share a single cut. Use the full
        // shift even on holidays so a calendar edit cannot transfer raw punches.
        DateTime Boundary(DateOnly date)
        {
            var before = Schedule(date.AddDays(-1));
            var after = Schedule(date);
            var end = date.AddDays(-1).ToDateTime(before.Start) + (before.End - before.Start);
            var start = date.ToDateTime(after.Start);
            return end + (start - end) / 2;
        }

        // A departure at an exact shift handoff belongs to the ending shift.
        // Apply this to both edges, even when the caller requests just one date.
        static bool Before(DtrPunch punch, DateTime boundary) =>
            punch.At < boundary || punch.At == boundary && punch.Direction == "Out";

        for (var date = from; date <= through; date = date.AddDays(1))
        {
            var assignment = Assigned(date);
            if (assignment == null) continue;
            var shift = inputs.Shifts[assignment.ShiftId];
            var start = date.ToDateTime(shift.Start);
            var end = start + (shift.End - shift.Start);
            var window = new Interval(Boundary(date), Boundary(date.AddDays(1)));
            while (punchIndex < inputs.Punches.Count && Before(inputs.Punches[punchIndex], window.Start)) punchIndex++;
            var first = punchIndex;
            while (punchIndex < inputs.Punches.Count && Before(inputs.Punches[punchIndex], window.End)) punchIndex++;
            var punches = inputs.Punches.GetRange(first, punchIndex - first).AsReadOnly();
            var changes = history[date].ToArray();
            var correction = changes.FirstOrDefault();
            var entry = entries.GetValueOrDefault((date, assignment.DepartmentId)) ??
                        entries.GetValueOrDefault((date, null));
            var rule = inputs.Rules.First(r => r.From <= date);
            var saved = inputs.Saved.GetValueOrDefault(date);
            var locked = inputs.Locked.Any(p => p.Start <= date && date <= p.End);
            if (locked && saved == null) continue;
            var wage = inputs.Wages.FirstOrDefault(w => w.From <= date);
            var record = locked ? saved! : new DtrRecord(employee, date, correction?.Id,
                wage == default ? null : wage.Id, rule.Id, entry?.Type ?? CalendarDayType.Ordinary,
                assignment.RestDay == ((int)date.DayOfWeek + 6) % 7 + 1, "Absent");

            Interval Break(ShiftBreak b)
            {
                var begin = start + (b.Start - shift.Start);
                return new Interval(begin, begin + (b.End - b.Start));
            }
            var unpaid = shift.Breaks.Where(b => !b.Paid).Select(Break).ToArray();
            if (record.DayType == CalendarDayType.HalfDay)
            {
                var net = (int)(end - start).TotalMinutes - unpaid.Sum(b => (int)b.Length.TotalMinutes);
                int target = Math.Min(net, rule.HalfDay ?? (net + 1) / 2);
                end = start.AddMinutes(target);
                foreach (var pause in unpaid)
                    if (pause.Start < end) end += pause.Length;
            }

            bool future = date > DateOnly.FromDateTime(now);
            if (!locked && future)
                record = record with { Status = "Pending" };
            else if (!locked)
            {
                bool? leave = inputs.Leave.TryGetValue(date, out bool paid) ? paid : null;
                record = Compute(record, punches, correction, leave, start, end, shift.GraceMinutes,
                    unpaid, shift.Breaks.Where(b => b.Paid).Select(Break), rule, now);
            }
            days.Add(new DtrDay(record, assignment.Department, shift, start, end, window.Start, window.End,
                entry?.Description, punches, Array.AsReadOnly(changes), locked, record == saved, future));
        }
        return days.AsReadOnly();
    }

    private static DtrRecord Compute(DtrRecord record, IReadOnlyList<DtrPunch> punches, DtrCorrection? correction,
        bool? leave, DateTime start, DateTime end, int grace, Interval[] unpaid, IEnumerable<Interval> paid,
        DtrRule rule, DateTime now)
    {
        bool scheduled = !record.RestDay && record.DayType is
            CalendarDayType.Ordinary or CalendarDayType.HalfDay or CalendarDayType.DoublePay;
        var periods = new List<Interval>();
        DateTime? timeIn, timeOut;
        bool complete;
        if (correction is { UseOriginal: false })
        {
            timeIn = correction.TimeIn;
            timeOut = correction.TimeOut;
            complete = timeIn != null && timeOut != null;
            if (complete) periods.Add(new(timeIn!.Value, timeOut!.Value));
        }
        else complete = Pair(punches, periods, out timeIn, out timeOut);

        if (timeIn == null && timeOut == null && (punches.Count == 0 || correction is { UseOriginal: false }))
        {
            string status = leave.HasValue ? (leave.Value ? "Paid Leave" : "Unpaid Leave")
                : !scheduled ? "Off" : now < end && correction is not { UseOriginal: false } ? "Pending" : "Absent";
            return record with { Status = status };
        }
        if (!complete || leave != null)
            return record with { Status = "Incomplete", TimeIn = timeIn, TimeOut = timeOut };

        // Merge explicit gaps with scheduled breaks by subtracting only their
        // intersection with actual work. A scheduled paid break remains credited
        // even when the scanner recorded an exit and a return during the break.
        var arrival = periods[0].Start;
        var departure = periods[^1].End;
        var spans = new List<Interval>();
        foreach (var punch in periods.Concat(paid).OrderBy(p => p.Start))
        {
            var a = punch.Start < arrival ? arrival : punch.Start;
            var b = punch.End > departure ? departure : punch.End;
            if (b <= a) continue;
            if (spans.Count == 0 || a > spans[^1].End) spans.Add(new(a, b));
            else if (b > spans[^1].End) spans[^1] = new(spans[^1].Start, b);
        }

        TimeSpan work = default, night = default, nightOt = default;
        var standard = TimeSpan.FromMinutes(rule.Standard);
        void Credit(DateTime a, DateTime b)
        {
            if (b <= a) return;
            var otStart = work >= standard ? a : a + (standard - work);
            night += Night(a, b, rule);
            if (otStart < b) nightOt += Night(otStart, b, rule);
            work += b - a;
        }
        foreach (var span in spans)
        {
            var cursor = span.Start;
            foreach (var pause in unpaid)
            {
                if (pause.End <= cursor || pause.Start >= span.End) continue;
                Credit(cursor, pause.Start);
                cursor = pause.End;
            }
            Credit(cursor, span.End);
        }

        int Missed(DateTime a, DateTime b)
        {
            if (!scheduled || b <= a) return 0;
            var missed = b - a;
            foreach (var pause in unpaid) missed -= pause.Overlap(a, b);
            return (int)missed.TotalMinutes;
        }
        return record with
        {
            Status = "Present", TimeIn = arrival, TimeOut = departure,
            Worked = (int)work.TotalMinutes,
            Breaks = (int)(departure - arrival - work).TotalMinutes,
            Late = arrival <= start.AddMinutes(grace) ? 0 : Missed(start, arrival < end ? arrival : end),
            Undertime = Missed(departure > start ? departure : start, end),
            Overtime = Math.Max(0, (int)work.TotalMinutes - rule.Standard),
            Night = (int)night.TotalMinutes, NightOvertime = (int)nightOt.TotalMinutes
        };
    }

    private static bool Pair(IReadOnlyList<DtrPunch> punches, List<Interval> periods,
        out DateTime? timeIn, out DateTime? timeOut)
    {
        timeIn = timeOut = null;
        if (punches.Count == 0) return false;
        if (punches[0].Direction != "Out") timeIn = punches[0].At;
        if (punches[^1].Direction == "Out" || punches.Count > 1 && punches[^1].Direction == "Unknown")
            timeOut = punches[^1].At;
        if (timeIn == null || timeOut == null || timeOut <= timeIn) return false;
        if (punches.All(p => p.Direction == "Unknown"))
        {
            periods.Add(new(timeIn.Value, timeOut.Value));
            return true;
        }
        if (punches.Count % 2 != 0) return false;
        for (int i = 0; i < punches.Count; i += 2)
        {
            var a = punches[i];
            var b = punches[i + 1];
            if (a.Direction == "Out" || b.Direction == "In" || a.At >= b.At ||
                punches.Count > 2 && (a.Direction == "Unknown" || b.Direction == "Unknown")) return false;
            periods.Add(new(a.At, b.At));
        }
        return true;
    }

    private static TimeSpan Night(DateTime from, DateTime to, DtrRule rule)
    {
        var span = new Interval(from, to);
        TimeSpan sum = default;
        for (var date = from.Date; date <= to.Date; date = date.AddDays(1))
        {
            var start = date.AddMinutes(rule.NightStart);
            var end = date.AddMinutes(rule.NightEnd);
            if (start <= end) sum += span.Overlap(start, end);
            else sum += span.Overlap(date, end) + span.Overlap(start, date.AddDays(1));
        }
        return sum;
    }
}
