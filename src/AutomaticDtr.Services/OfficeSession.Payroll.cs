using AutomaticDtr.Data;
using AutomaticDtr.Models;

namespace AutomaticDtr.Services;

public sealed partial class OfficeSession
{
    public IReadOnlyList<PayRules> PayRuleHistory()
    {
        using var store = Open();
        return store.Rules();
    }

    public long SavePayRules(DateOnly from, PayRules settings)
    {
        using var store = Open(write: true, admin: true);
        var rule = settings with { };
        if (rule.Standard is < 1 or > 1440)
            throw new ArgumentException("Standard minutes must be between 1 and 1440.");
        if (rule.MonthlyDivisor is <= 0)
            throw new ArgumentException("Enter a positive monthly divisor or leave it blank.");
        if (rule.HalfMinutes.HasValue != rule.HalfPay.HasValue || rule.HalfMinutes is < 1 || rule.HalfMinutes > rule.Standard)
            throw new ArgumentException("Enter both half-day minutes and pay percentage, or clear both. Minutes must fit the standard day.");
        static bool Clock(TimeSpan time) => time >= TimeSpan.Zero && time < TimeSpan.FromDays(1) &&
            time.Ticks % TimeSpan.TicksPerMinute == 0;
        if (!Clock(rule.NightStart) || !Clock(rule.NightEnd) || rule.NightStart == rule.NightEnd)
            throw new ArgumentException("Enter different night times in HH:mm format.");
        var id = store.InsertRules(rule, from, User.Id);
        store.Audit(User.Id, "Create", "PayRules", id, $"Pay rules effective {from:yyyy-MM-dd}.");
        store.Commit();
        return id;
    }

    public IReadOnlyList<Cutoff> Cutoffs()
    {
        using var store = Open();
        return store.Cutoffs();
    }

    private static Cutoff Period(OfficeStore store, long id, bool editing = true)
    {
        var period = store.Cutoffs().SingleOrDefault(p => p.Id == id)
            ?? throw new InvalidOperationException("Cutoff no longer exists. Refresh payroll.");
        if (editing && period.Locked) throw new InvalidOperationException("This cutoff has been finalized.");
        return period;
    }

    private static Payee Identity(EmployeeRow e) => e.Assignment is { } a
        ? new(e.Id, e.EmployeeNo, e.FullName, a.Department, a.Position)
        : throw new ArgumentException("The employee has no assignment by the cutoff end date.");

    public long CreateCutoff(DateOnly from, DateOnly through, bool includeActive = true)
    {
        if (from > through || from == DateOnly.MinValue || through > DateOnly.MaxValue.AddDays(-3) ||
            through.DayNumber - from.DayNumber >= 366)
            throw new ArgumentException("Choose a cutoff of 1 to 366 days, with the start date first.");
        using var store = Open(write: true);
        if (store.Cutoffs().Any(p => p.From <= through && p.Through >= from))
            throw new InvalidOperationException("The dates overlap another cutoff. Open that cutoff or choose different dates.");
        long id = store.AddCutoff(from, through);
        if (includeActive)
            foreach (var e in store.Employees(through).Where(e => e.Active && e.Assignment != null))
                store.StorePayee(id, Identity(e));
        store.Audit(User.Id, "Create", "Cutoff", id, $"{from:yyyy-MM-dd} to {through:yyyy-MM-dd}.");
        store.Commit();
        return id;
    }

    public void IncludePayee(long period, long employee)
    {
        using var store = Open(write: true);
        var cutoff = Period(store, period);
        var row = store.Employees(cutoff.Through).SingleOrDefault(e => e.Id == employee)
            ?? throw new ArgumentException("Select an employee.");
        if (store.Payees(period).Any(p => p.Id == employee)) throw new ArgumentException("Already included.");
        store.StorePayee(period, Identity(row));
        store.Audit(User.Id, "Include", "Cutoff", period, $"Included employee {employee}.");
        store.Commit();
    }

    public void RemoveFromDraft(long period, long? employee)
    {
        using var store = Open(write: true);
        Period(store, period);
        store.DropPayee(period, employee);
        store.Audit(User.Id, "Remove", "Cutoff", period, employee == null ? "Deleted draft." : $"Removed employee {employee}.");
        store.Commit();
    }

    public IReadOnlyList<Advance> Advances(long employee)
    {
        using var store = Open();
        return store.Advances(employee);
    }

    private static long PositiveAmount(decimal pesos)
    {
        if (pesos <= 0 || pesos > Money.ToPesos(long.MaxValue)) throw new ArgumentException("Enter a positive PHP amount.");
        return Money.ToCentavos(pesos);
    }

