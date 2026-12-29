# ClockWage

**Automatic DTR** is a Windows desktop application for Philippine attendance and payroll. It turns exported biometric punch logs into Daily Time Records (DTRs), calculates wages for a cutoff and produces printable payslips. The window title, executable and database folder use the name **Automatic DTR**.

[Quick start](#quick-start) · [Sample week](#try-a-sample-week) · [Payroll](#payroll-and-deductions) · [Testing](#build-and-test) · [User guide](USER_GUIDE.md)

![Daily time records for a sample employee, with a missing time out highlighted](docs/screenshots/dtr-week.png)

The screenshots use fictional employees and test data. The selected Wednesday has one clock-in and no clock-out. HR can review the original punch, record a correction with a reason and regenerate the DTR before finalizing pay.

## What the application does

| Area | Workflow |
| --- | --- |
| Employees | Maintain employee numbers and biometric IDs, assign departments, positions, shifts and rest days, and schedule effective-dated hourly, daily or monthly wages. |
| Attendance | Preview device exports, map columns, save mapping profiles, skip duplicate punches and inspect rejected rows. |
| Calendar | Apply ordinary days, regular holidays, special non-working days, company double pay, half days and no-work dates to the company or selected departments. |
| Time records | Review lateness, undertime, overtime, night work, breaks, overnight shifts, absence and leave. Corrections preserve the raw log and record the reason. |
| Payroll | Prepare cutoffs, manage allowances and deductions, track cash advances, reconcile statutory deductions and lock finalized records. |
| Reports | Preview, print and export individual DTRs and payslips to Excel or PDF. |
| Administration | Manage accounts, inspect audit history, check database integrity, create backups and restore a verified copy. |

## Quick start

### Requirements

- Windows with the **.NET 8 SDK** for development and the **.NET 8 Desktop Runtime** to run a framework-dependent build.
- Git and access to NuGet for the first restore. Visual Studio with the **.NET desktop development** workload is optional.
- A Microsoft Access OLE DB provider matching the process architecture for MDB files and the MDB integration test. Other imports work without this provider. Excel and a PDF printer are unnecessary for exports.

### Run from source

Open PowerShell on Windows.

```powershell
git clone https://github.com/StewieG18/ClockWage.git
Set-Location ClockWage
dotnet restore AutomaticDTR.sln
dotnet build AutomaticDTR.sln -c Release --no-restore
dotnet run --project src/AutomaticDtr.UI -c Release --no-build
```

In Visual Studio, open [AutomaticDTR.sln](AutomaticDTR.sln), set **AutomaticDtr.UI** as the startup project and press **F5**.

### First sign-in

1. Create the first Admin account. There are no default credentials. A password needs an uppercase letter, a lowercase letter, a digit and a special character.
2. Open **User accounts** to create separate accounts for HR staff.
3. Create a shift, add an employee and enter the exact biometric ID from the device export. Keep leading zeros.
4. As Admin, open **Wage history** and enter the rate and its effective date. For monthly wages, set the company's monthly divisor in **Payroll → Pay rules**.
5. Review the calendar, then import attendance and generate time records.

The app creates a local SQLite database at `%LOCALAPPDATA%\Automatic DTR\automatic-dtr.db`. Each Windows profile has its own database. Use **Sign out** inside the app to switch between Admin and HR on the same records.

| Permission | Admin | HR |
| --- | :---: | :---: |
| Manage employees, shifts, attendance and calendar | Yes | Yes |
| Review wage history and deduction details | Yes | Yes |
| Correct DTRs, prepare and finalize payroll, print and export | Yes | Yes |
| Set wages, pay rules, statutory coverage and allowance treatment | Yes | No |
| Manage users, inspect audit history, back up and restore | Yes | No |

## Try a sample week

Use a separate Windows test profile. Imported punches are permanent. To try the calculation without writing to your own payroll database, run the [automated tests](#build-and-test).

1. Create an **08:00–17:00** shift with five minutes of grace and an unpaid **12:00–13:00** lunch break.
2. Add a test employee with biometric ID `0041`, a Sunday rest day and an assignment effective **6 January 2025**. Leave the week as ordinary dates.
3. In **Import attendance**, open [samples/dtr.csv](samples/dtr.csv). Verify the user ID, punch time and direction columns in the preview. The first import should accept **11 punches**.
4. In **Daily time records**, select the employee and set **6–12 January 2025**. Choose **Generate DTR**.

| Date | Expected result |
| --- | --- |
| Mon 6 Jan | 8 hours of work. Lunch is excluded once. |
| Tue 7 Jan | 7 hours 35 minutes of work, 10 minutes late and 15 minutes undertime. |
| Wed 8 Jan | Incomplete. The 08:00 arrival has no matching departure. |
| Thu 9 Jan | 10 hours worked, including 2 hours of overtime. |
| Fri 10 Jan | 7 hours 55 minutes worked. The 08:05 arrival falls within grace. |
| Sat 11 Jan | Absent. |
| Sun 12 Jan | Off for the weekly rest day. |

Open **Review day** for Wednesday, choose **Replace time in and out**, enter **08:00–17:00** and supply a reason. The corrected record should show eight hours. The original punch remains available in the review history.

### Supported import files

| Format | Sample | What to check |
| --- | --- | --- |
| CSV | [attendance.csv](samples/attendance.csv) | Includes a duplicate and invalid rows for testing the preview. |
| DAT and TXT | [attendance.dat](samples/attendance.dat), [attendance.txt](samples/attendance.txt) | Delimited text, including headerless logs and separate date and time fields. |
| Excel | [attendance.xls](samples/attendance.xls), [attendance.xlsx](samples/attendance.xlsx) | Select the worksheet and confirm column mappings. |
| Access | [attendance.mdb](samples/attendance.mdb) | Select the physical punch table. The sample has two punches in `CHECKINOUT` and an empty template table to test filtering. |

Use punch-only exports. ClockWage does not connect directly to a device or import fingerprint templates. See [import formats, limits and troubleshooting](USER_GUIDE.md#file-support-and-limits) for supported delimiters and encodings.

## Payroll and deductions

**Automatic deductions start only after Admin activation.** Existing manual payroll remains available. For a midyear change, reconcile prior taxable earnings and tax withheld before finalizing the first automatic cutoff.

1. Open **Payroll → Statutory deductions → Company settings**. On a manual draft, choose **Set up deductions**.
2. Choose the first full contribution month, pay frequency, paid days per year and last December payday. Confirm whether to split fixed premiums between semi-monthly cutoffs. Select **Activate**.
3. Under **Employee settings**, review coverage, salary bases, opening balances and any termination date. Remove duplicate manual contributions from drafts.
4. Prepare cutoffs in date order. Resolve missing punches, missing wages and negative net pay. Check the calculation for each employee.
5. Review all employees before choosing **Finalize cutoff**. Finalization locks the payslips and corresponding DTRs. Use **Reports and print** to create the employee's copy.

The app treats the cutoff end as the pay date. SSS uses month-to-date compensation. PhilHealth uses monthly basic pay, and Pag-IBIG can use a separate fund salary. Withholding uses the configured pay frequency, with cumulative and annual adjustments where applicable. Employer contributions appear separately from take-home pay.

![Calculation window with employee and employer amounts for SSS, PhilHealth and Pag-IBIG, plus withholding tax](docs/screenshots/statutory-detail.png)

### Worked payroll example

The [monthly payroll test](tests/AutomaticDtr.Tests/StatutoryTests.cs) uses a PHP 30,000 monthly wage, 20 paid weekdays, a divisor of 20, standard coverage and no other earnings or deductions. This example is independent of the sample week above.

| Payslip line | PHP |
| --- | ---: |
| Gross pay | 30,000.00 |
| SSS | 1,500.00 |
| PhilHealth | 750.00 |
| Pag-IBIG | 200.00 |
| Taxable pay | 27,550.00 |
| Withholding tax | 1,007.55 |
| Total employee deductions | 3,457.55 |
| **Net pay** | **26,542.45** |

The [calculation guide](USER_GUIDE.md#calculation-bases-and-limits) lists the agency references, rounding conventions and scope. The schedules ship with the code. Confirm current rates, employee eligibility and company assumptions before live use. The app does not remit contributions, file returns or generate government tax forms.

## Build and test

Run these commands from the repository root after restoring dependencies. The Windows test suite covers database migration, authentication, import formats, calendar rules, DTRs, payroll, statutory calculations, report generation and hidden WinForms interactions. Tests use temporary databases.

```powershell
# All tests
dotnet test AutomaticDTR.sln -c Release --no-restore

# Statutory calculations and UI only
dotnet test AutomaticDTR.sln -c Release --no-restore --filter "FullyQualifiedName~Statutory"

# Framework-dependent Windows application
dotnet publish src/AutomaticDtr.UI/AutomaticDtr.UI.csproj -c Release --self-contained false -o ./publish
```

Distribute the entire `publish` folder. Start `Automatic DTR.exe` from that folder. Keep published builds, databases, backups and employee exports out of source control.

## Project structure

| Path | Responsibility |
| --- | --- |
| [AutomaticDtr.UI](src/AutomaticDtr.UI) | Windows Forms, Designer files, report previews, PDF generation and printing. |
| [AutomaticDtr.Services](src/AutomaticDtr.Services) | Session permissions, importers, validation, DTR and payroll calculations, statutory schedules and Excel export. |
| [AutomaticDtr.Data](src/AutomaticDtr.Data) | SQLite connections, parameterized queries, transactions, models and [schema migrations](src/AutomaticDtr.Data/Migrations). |
| [AutomaticDtr.Tests](tests/AutomaticDtr.Tests) | xUnit tests for data integrity, calculations, end-to-end workflows and forms. |
| [samples](samples) | Synthetic exports for all supported formats. |

The application targets .NET 8 and uses Microsoft.Data.Sqlite. Calculations use C# `decimal` and store money as integer centavos. Attendance follows Philippine local time. Audit timestamps use UTC. ExcelDataReader reads workbooks, ClosedXML writes XLSX files and PDFsharp handles PDF output.

## Backups and troubleshooting

**Before upgrading**, create a backup under **Audit and backup** and close older copies of the application. The current release upgrades schema 1 to schema 2 on startup. Restoring a backup replaces the current data and accounts. The restore operation first saves a recovery copy. See the [backup and restore procedure](USER_GUIDE.md#audit-and-backup).

Protect the database, backup folder and exports with Windows permissions. Passwords are hashed, but the SQLite database itself is unencrypted. Never commit customer attendance files, real payroll data, secrets or fingerprint records.

| Symptom | Check |
| --- | --- |
| The app shows first-time setup again | Confirm the Windows profile and database location. |
| An imported employee is unknown | Compare the exact biometric ID, including leading zeros, with the employee record. |
| MDB import or its test fails | Check that an Access OLE DB provider matches the process architecture. CSV is an alternative for importing punches. |
| A cutoff cannot be finalized | Check for pending or incomplete DTRs, missing wage history, negative net pay or earlier drafts. |
| Statutory amounts are missing | Verify activation, the effective month, employee coverage and payable earnings. |

See the [full user guide](USER_GUIDE.md) for detailed operator instructions, calculation rules, manual test cases and the database schema.
