# ClockWage user guide

[Back to the project](README.md) · [Import attendance](#import-attendance) · [Daily time records](#daily-time-records) · [Payroll](#payroll-and-payslips) · [Automatic deductions](#set-up-phase-7) · [Reports](#reports-and-printing) · [Backup](#audit-and-backup)

## Phase 7 · Automatic Philippine payroll deductions

This .NET 8 Windows Forms build adds SSS, PhilHealth, Pag-IBIG and BIR withholding to payroll, payslips, print, Excel and PDF. **Before upgrading a live installation**, back up the database and close older copies of the app. Launching Phase 7 upgrades schema 1 to 2 in a transaction. Finalized payroll stays unchanged. When restoring an older backup, the app upgrades a private copy and verifies it before replacing the live database.

### Run on Windows

Use a Windows .NET SDK that can target .NET 8 and the .NET 8 Desktop Runtime. Open [AutomaticDTR.sln](AutomaticDTR.sln) in Visual Studio, set **AutomaticDtr.UI** as the startup project and press **F5**. Alternatively, use PowerShell in the solution folder.

```powershell
dotnet restore AutomaticDTR.sln
dotnet build AutomaticDTR.sln -c Release --no-restore
dotnet test AutomaticDTR.sln -c Release --no-build
dotnet run --project src/AutomaticDtr.UI -c Release --no-build
```

The app opens `%LOCALAPPDATA%\Automatic DTR\automatic-dtr.db` for the current Windows user. It creates the file if needed. There is no separate SQL setup step. Each Windows profile has its own database. To test Admin and HR against the same records, use **Sign out** inside Automatic DTR and stay in the same Windows profile.

### Sign in for the first time

1. When there are no users, create the first Admin account. Choose a username and a password containing an uppercase letter, a lowercase letter, a number and a special character such as `!`, `#` or `$`. There is no separate length requirement. There are no preset credentials.
2. Sign in with that account. Open **User accounts** and choose **New account** to add another Admin or an HR user.
3. Use **Change password** to update your own password. An Admin can reset another user's password and disable or re-enable that account. The signed-in Admin cannot disable their own account.

| Action | Admin | HR |
| --- | --- | --- |
| Add, edit, deactivate and reactivate employees | Yes | Yes |
| Preview and import attendance, save shared profiles and review batches | Yes | Yes |
| Manage company calendar dates and department exceptions | Yes | Yes |
| Preview, generate and correct daily records, including full-day leave | Yes | Yes |
| Prepare and finalize payroll, manage adjustments and advances | Yes | Yes |
| Review employee and employer contributions and tax calculations | Yes | Yes |
| Activate deductions, edit coverage or change allowance treatment | Yes | No |
| Save new versions of pay rules | Yes | No |
| Preview, print and export DTRs and payslips | Yes | Yes |
| Read the audit log, back up and restore the database | Yes | No |
| Create shifts, enter departments and assign schedules | Yes | Yes |
| View current rates and wage history | Yes | Yes |
| Set initial wages or add new wage versions | Yes | No |
| Manage accounts and inspect database structure | Yes | No |
| Change own password and sign out | Yes | Yes |

The four character requirements apply when creating, changing or resetting a password. Existing passwords still work for sign-in. Passwords use .NET PBKDF2-HMAC-SHA256, a random 16-byte salt per password and 600,000 iterations, using the work factor in the [OWASP Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html#pbkdf2). The app does not encrypt the entire SQLite file. Restrict direct access to the database and backups through Windows permissions.

### Set up Phase 7

1. Sign in as **Admin**. Open **Payroll → Statutory deductions**. The button reads **Set up deductions** on a manual draft. The feature stays off until activation so existing manual deductions and historical payroll retain their meaning.
2. Under **Company settings**, choose the first full contribution month after existing finalized payroll, from January 2025 onward. Select **Daily**, **Weekly**, **SemiMonthly** or **Monthly**. The cutoff end is the assumed payment date. Use one payroll per actual pay cycle. Semi-monthly paydays fall on days 1–15 and 16–month end. A crossing cutoff belongs entirely to the month and year of its end date.
3. Verify paid days per year for daily or hourly workers. The initial value of 312 is a six-day-week example. Verify the day of the last December payday each year, initially 31. Review the premium split and click **Activate**. An Admin can save a revised version for an open month. The latest version for the applicable month wins. Settings are audited.
4. Select a payroll row and open **Statutory deductions → Employee settings**. Standard coverage includes all four deductions. Verify actual enrollment, eligibility and minimum-wage status. Optionally enter the exact monthly basic salary or full Pag-IBIG fund salary including applicable mandated COLA. Overrides persist until cleared. A new year clears opening balances and last pay date.
5. For a midyear switch, enter taxable compensation, tax already withheld and the count of equivalent earlier periods for the same year, including any previous employer. Do not include automatic cutoffs in these opening balances. Earlier nonempty manual payslips in this database require at least that many opening periods. For termination, enter **Last pay date** equal to the final cutoff end. This date alone can be set after an earlier cutoff closes in the month.
6. Review allowances. They default to regular taxable compensation included in SSS. When adding an allowance an Admin can mark it tax exempt, excluded from SSS or supplementary as appropriate. Split partially exempt amounts into separate items. For a draft with an incorrect classification, remove and re-enter that item. Ordinary deductions and advance repayments do not reduce taxable compensation. Remove any prior manual statutory deductions, including those with custom names. Common agency labels are blocked to help catch duplicates. Separately identified loan repayments remain manual.
7. Finalize in date order for each employee. **Statutory deductions → Calculation** shows contribution bases, employee and employer shares, current taxable pay, year-to-date taxable income, earlier tax and the tax method. Employer shares never reduce net pay. The app rechecks the preview under the payroll transaction and freezes the breakdown with the payslip. Review negative net, missing attendance and other issues before finalizing. The documents under **Reports and print** include employee deductions.

### Calculation bases and limits

The [calculator](src/AutomaticDtr.Services/StatutoryCalculator.cs) covers ordinary Philippine private-sector employee payroll. The schedule constants ship with the application and do not update online. Verify current schedules, coverage and payroll assumptions with the company’s payroll officer before production use. This version does not file returns, remit contributions, generate BIR forms, determine local minimum-wage eligibility or track benefit exemption ceilings. Special membership classes and separately taxed compensation need individual review.

| Component | Calculation |
| --- | --- |
| [SSS employee schedule](https://www.sss.gov.ph/wp-content/uploads/2024/12/2025-SSS-Contribution-Table-rev.pdf) | For positive monthly remuneration, salary credit runs from PHP 5,000 to 35,000 in PHP 500 steps. PHP 5,250 moves to 5,500. Employee 5%, employer 10%, including mandatory provident fund. Employer EC is PHP 10 below a PHP 15,000 salary credit and PHP 30 from that credit upward. |
| [PhilHealth advisory](https://www.philhealth.gov.ph/advisories/2025/PA2025-0002.pdf) and [2026 announcement](https://pia.gov.ph/news/philhealth-sets-5-premium-contribution-rate-for-2026/) | 5% of monthly basic limited to PHP 10,000–100,000, split equally. The app rounds the total to cents and assigns an odd centavo to the employer. Actual overtime, allowances and attendance penalties do not change the fixed monthly basic. |
| [Pag-IBIG regular savings](https://pagibigfund.gov.ph/Membership_RegularSavings.html) and [implementing rules](https://www.pagibigfund.gov.ph/documents/IRR%209679.pdf) | Employee 1% through PHP 1,500 fund salary and 2% above. Employer 2%. Monthly base capped at PHP 10,000. |
| [BIR withholding tables](https://bir-cdn.bir.gov.ph/local/pdf/Annex%20E%20RR%2011-2018.pdf) and [RR 11-2018](https://bir-cdn.bir.gov.ph/local/pdf/RR%20No.%2011-2018.pdf) | Use the applicable 2023-onward pay table after eligible exclusions and employee contributions. Verified minimum-wage treatment exempts wage, holiday, overtime and night pay. Other taxable allowances remain in the calculation. The top daily base uses PHP 6,034.30 as printed in the [judiciary circular](https://oca.judiciary.gov.ph/wp-content/uploads/OCA-Circular-No.-35-2024.pdf#page=3). |

The app uses the monthly wage effective at cutoff end. For other rates it multiplies the standard daily equivalent by paid days per year and divides by 12. Pag-IBIG defaults to this basic unless a fund salary is supplied. SSS uses actual cumulative monthly earnings, less any exclusions, and charges only the difference from prior finalized contributions. For split semi-monthly payroll, the first half collects half the fixed PhilHealth and Pag-IBIG targets and the second collects the balance. Otherwise the first payable cutoff collects the fixed premiums. Zero-earnings cutoffs skip contributions. Check any uncollected balances when a month ends without further earnings or a deduction exceeds pay. The app does not automatically lend money or carry arrears into the next month.

Withholding normally uses each cutoff’s table. Opening periods or qualifying supplementary compensation trigger the cumulative average method for the rest of the year. Overtime and night differential are treated as supplementary. Use a consistent pay frequency across the year. The configured final December cutoff or an employee’s earlier last pay uses the [annual tax schedule](https://bir-cdn.bir.gov.ph/local/pdf/1700%20Jan%202018%20ENCS%20v6.pdf#page=2) less prior withholding. Overwithholding appears as a negative deduction, preserving gross pay. The app uses decimal PHP amounts and stores integer centavos.

### Verify Phase 7

Run the build and test commands above for the whole solution. To repeat just the Phase 7 tests, run the following in the solution directory. Tests create disposable databases and use hidden Windows Forms. They never open the signed-in user's payroll database.

```powershell
dotnet test AutomaticDTR.sln -c Release --filter "FullyQualifiedName~Statutory"
```

For a manual check in a separate Windows test profile, use an employee with a PHP 30,000 monthly wage, a 20-day monthly divisor and twenty full paid ordinary weekdays from 6 to 31 January 2025. Use the 08:00–17:00 shift with one unpaid lunch hour, Sundays off, no overtime, no other credits or deductions and no earlier payroll. Use **Monthly** frequency, standard coverage and automatic deductions from January 2025.

| Expected monthly result | PHP |
| --- | ---: |
| Gross pay | 30,000.00 |
| SSS | 1,500.00 |
| PhilHealth | 750.00 |
| Pag-IBIG | 200.00 |
| Taxable pay | 27,550.00 |
| Withholding tax | 1,007.55 |
| Total employee deductions | 3,457.55 |
| **Net pay** | **26,542.45** |
| Employer contributions including EC | 3,980.00 |

Check each deduction in the payroll grid, then in the PDF and Excel payslip. Reopen the locked cutoff as HR and check the read-only breakdown. The [automated tests](tests/AutomaticDtr.Tests/StatutoryTests.cs) also cover boundaries, two paydays in one month, exemptions, loan repayments, annual refunds, chronological locking, stale previews, role checks and upgrading a Phase 6 backup. Keep automatic deductions off when reproducing the earlier phases’ manual payroll examples.

### Reports and printing

1. Open **Reports and print**. Choose **Daily time record** and an inclusive date range, or choose **Payslip** and a cutoff. Select an employee and click **Preview** or press **F5**. The employee list uses the assignment at the end date for DTRs and the cutoff participants for payslips.
2. Review the status and totals. Draft payslips use the current calculation and unresolved issues block that employee's export. Finalized payslips use stored amounts and employee details. **Preview** on a DTR indicates pending or unsaved dates. An asterisk marks a correction. The header shows the department at the end of the range. An overnight departure shows the next date.
3. Use **Previous**, **Next**, **Fit page** and **Fit width** to review long reports. Changing the criteria clears the current preview. Refresh to pick up changes by another user.
4. Click **Excel** for an XLSX workbook with numeric amounts and elapsed times, or **Save PDF** for a paginated A4 document. **Print** or **Ctrl+P** opens the Windows printer dialog. DTRs print in landscape and payslips in portrait. Each output covers the selected employee. Store exports in a location restricted to authorized staff.

### Audit and backup

Admins can open **Audit and backup**. Choose a date range in Philippine time and an area, then search with **Ctrl+F**. Select an event for the full details. The log includes payroll changes, finalization, report output, backups and restores. **Database structure** opens the schema and integrity check.

**Back up** creates a new SQLite file using SQLite's online backup API and checks integrity and foreign keys. Choose a new filename each time. The file includes payroll, user accounts and attendance. Keep it in a protected location. Do not send a backup to anyone who should not have access to this data.

**Restore** replaces all current records, credentials and audit history with a trusted backup. Close other instances first. The app checks the database identity, version, structure, integrity, foreign keys and presence of an active Admin. It saves a verified recovery file named `before-restore-*.db` beside the live database before restoring. After a successful restore, sign in again with credentials from the backup. The restored log records the restore event. The recovery copy retains the history from before the restore.

### Verify Phase 6

Run the following from the solution directory. Automated tests use isolated temporary databases. Printing uses Windows' preview controller when a print driver is installed. The tests send no physical print jobs.

```powershell
dotnet test AutomaticDTR.sln -c Release --filter "FullyQualifiedName~ReportTests|FullyQualifiedName~MaintenanceTests"
```

1. Follow **Verify Phase 5** in a test profile. Preview the finalized payslip. Confirm PHP 4,250.25 earnings, PHP 140 deductions and PHP 4,110.25 net. Export to XLSX and PDF. Confirm the amounts and the **Finalized** label in both files.
2. Preview the January 6–12, 2025 DTR. Expect 41 hours 30 minutes worked, 2 hours overtime, one absence and one corrected day. Verify the Excel elapsed total stays above 24 hours. Use a two-month range to check navigation. Open the print dialog and cancel for a check without paper.
3. Check that HR can export but cannot open **Audit and backup**. As Admin, filter **Report** to find export events. Back up the disposable database. For a restore test, use only this disposable profile. Change a test record, restore the earlier backup and sign in again. Confirm the original record, finalized amounts, recovery file and restore event.
4. The automated suite also rejects altered or corrupt backup files, checks HR restrictions and reads the generated PDF and XLSX files back. Set `$env:DTR_TEST_PREVIEW='1'` before running tests to retain sample reports and WinForms screenshots in `tests/AutomaticDtr.Tests/bin/Release/net8.0-windows`.

### Payroll and payslips

1. Set effective wage rates in **Wage history**. Open **Payroll** with **Alt+Y**. Admins can open **Pay rules** to copy a version and save a new one. Choose an effective date on or before the work dates it should affect. Enter percentages as 130 for 130%. Do not guess a monthly divisor. The company must specify days per month for monthly rates. Half-day minutes and pay percentage are an optional pair.
2. Choose **New cutoff**. Give the inclusive dates, up to 366 days without overlapping another cutoff. The initial selection includes active employees assigned by the end date. Clear the checkbox to start with an empty list. Use **Include** or **Remove employee** to adjust it. Check employment dates, especially for inactive staff.
3. Review the register and the selected payslip. Drafts calculate from current time records, including unsaved previews. **F5** refreshes the entire cutoff. Inspect absences before approving, since missing imports can produce absences. Search by ID, name or department with **Ctrl+F**. **Needs review** shows issues such as incomplete punches, missing wages, future dates or deductions above gross.
4. Use **Add adjustment** to enter an allowance, deduction or advance repayment. Enter a positive amount and description. Manual items persist across recalculation. **Remove item** reverses a draft adjustment. **Issue advance** records a separate dated balance, without adding it to earnings. Repayments in all drafts reserve the amount immediately. A repayment cannot exceed the available balance or precede issuance. **Void unused** is available for an advance without repayments. Removing a draft or employee releases its reservations and leaves the advance on file.
5. **Finalize cutoff** confirms the employee count and net amount across the entire cutoff, including filtered rows. Finalization recalculates under a write lock and rejects a changed preview. It stores employee details, calculation lines, DTRs, qualification decisions and links to the effective wage and rules together. Once confirmed, the period cannot be edited or deleted. Later wage, employee or attendance changes leave finalized amounts intact.

### Calculation choices

Confirm the company settings before using live payroll. For automatic statutory deductions see Phase 7 above. Each daily earnings component rounds to the nearest centavo, with exact midpoints rounded away from zero. Calculations use C# decimal amounts and storage uses integer centavos.

- Daily rates are divided by the standard minutes. Hourly rates are divided by 60. Monthly rates are divided by the configured number of days per month, then by standard minutes. A monthly wage without a divisor blocks finalization. The latest effective version applies separately on each date, including changes within a cutoff.
- Worked non-OT minutes use 100% on ordinary dates, 130% on rest days or special non-working days, 150% on special rest days, 200% on regular holidays, 260% on regular holiday rest days and 200% on company Double Pay dates. Worked No Work dates use the ordinary or rest rate. Actual minutes already reflect breaks and missed time, so no second deduction is made for lateness or undertime.
- Ordinary overtime uses 125% of the underlying hourly rate. Rest, special, regular holiday and Double Pay overtime use 130% of that date's rate. The 10% night increment applies to the respective regular and OT rates separately from 22:00 to 06:00.
- A configured half day earns its specified percentage over the target minutes, prorated for shorter attendance. Additional regular minutes earn the usual rate until the standard OT threshold. Blank half-day settings use actual worked minutes. Paid leave earns a day or the applicable half-day percentage (50% if unset).
- Absences and unpaid leave earn zero. An unworked regular holiday pays 100% when the preceding scheduled workday was present or paid leave. The search crosses cutoff boundaries and skips rest days and closures. Without a prior scheduled day, qualification fails. Unworked special and No Work days default to zero. Change the percentages and qualification switches in **Pay rules**.

### Verify Phase 5

Run the automated payroll tests from the solution folder. They use disposable databases. No actual payroll is finalized.

```powershell
dotnet test AutomaticDTR.sln -c Release --filter "FullyQualifiedName~Payroll"
```

1. In a test profile follow **Verify Phase 4** for January 6–12, 2025. Keep the January 8 correction to 08:00–17:00 and leave January 11 absent. As Admin set a daily wage of PHP 800 effective January 6.
2. Create the January 6–12 cutoff. Expect PHP 4,200 gross, including PHP 250 overtime. Issue PHP 500 on January 6. Try an advance repayment of PHP 600 and expect rejection. Save PHP 100 instead. Verify PHP 400 available and PHP 4,100 net.
3. Add an allowance of PHP 50.25 and deduction of PHP 40. Refresh and expect PHP 4,110.25 net. Verify that HR can review the payslip and has no rule editor. In the test profile only, finalize, reopen and confirm that edits to this cutoff and its DTRs are blocked.
4. Automated checks also cover all seven worked rates with OT, overnight premiums, holiday qualification, wage changes, rounding, stale drafts, multi-employee snapshots, negative net, rollback on failure and cross-cutoff advance balances.

### Daily time records

1. Select an employee and open **Daily time records** in the sidebar (**Alt+T**). Set **From** and **Through** to an inclusive range of up to 366 days. Both pickers accept past and future dates. If one endpoint crosses the other, the other moves to the same day. Future work dates in Philippine time show the schedule as **Pending** and remain read-only until the work date.
2. Use **Ctrl+F** to search by name, employee ID or biometric ID. The department filter uses the assignment on the end date. Each daily calculation uses the assignment effective on that work date. Dates before the first assignment are omitted. **Include inactive employees** lets you review former staff. Since the active flag has no effective date, choose only dates during their employment.
3. The table previews the selected employee's DTR. **Show** filters days and the totals below the table. Durations use hours and minutes. **Under** means undertime. **+1** beside a time means the next calendar date. **Worked** includes overtime and night work. The selected day's details give the overlap between night work and overtime.
4. **Generate DTR** (**Ctrl+S**) saves the selected employee's full date range, including days hidden by **Show**. A wage is optional. Unchanged, pending and finalized days are skipped. **F5** reloads the roster and recalculates the preview. After importing more punches or changing assignments or calendar entries, refresh and generate again to save updated records.
5. Double-click a date or press **Enter** on it to open **Review day**. Check the original timestamps, batch numbers, source rows and correction history. Choose a change and provide a reason of up to 500 characters. **Save correction** immediately saves that day, the reason, the operator and the audit entry together. A stale preview must be refreshed. Finalized employee days remain read-only even if new punches arrive.

| Change | Effect |
| --- | --- |
| Replace time in and out | Use one pair of Philippine dates and times for this work date. Check the next-day date on overnight shifts. This replaces all intervals for the calculation and clears leave. Scheduled unpaid breaks still apply. |
| Disregard punches | Clear leave and evaluate the day without scans. The date becomes absent or off according to the schedule. |
| Paid leave or Unpaid leave | Record a full day of leave with zero worked minutes. |
| Restore imported punches | Clear leave and return to the current device records. The original punches and all earlier corrections remain available. |

### How time is calculated

- The shift start date identifies the work date. Adjacent dates split scans at the midpoint between the previous scheduled end and the next scheduled start. An explicit **Out** at the boundary stays on the earlier day. The review window shows the scan range. Check unusual shift changes and very early or late punches against the import history.
- For directed logs, complete **In / Out** pairs give work intervals. If all directions are unknown, the first and last scans define a single interval. A lone scan or a conflicting sequence gives **Incomplete** with zero credited time until resolved. Review the direction mapping before generating.
- Unpaid breaks deduct only the actual overlap with work. A lunch gap recorded by the device is deducted once. Scheduled paid breaks inside the attendance span count as worked. Durations accumulate at second precision and truncate to whole minutes.
- Arrivals through the configured grace period have zero late minutes. Beyond grace, the full missed scheduled time counts as late. Grace does not add worked minutes. Late arrival and early departure exclude unpaid breaks.
- Ordinary, Half Day and company Double Pay dates are scheduled unless they fall on a rest day. With no punches, a scheduled date is **Pending** until shift end, then **Absent**. Other unworked holidays, rest days and No Work dates show **Off**. Actual work on an off day counts without late or undertime penalties.
- Half Day starts at the shift's normal start. It uses the effective half-day minutes if set, otherwise half of the scheduled working minutes rounded up. Unpaid breaks extend the end time when needed. The target cannot exceed the shift's scheduled work.
- Overtime starts after the effective standard worked minutes (default 480). This includes actual time before shift start. Night hours use the effective night window (default 22:00–06:00). Night overtime is the overlap. These measures do not set or calculate any pay rates.

### Verify Phase 4

Run the following in the solution folder on Windows. The tests use temporary databases, including a hidden WinForms test. They cover overnight boundaries, night overtime, split shifts within a day, breaks, calendar exceptions, half-day settings, leave, corrections, stale previews, disabled accounts, failed writes and finalized records.

```powershell
dotnet test AutomaticDTR.sln -c Release --filter "FullyQualifiedName~DtrTests|FullyQualifiedName~DtrFormTests"
```

For a manual test use a separate Windows test profile. Records entered through the app persist.

1. Sign in as Admin or HR. Create a shift from **08:00 to 17:00** with **5 minutes** of grace and an unpaid break from **12:00 to 13:00**. Add an active employee with biometric ID `0041`, Sunday rest and an assignment effective **6 January 2025**. Use ordinary dates in the calendar.
2. Import [dtr.csv](samples/dtr.csv) under **Import attendance**. Check that **Direction** maps to the Direction column. Expect 11 imported punches on the first run.
3. Open **Daily time records**, select that employee and set **6–12 January 2025**. Confirm the following results, then select **Generate DTR**. Close and reopen the screen, reselect the range and verify the saved values.

| January 2025 | Status | Worked | Expected detail |
| --- | --- | --- | --- |
| Mon 6 | Present | 8:00 | One hour deducted for lunch, including the device gap |
| Tue 7 | Present | 7:35 | 0:10 late and 0:15 undertime |
| Wed 8 | Incomplete | — | One 08:00 scan with no time out |
| Thu 9 | Present | 10:00 | 2:00 overtime |
| Fri 10 | Present | 7:55 | Within grace, zero late |
| Sat 11 | Absent | — | No punches |
| Sun 12 | Off | — | Rest day |

4. Select **Incomplete**, open 8 January and choose **Replace time in and out**. Set 08:00 and 17:00 on the same date. Saving without a reason must fail. Enter a test reason and save. Switch to **Corrected** and check for 8:00 worked. Open the day again, restore the imported punches with a reason and check that one raw punch and both history entries remain.
5. For 11 January choose **Paid leave**, give a reason and save. Confirm **Paid Leave** and zero worked time. Restore imported punches to return to **Absent**.
6. For an overnight test assign a **22:00–06:00** shift with no breaks effective **13 January 2025**. Review 13 January, replace the times with **13 January 22:00** and **14 January 07:00** and give a reason. Expect 9:00 worked, 1:00 OT, 8:00 night and the **+1** marker.

### Calendar and holidays

1. Open **Calendar** in the sidebar with a click or **Alt+C**. Enter holiday dates from your company's approved calendar. No holiday dates are preloaded. **Today** uses Philippine time (UTC+8). Weeks start on Monday. Use the month and year fields, **Previous** or **Next** to change months.
2. Choose **Company-wide** or a department in **View**. The grid shows the day type that applies to that selection. Each date defaults to **Ordinary**. Department counts in the company view flag exceptions.
3. Double-click a date or select it and press **Enter**. Choose **Regular Holiday**, **Special Non-Working**, **Double Pay** (company-declared), **No Work**, **Half Day** or **Ordinary**. Optionally enter a holiday name or note of up to 200 characters.
4. Choose **All departments** to set the company default or **Selected departments** to update one or more checked departments. Click **Save**. The company default works before you add employees. Department choices appear as you assign departments to employees.
5. A department entry takes precedence even if you later change the company default. An explicit **Ordinary** makes that date ordinary for the selected department even on a company holiday. **Remove** in a department view restores inheritance. **Remove** in the company view restores the default of **Ordinary** and keeps all department entries.

Use the arrow keys in the calendar to move by day or week, **Home** and **End** to reach the first and last days, and **Page Up** and **Page Down** to change months. **Ctrl+F** searches saved entries across all departments for the displayed month. Click a result or press **Enter** on its row to switch to that date and view. **F5** reloads the month.

Changes are audited. If another user changes an affected entry, refresh and review the month before retrying. A multi-department save succeeds or fails as a group. A date covered by a finalized payroll period is read-only for everyone. The calendar records day types only. It leaves wage rates, pay rules and raw punches unchanged.

### Verify Phase 3

Run the calendar tests from the solution folder. They use temporary SQLite databases and WinForms controls, leaving your office data untouched.

```powershell
dotnet test AutomaticDTR.sln -c Release --filter "FullyQualifiedName~Calendar"
```

For a manual check, use a test Windows profile. Changes in the app persist. The dates below are sample data.

1. Sign in as Admin or HR. Assign test employees to two departments, such as Sales and Operations. Open **Calendar** and select August 2026. Check that all 31 dates fit in six weeks.
2. With **Company-wide** selected, choose August 9, click **Set day**, set **Regular Holiday**, enter `Sample holiday` and save for **All departments**. Verify the text and pink tint in both department views.
3. Switch to Sales and choose **Set override**. Select **Half Day**, uncheck every department and try to save. Expect a validation message. Check Sales and save. Sales should show a blue **Half Day** while Operations still shows **Regular Holiday**.
4. Edit the company entry to **Special Non-Working**. Verify that Sales stays **Half Day**. Change Sales to **Ordinary** and confirm it stays ordinary. Choose **Remove** in Sales, confirm and verify that Sales now follows the company entry.
5. On another day, save **Double Pay** for both checked departments. Verify the company view still shows **Ordinary** with a department count. Set a different date to **No Work**. Search for `Double Pay` with **Ctrl+F**, select a result and check the date and department. Close and reopen the calendar to confirm the entries persisted.
6. In the grid, press **Right** on August 31 to reach September 1. Try February 2028 and check that the 29th is available. Resize the window and verify that the day types remain readable. The automated tests also cover finalized cutoffs, stale edits, audit records and disabled accounts.

### Import attendance

1. Check that active employees have the **Biometric user ID** used by the terminal. IDs are matched exactly after trimming surrounding whitespace. For example, `0041` and `41` are different. Store IDs as text in Excel when leading zeros matter.
2. Open **Import attendance** in the left sidebar. Choose **Auto-detect** or a saved profile, then **Choose file**. Opening a file previews it without writing punches.
3. Verify the **Sheet or table**, **Delimiter** and **Header rows**. The last skipped nonblank row supplies column names. Use zero for a headerless log. MDB uses the table's field names. After changing the layout, click **Read columns**.
4. Map **Biometric user ID** and **Timestamp or date**. For separate date and clock columns, select the second field under **Separate time**. Set **Direction** to **None** if the device uses unfamiliar codes. Unmapped or unknown direction is stored as `Unknown`. The app recognizes In/Out, I/O, check-in/check-out, entry/exit and 0/1 for In/Out respectively. Verify the convention against the terminal export.
5. Times are Philippine local time with second precision. Auto-detection accepts common year-first and unambiguous day/month formats. For `03/04/2026 08:15:00`, choose `dd/MM/yyyy HH:mm:ss` for 3 April or `MM/dd/yyyy HH:mm:ss` for March 4. The format box also accepts custom .NET patterns. For split fields, the pattern covers the two values joined by one space.
6. Click **Preview** after changing any mapping. Review employee names, local times and directions. Use **Result** and **Ctrl+F** to locate errors. A missing, unknown or inactive employee, invalid or ambiguous time, or malformed record is rejected. Identical biometric ID and second are duplicates even across different file types.
7. To reuse a layout, enter a **Profile name** and choose **Save profile**, then **Preview**. Unique named headers follow column reordering. Unnamed or repeated columns use positions. Select a profile and retain its name to update it, or enter a different name to save a copy.
8. **Import punches** saves all ready rows, including rows hidden by search or filters. The reviewed data is used even if the source file later changes. Reopen a corrected export to read it again. Batch, punches, rejection codes and audit entry commit together. If there are no ready punches, **Record batch only** logs the outcome without adding attendance.
9. **Import history** lists saved batches. Switch between **Rejected rows** and **Imported punches**. Rejections store a source row number and code. No rejected source text, fingerprint template, file contents or device image is stored. Correct the source and import it again to add only the missing punches.

### File support and limits

| Input | Reader and requirements |
| --- | --- |
| DAT / TXT | Delimited text, including tab, space, comma, semicolon and pipe. Binary device backups and fingerprint templates are excluded. |
| CSV | Quoted fields, escaped quotes and the same delimiters. Text readers accept UTF-8, BOM-marked UTF-16 and Windows-1252. |
| XLS / XLSX | [ExcelDataReader](https://www.nuget.org/packages/ExcelDataReader/3.9.0) reads workbook cells and visible worksheets. No Excel installation is required. |
| MDB | Read-only physical Access tables through a Microsoft Access OLE DB engine matching the app's bitness. The MDB integration test has the same requirement. Binary fields and recognized template tables are excluded. If a driver is unavailable, export the attendance table to CSV. |

Use a punch-only export. The app does not open a device connection, run Access queries or import fingerprint enrollment records. It accepts up to 250,000 nonblank rows including headers and up to 256 columns per selected source. Split larger exports. The actual device layout must be checked in preview before the first live import.

### Verify Phase 2

The automated tests use disposable SQLite files. Run this from the solution folder to test Phase 2 independently after restoring packages.

```powershell
dotnet test AutomaticDTR.sln -c Release --filter "FullyQualifiedName~Import"
```

For manual tests use a separate test Windows profile. **Imported punches are permanent.** To avoid writing sample data in a working database, stop at Preview and use the automated tests to exercise saving.

1. In the test database create an active employee with biometric ID `0041`. Use any shift. No wage is needed.
2. Open [attendance.csv](samples/attendance.csv). Expect **2 ready, 1 duplicate, 2 rejected**. Filter to Rejected to see rows 5 and 6. They have a bad timestamp and missing ID.
3. Save the profile as `Test clock`, choose **Preview** and then **Import punches**. Confirm the two imported punches in history. Reopen the same CSV using the saved profile. Expect **0 ready, 3 duplicates, 2 rejected**.
4. Return to **Auto-detect**. Try [DAT](samples/attendance.dat), [TXT](samples/attendance.txt), [XLS](samples/attendance.xls), [XLSX](samples/attendance.xlsx) and [MDB](samples/attendance.mdb). Each contains the same two punches as the CSV. After step 3 they should both be duplicates. In a fresh database with employee `0041` they should both be ready.
5. In XLSX select **SecondShift** and click **Read columns**. Verify one new punch for 16 January 2026 at 22:00. In MDB verify **CHECKINOUT** is offered and the empty template table is excluded.
6. Verify the same screens under HR and Admin. Change a mapping and confirm Import is disabled until another successful preview.

### Verify Phase 1

The automated tests use disposable databases and hidden WinForms controls. Run `dotnet test AutomaticDTR.sln -c Release` to exercise these scenarios without adding sample records to your own database. Manual changes in the installed app persist.

1. Try an incorrect password. Verify the app refuses sign-in. Sign in as Admin, create an HR account and check that a duplicate username is rejected.
2. Open **Shifts**. Enter a shift from 22:00 to 06:00 with five grace minutes. Enter a break from 23:45 to 00:30 and choose **Add break**. Leave **Paid** unchecked for an unpaid break. Save the shift. The schedule should indicate the following day. A new shift with overlapping breaks should fail validation.
3. Choose **New employee**. Enter an employee ID, biometric user ID with leading zeros, name, department and position. Choose a shift, rest day and effective date. Departments can be typed or selected. Check **Set initial wage**, choose **Daily** and enter `675.25`. Save and search for the biometric ID. The leading zeros must remain.
4. Try a duplicate employee or biometric ID. Check that the form explains the conflict. Open the original record, change its assignment with a later effective date, and verify the old and new assignments using **Rates and shifts on**. This selector applies to assignments and rates. Name, IDs and active status are current profile fields.
5. Open **Wage history** and select the employee. If the roster is empty, use **New employee** in that window first. As Admin, set **Effective from** to a future date, select hourly, enter the amount and choose **Add rate**. Repeat for a monthly rate on a later date. Change **Rates and shifts on** across those dates. The applicable rate should change. A same-day correction asks for confirmation and preserves the earlier rate as superseded.
6. Sign out and sign in as HR. Verify the account and database buttons are absent. Wages remain visible without edit controls. Add an employee and verify the rate is **Not set** until an Admin adds it.
7. Clear **Active employee** and save. Verify the employee appears under **Inactive**. Edit and re-enable the employee. Close and reopen the app to verify persistence. Test password changes and the Admin's disable and re-enable actions on the HR account.

**Keyboard shortcuts** include Ctrl+N for a new employee, Ctrl+F for search, Enter on a grid row to edit, F5 to refresh and Esc to clear roster filters.

### Verify the Phase 0 foundation

1. Sign in as Admin and open **Audit and backup** then **Database structure**. Confirm **Schema version 2** and **24 tables**. The grid shows field definitions only.
2. Choose **Employees** in the sidebar, select **wage_history**, press **Ctrl+F** and type **centavos**. One field, `rate_centavos`, should remain. Its type should be `INTEGER`.
3. Press **Esc** to clear the filters. Choose **Check database**. Expect **Database checks passed** after SQLite checks integrity and foreign keys.
4. Resize the window, then close and reopen the application. Check that the path, version and table count stay the same.
5. The automated tests above use separate temporary files. They check repeat startup, unrelated or newer databases, defaults, role checks, money, raw punches, corrections, calendar scope, cutoff locks, repayments and the form filters.

### Project layout

| Folder | Responsibility |
| --- | --- |
| [src/AutomaticDtr.UI](src/AutomaticDtr.UI) | WinForms startup, employees, import, accounts, calendar, [DTR](src/AutomaticDtr.UI/DtrForm.cs), [payroll](src/AutomaticDtr.UI/PayrollForm.cs), [reports](src/AutomaticDtr.UI/ReportsForm.cs) and [maintenance](src/AutomaticDtr.UI/MaintenanceForm.cs) with matching Designer files |
| [src/AutomaticDtr.Services](src/AutomaticDtr.Services) | Session authorization, employee and wage validation, [file readers](src/AutomaticDtr.Services/Imports), [calendar](src/AutomaticDtr.Services/OfficeSession.Calendar.cs), [DTR](src/AutomaticDtr.Services/DtrCalculator.cs), [payroll calculations](src/AutomaticDtr.Services/PayrollCalculator.cs), [report data](src/AutomaticDtr.Services/OfficeReport.cs) and Excel export |
| [src/AutomaticDtr.Data](src/AutomaticDtr.Data) | SQLite connections, migrations, parameterized data access, transactions and audit writes |
| [tests/AutomaticDtr.Tests](tests/AutomaticDtr.Tests) | xUnit database and WinForms tests |

### Schema map

The [initial migration](src/AutomaticDtr.Data/Migrations/001_Initial.sql) defines the original schema. The [second migration](src/AutomaticDtr.Data/Migrations/002_Statutory.sql) adds automatic deduction settings, classifications and frozen results.

| Area | Tables |
| --- | --- |
| Access and audit | `users`, `audit_log` |
| Staff and schedules | `employees`, `employee_assignments`, `departments`, `shifts`, `shift_breaks`, `wage_history` |
| Imports | `import_profiles`, `import_batches`, `raw_punches`, `import_rejections` |
| Calendar and leave | `calendar_days`, `leave_days` |
| Daily time records | `dtr_corrections`, `daily_time_records` |
| Payroll | `pay_rules`, `payroll_periods`, `payslips`, `payslip_lines`, `cash_advances` |
| Payroll deductions | `statutory_policies`, `statutory_profiles`, `statutory_results` |

### Data conventions

- Use bound parameters for all runtime values. The migration and metadata queries contain fixed SQL. Each connection enables foreign keys and recursive triggers.
- Store IDs from employee and biometric systems as text to preserve leading zeros. A punch is unique by biometric user ID and local timestamp to the second, across batches. Rejections contain a row number and error code. No file contents or fingerprint templates belong in this database.
- Dates use `yyyy-MM-dd`. Device and DTR timestamps use Philippine local time in `yyyy-MM-dd HH:mm:ss`. System events use UTC. A work date identifies the day a shift starts. Breaks are relative to the start of that shift. Rest days run from Monday (1) to Sunday (7).
- A calendar row with a null department applies to everyone. A department-specific entry overrides it. Multiple departments can have separate entries on the same date.
- Wages and pay rules are append-only. The latest applicable date and highest ID on ties determine the effective version. Only an active Admin can add wages and pay rules.
- One peso equals 100 integer centavos. The C# conversion rejects fractions of a centavo. A multiplier of 100% is 10,000 basis points. Premium overtime multiplies the applicable day rate. Half-day minutes, half-day pay as a percentage of daily pay and the monthly divisor are unset until the company specifies them.
- A finalized cutoff locks its payslips, amounts, linked daily records, corrections and leave for covered employees. Payslip totals sum positive line amounts and subtract deductions and advance repayments. Importing a later punch leaves the finalized snapshot intact.

The direct biometric device connection is a later add-on.