    public long IssueAdvance(long employee, DateOnly date, decimal pesos)
    {
        if (date > Today) throw new ArgumentException("Choose a date on or before today for an issued advance.");
        using var store = Open(write: true);
        store.RequireEmployee(employee);
        var id = store.IssueAdvance(employee, date, PositiveAmount(pesos), User.Id);
        store.Audit(User.Id, "Issue", "Advance", id, $"Employee {employee} | PHP {pesos:F2} | {date:yyyy-MM-dd}");
        store.Commit();
        return id;
    }

    public void VoidAdvance(long employee, Advance advance)
    {
        using var store = Open(write: true);
        if (advance.Principal != advance.Remaining || !store.Advances(employee).Contains(advance))
            throw new InvalidOperationException("Only a current advance with no repayments can be voided.");
        store.DeleteAdvance(employee, advance.Id);
        store.Audit(User.Id, "Void", "Advance", advance.Id, $"Employee {employee} | PHP {advance.Principal:F2}");
        store.Commit();
    }

    public long AddAdjustment(long period, long employee, string category, string description,
        decimal amount, long? advanceId = null, bool exemptTax = false, bool exemptSss = false, bool supplementary = false)
    {
        using var store = Open(write: true);
        var cutoff = Period(store, period);
        if (!store.Payees(period).Any(p => p.Id == employee)) throw new ArgumentException("Select an included employee.");
        PositiveAmount(amount);
        description = Required(description, "a description");
        if (description.Length > 150 || description.Any(char.IsControl))
            throw new ArgumentException("Enter one line of up to 150 characters.");
        if (exemptTax || exemptSss || supplementary)
        {
            if (!IsAdmin) throw new UnauthorizedAccessException("Only an Admin can change allowance treatment.");
            if (category != "Allowance") throw new ArgumentException("Only allowances can have special tax treatment.");
        }
        var item = new PayItem(category, description, amount, advanceId)
            { ExemptTax = exemptTax, ExemptSss = exemptSss, Supplementary = supplementary };
        if (AgencyLine(item) && store.Policy(cutoff.Through) != null)
            throw new ArgumentException("Statutory deductions are automatic. Review the breakdown in Deductions.");
        if (!item.Manual || (category == "Advance Repayment") != advanceId.HasValue)
            throw new ArgumentException("Choose an allowance, deduction or repayment against an advance.");
        if (advanceId != null)
        {
            var advance = store.Advances(employee).SingleOrDefault(a => a.Id == advanceId);
            if (advance == null || advance.Issued > cutoff.Through || amount > advance.Remaining)
                throw new ArgumentException("Choose this employee’s available advance and stay within its balance at cutoff.");
        }
        long id = store.AddPayItem(period, employee, item);
        store.Audit(User.Id, "Add", "PayslipLine", id, $"Cutoff {period} | Employee {employee} | {category} PHP {amount:F2}" +
            (category == "Allowance" ? $" | Tax exempt {exemptTax} | SSS excluded {exemptSss} | Supplementary {supplementary}" : ""));
        store.Commit();
        return id;
    }

    public void RemoveAdjustment(long period, long employee, PayItem item)
    {
        using var store = Open(write: true);
        Period(store, period);
        if (!item.Manual || !store.PayItems(period, employee).Contains(item))
            throw new InvalidOperationException("Select a current manual adjustment.");
        store.RemovePayItem(period, employee, item.Id);
        store.Audit(User.Id, "Remove", "PayslipLine", item.Id, $"Cutoff {period} | Employee {employee} | {item.Category} PHP {item.Amount:F2}");
        store.Commit();
    }

    public Payroll ReviewPayroll(long period)
    {
        using var store = Open();
        return CalculatePayroll(store, Period(store, period, false));
    }

    private static Payroll CalculatePayroll(OfficeStore store, Cutoff period)
    {
        var slips = new List<Payslip>();
        var policy = store.Policy(period.Through);
        var rules = store.Rules().ToDictionary(r => r.Id);
        var roster = period.Locked ? null : store.Employees(period.Through).ToDictionary(e => e.Id);
        foreach (var payee in store.Payees(period.Id))
        {
            var entries = store.PayItems(period.Id, payee.Id);
            if (period.Locked)
            {
                slips.Add(new Payslip(payee, entries.AsReadOnly(), store.FrozenDays(period.Id, payee.Id), [])
                    { Statutory = store.Result(payee.Id, period.Id) });
                continue;
            }
            var items = new List<PayItem>();
            var issues = new List<string>();
            var wages = store.Wages(payee.Id).ToDictionary(w => w.Id);
            var sheet = ReadDtr(store, payee.Id, period.From, period.Through);
            var days = new List<PayrollDay>();
            DtrRecord? previous = null;
            bool checkedPrior = false;
            foreach (var d in sheet.Days)
            {
                var r = d.Record;
                DtrRecord? Prior()
                {
                    if (!checkedPrior && previous == null)
                    {
                        checkedPrior = true;
                        previous = PreviousWorkday(store, payee.Id, period.From);
                    }
                    return previous;
                }
                bool? qualified = null;
                try
                {
                    if (d.Locked || r.Status is "Incomplete" or "Pending")
                        throw new InvalidOperationException($"Review the {r.Status.ToLowerInvariant()} DTR.");
                    if (r.WageId == null) throw new InvalidOperationException("An Admin must set an effective wage.");
                    qualified = PayrollCalculator.Calculate(r, wages[r.WageId.Value].Rate, rules[r.RulesId], Prior, items);
                }
                catch (InvalidOperationException ex) { issues.Add($"{r.Date:dd MMM yyyy}   {ex.Message}"); }
                days.Add(new(r, qualified));
                if (PayrollCalculator.Scheduled(r)) previous = r;
            }
            if (days.Count == 0) issues.Add("No assigned work dates in this cutoff.");
            items.AddRange(entries.Where(l => l.Manual));
            StatutoryResult? result = null;
            if (policy == null && store.LaterAutomaticPay(payee.Id,period.Through))
                issues.Add("A later automatic payroll has already closed for this employee in the same tax year.");
            if (policy != null && issues.Count == 0)
            {
                var last = days[^1].Attendance;
                try
                {
                    result = ApplyDeductions(store, period, payee.Id, policy, wages[last.WageId!.Value].Rate,
                        rules[last.RulesId], items);
                }
                catch (InvalidOperationException ex) { issues.Add(ex.Message); }
            }
            var slip = new Payslip(Identity(roster![payee.Id]), items.AsReadOnly(), days.AsReadOnly(), issues.AsReadOnly())
                { Statutory = result };
            Money.ToCentavos(slip.Gross);
            Money.ToCentavos(slip.Deductions);
            slips.Add(slip);
        }
        return new Payroll(period, slips.AsReadOnly()) { AutomaticDeductions = policy != null };
    }

    private static DtrRecord? PreviousWorkday(OfficeStore store, long employee, DateOnly start)
    {
        // Search in blocks so a holiday after a long closure can still find
        // the last scheduled workday, including a finalized prior cutoff.
        while (start.DayNumber > 1)
        {
            var first = DateOnly.FromDayNumber(Math.Max(1, start.DayNumber - 31));
            var days = ReadDtr(store, employee, first, start.AddDays(-1)).Days;
            var found = days.LastOrDefault(d => PayrollCalculator.Scheduled(d.Record));
            if (found != null) return found.Record;
            if (days.Count == 0 || days[0].Record.Date > first) break;
            start = first;
        }
        return null;
    }

    public void FinalizePayroll(Payroll preview)
    {
        using var store = Open(write: true);
        var period = Period(store, preview.Period.Id);
        var current = CalculatePayroll(store, period);
        if (!current.Ready) throw new InvalidOperationException("Check the cutoff dates, employees, DTR issues and net pay before finalizing.");
        if (preview.Period != period || current.Slips.Count != preview.Slips.Count ||
            current.Slips.Zip(preview.Slips).Any(pair => pair.First.Employee != pair.Second.Employee ||
                pair.First.Statutory != pair.Second.Statutory ||
                !pair.First.Items.SequenceEqual(pair.Second.Items) || !pair.First.Days.SequenceEqual(pair.Second.Days)))
            throw new InvalidOperationException("Payroll changed. Refresh and check the amounts before finalizing.");
        foreach (var slip in current.Slips)
        {
            store.StorePayee(period.Id, slip.Employee);
            if (slip.Statutory != null)
                store.RecordResult(period.Id, slip.Employee.Id, slip.Statutory);
            foreach (var day in slip.Days)
                store.LinkDtr(period.Id, day.Attendance, day.HolidayQualified);
            foreach (var line in slip.Items.Where(i => !i.Manual))
                store.AddPayItem(period.Id, slip.Employee.Id, line);
        }
        store.CloseCutoff(period.Id, User.Id);
        store.Audit(User.Id, "Finalize", "Cutoff", period.Id,
            $"{current.Slips.Count} {(current.Slips.Count == 1 ? "payslip" : "payslips")} | Net PHP {current.Slips.Sum(s => s.Net):F2}");
        store.Commit();
    }
}
