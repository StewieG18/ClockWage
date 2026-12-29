using AutomaticDtr.Data;
using AutomaticDtr.Models;
using AutomaticDtr.Services;
using AutomaticDtr.UI;
using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using PdfSharp.Pdf.IO;
using Xunit;
using static AutomaticDtr.Tests.FormTest;

namespace AutomaticDtr.Tests;

public sealed class StatutoryTablesTests
{
    [Fact]
    public void SalaryCreditBracketsEcAndProvidentFundCap()
    {
        Assert.Equal((0m,0m,0m,0m), StatutoryCalculator.Sss(0));
        Assert.Equal((5000m,250m,500m,10m), StatutoryCalculator.Sss(5249.99m));
        Assert.Equal((5500m,275m,550m,10m), StatutoryCalculator.Sss(5250));
        Assert.Equal((14500m,725m,1450m,10m), StatutoryCalculator.Sss(14749.99m));
        Assert.Equal((15000m,750m,1500m,30m), StatutoryCalculator.Sss(14750));
        Assert.Equal((34500m,1725m,3450m,30m), StatutoryCalculator.Sss(34749.99m));
        Assert.Equal((35000m,1750m,3500m,30m), StatutoryCalculator.Sss(34750));
        Assert.Equal((35000m,1750m,3500m,30m), StatutoryCalculator.Sss(100000));
    }

    [Fact]
    public void HealthPremiumRoundingAndFundLimits()
    {
        Assert.Equal((250m,250m), StatutoryCalculator.PhilHealth(5000));
        Assert.Equal((250m,250.01m), StatutoryCalculator.PhilHealth(10000.20m));
        Assert.Equal((2500m,2500m), StatutoryCalculator.PhilHealth(120000));
        Assert.Equal((15m,30m), StatutoryCalculator.PagIbig(1500));
        Assert.Equal((30m,30m), StatutoryCalculator.PagIbig(1500.01m));
        Assert.Equal((200m,200m), StatutoryCalculator.PagIbig(20000));
    }

    [Fact]
    public void PublishedTablesAndAnnualTax()
    {
        Assert.Equal(0, StatutoryCalculator.Withholding(685, PayFrequency.Daily));
        Assert.Equal(61.65m, StatutoryCalculator.Withholding(1096, PayFrequency.Daily));
        Assert.Equal(6034.30m, StatutoryCalculator.Withholding(21918, PayFrequency.Daily));
        Assert.Equal(0, StatutoryCalculator.Withholding(4808, PayFrequency.Weekly));
        Assert.Equal(7740.45m, StatutoryCalculator.Withholding(38462, PayFrequency.Weekly));
        Assert.Equal(0, StatutoryCalculator.Withholding(10417, PayFrequency.SemiMonthly));
        Assert.Equal(937.50m, StatutoryCalculator.Withholding(16667, PayFrequency.SemiMonthly));
        Assert.Equal(4270.70m, StatutoryCalculator.Withholding(33333, PayFrequency.SemiMonthly));
        Assert.Equal(0, StatutoryCalculator.Withholding(20833, PayFrequency.Monthly));
        Assert.Equal(.02m, StatutoryCalculator.Withholding(20833.10m, PayFrequency.Monthly));
        Assert.Equal(1875m, StatutoryCalculator.Withholding(33333, PayFrequency.Monthly));
        Assert.Equal(8541.80m, StatutoryCalculator.Withholding(66667, PayFrequency.Monthly));
        Assert.Equal(33541.80m, StatutoryCalculator.Withholding(166667, PayFrequency.Monthly));
        Assert.Equal(183542.15m, StatutoryCalculator.Withholding(666668, PayFrequency.Monthly));
        Assert.Equal(0, StatutoryCalculator.AnnualTax(250000));
        Assert.Equal(22500, StatutoryCalculator.AnnualTax(400000));
        Assert.Equal(102500, StatutoryCalculator.AnnualTax(800000));
        Assert.Equal(402500, StatutoryCalculator.AnnualTax(2000000));
        Assert.Equal(2202500.35m, StatutoryCalculator.AnnualTax(8000001));
    }
}

public sealed class StatutoryTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("DtrTax-");
    private readonly DatabaseService db;
    private readonly OfficeSession admin;
    private readonly OfficeSession hr;
    private readonly long employee;
    private static readonly DateOnly Jan = new(2025,1,1);
    private static readonly DateOnly Mon = DtrTests.Monday;
    private static StatutoryPolicy Monthly => new() { Frequency = PayFrequency.Monthly };

    public StatutoryTests()
    {
        db = new DatabaseService(Path.Combine(folder.FullName, "statutory.db"));
        db.Initialize();
        var access = new AccessService(db);
        access.CreateFirstAdmin("Manager", "Test1!");
        admin = access.SignIn("Manager", "Test1!");
        admin.CreateAccount("Staff", "Staff2!", UserRole.HR);
        hr = access.SignIn("Staff", "Staff2!");
        employee = DtrTests.CreateEmployee(hr);
    }

    public void Dispose()
    {
        hr.Dispose();
        admin.Dispose();
        folder.Delete(true);
    }

    private long PaidDay(DateOnly date, int end = 17)
    {
        hr.CorrectDtr(hr.PreviewDtr(employee,date,date).Days.Single(), DtrAction.ReplaceTimes,
            "Verified", date.ToDateTime(new(8,0)), date.ToDateTime(new(end,0)));
        return hr.CreateCutoff(date,date);
    }

    private Payslip Slip(long p) => Assert.Single(hr.ReviewPayroll(p).Slips);
    private StatutoryResult Amounts(long p) => Assert.IsType<StatutoryResult>(Slip(p).Statutory);

    [Fact]
    public void VersionOneBackupUpgradesWithoutChangingOriginalOrManualPayslip()
    {
        var path = Path.Combine(folder.FullName,"phase6.db");
        var legacy = new DtrDatabase(path);
        using (var connection = new SqliteConnection(new SqliteConnectionStringBuilder
               { DataSource = path, Pooling = false }.ToString()))
        {
            connection.Open();
            using var stream = typeof(DtrDatabase).Assembly.GetManifestResourceStream(
                "AutomaticDtr.Data.Migrations.001_Initial.sql")!;
            using var reader = new StreamReader(stream);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = reader.ReadToEnd();
            cmd.ExecuteNonQuery();
        }
        var access = new AccessService(new DatabaseService(path));
        access.CreateFirstAdmin("OldAdmin","Old1!");
        using (var user = access.SignIn("OldAdmin","Old1!")) DtrTests.CreateEmployee(user);
        using (var connection = legacy.OpenConnection())
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = """
                INSERT INTO payroll_periods(id,starts_on,ends_on) VALUES(1,'2025-01-06','2025-01-06');
                INSERT INTO payslips VALUES(1,1,'E-041','Sofia Santos','Operations','Clerk');
                INSERT INTO payslip_lines VALUES(1,1,1,'Basic','Pay',3000000,NULL),(2,1,1,'Deduction','SSS',150000,NULL);
                UPDATE payroll_periods SET finalized_utc=CURRENT_TIMESTAMP,finalized_by=1;
                """;
            cmd.ExecuteNonQuery();
        }
        var original = File.ReadAllBytes(path);
        hr.Dispose();
        var recovery = admin.RestoreDatabase(path);
        Assert.True(File.Exists(recovery));
        Assert.True(original.SequenceEqual(File.ReadAllBytes(path)));
        Assert.Empty(folder.GetFiles("upgrade-*"));
        using var restored = new AccessService(db).SignIn("OldAdmin","Old1!");
        var pay = restored.ReviewPayroll(1);
        Assert.True(pay.Period.Locked);
        Assert.False(pay.AutomaticDeductions);
        Assert.Equal(28500,Assert.Single(pay.Slips).Net);
        Assert.True(pay.Slips[0].Items.Single(i => i.Deduct).Manual);
        legacy.Initialize();
        legacy.Initialize();
        legacy.VerifyIntegrity();
        using var upgraded = access.SignIn("OldAdmin","Old1!");
        Assert.Equal(28500,Assert.Single(upgraded.ReviewPayroll(1).Slips).Net);
    }

    [Fact]
    public void MonthlyEmployeeNetSnapshotReportsAndLock()
    {
        admin.SavePayRules(Mon, admin.PayRuleHistory()[0] with { MonthlyDivisor = 20 });
        admin.AddWage(employee, new(Mon,RateType.Monthly,30000));
        admin.SaveDeductionPolicy(Jan, Monthly);
        // Full salaried month with twenty paid weekdays, including a five-day week before the cutoff end.
        for (int i = 0; i < 26; i++)
        {
            var d = Mon.AddDays(i);
            if (d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) continue;
            hr.CorrectDtr(hr.PreviewDtr(employee,d,d).Days.Single(), DtrAction.PaidLeave, "Approved");
        }
        long period = hr.CreateCutoff(Mon, new DateOnly(2025,1,31));
        var calc = Amounts(period);
        Assert.Equal(30000, Slip(period).Gross);
        Assert.Equal(1500, calc.Sss);
        Assert.Equal(750, calc.Health);
        Assert.Equal(200, calc.Fund);
        Assert.Equal(27550, calc.Taxable);
        Assert.Equal(1007.55m, calc.Tax);
        Assert.Equal(3980, calc.EmployerTotal);
        Assert.Equal(26542.45m, Slip(period).Net);
        var lines = Slip(period).Items.Where(i => i.Automatic).ToArray();
        Assert.Equal(4, lines.Length);
        Assert.Throws<InvalidOperationException>(() => hr.RemoveAdjustment(period,employee,lines[0]));
        hr.FinalizePayroll(hr.ReviewPayroll(period));
        db.Initialize();
        Assert.Equal(calc, Amounts(period));
        Assert.Equal(4, Slip(period).Items.Count(i => i.Automatic));
        Assert.Equal(26542.45m, Slip(period).Net);
        Assert.Throws<InvalidOperationException>(() => admin.SaveDeductionPolicy(Jan, Monthly));
        var report = hr.PayslipReport(period,employee);
        using var xls = new MemoryStream();
        ExcelReport.Write(report,xls);
        xls.Position = 0;
        using var workbook = new XLWorkbook(xls);
        var sheet = workbook.Worksheet(1);
        foreach (var charge in lines)
        {
            var cell = Assert.Single(sheet.Column(2).CellsUsed(), c => c.GetString() == charge.Description);
            Assert.Equal(charge.Amount, sheet.Cell(cell.Address.RowNumber,4).GetValue<decimal>());
        }
        using var pdf = new MemoryStream();
        new ReportPages(report).Pdf(pdf);
        pdf.Position = 0;
        using var pages = PdfReader.Open(pdf,PdfDocumentOpenMode.Import);
        Assert.True(pages.PageCount > 0);
        if (Environment.GetEnvironmentVariable("DTR_TEST_PREVIEW") == "1")
        {
            File.WriteAllBytes(Path.Combine(AppContext.BaseDirectory,"statutory-slip.pdf"),pdf.ToArray());
            File.WriteAllBytes(Path.Combine(AppContext.BaseDirectory,"statutory-slip.xlsx"),xls.ToArray());
        }
        using var connection = new DtrDatabase(db.FilePath).OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT tax_centavos FROM statutory_results";
        Assert.Equal(100755L,cmd.ExecuteScalar());
        cmd.CommandText = "DELETE FROM statutory_results";
        Assert.Equal(19,Assert.Throws<SqliteException>(() => cmd.ExecuteNonQuery()).SqliteErrorCode);
    }

    [Fact]
    public void TwoCutoffsReconcileAndNextMonthRestarts()
    {
        admin.SaveDeductionPolicy(Jan,new StatutoryPolicy());
        admin.SaveDeductionProfile(employee,Jan,new() { Basic = 30000 });
        admin.AddWage(employee,new(Mon,RateType.Daily,15000));
        var one = PaidDay(Mon);
        var two = PaidDay(Mon.AddDays(14));
        Assert.Contains("date order",Slip(two).Problem);
        Assert.Throws<InvalidOperationException>(() => hr.FinalizePayroll(hr.ReviewPayroll(two)));
        var a = Amounts(one);
        Assert.Equal((750m,375m,100m,503.70m),(a.Sss,a.Health,a.Fund,a.Tax));
        hr.FinalizePayroll(hr.ReviewPayroll(one));
        hr.AddAdjustment(two,employee,"Allowance","Transport",5000);
        var b = Amounts(two);
        Assert.Equal(35000,b.MonthCompensation);
        Assert.Equal((1000m,375m,100m),(b.Sss,b.Health,b.Fund));
        Assert.Equal(1750,a.Sss+b.Sss);
        Assert.Equal(30,a.EmployerEc+b.EmployerEc);
        Assert.Equal(a.Taxable+b.Taxable,b.YearTaxable);
        Assert.Equal(a.Tax,b.PriorTax);
        hr.FinalizePayroll(hr.ReviewPayroll(two));
        var three = PaidDay(Mon.AddDays(28));
        var c = Amounts(three);
        Assert.Equal(15000,c.MonthCompensation);
        Assert.Equal(750,c.Sss);
        Assert.Equal(a.Tax+b.Tax,c.PriorTax);
        var older = PaidDay(Mon.AddDays(3));
        Assert.Contains("date order",Slip(older).Problem);
    }

    [Fact]
    public void ManualSwitchDuplicateGuardAndHrPermissions()
    {
        admin.AddWage(employee,new(Mon,RateType.Daily,15000));
        long p = PaidDay(Mon);
        hr.AddAdjustment(p, employee, "Deduction", "Pag-IBIG contribution", 200);
        Assert.Null(Slip(p).Statutory);
        Assert.Throws<UnauthorizedAccessException>(() => hr.SaveDeductionPolicy(Jan,Monthly));
        Assert.Throws<UnauthorizedAccessException>(() => hr.SaveDeductionProfile(employee,Jan,new()));
        Assert.Throws<UnauthorizedAccessException>(() =>
            hr.AddAdjustment(p, employee, "Allowance", "Uniform", 100, exemptTax:true));
        Assert.Throws<ArgumentException>(() => admin.SaveDeductionPolicy(Jan,Monthly with { DaysPerYear = 0 }));
        Assert.Throws<ArgumentException>(() => admin.SaveDeductionProfile(employee,Jan,new() { Basic = 1000.001m }));
        admin.SaveDeductionPolicy(Jan,Monthly);
        Assert.Contains("manual",Slip(p).Problem);
        Assert.Throws<ArgumentException>(() => hr.AddAdjustment(p,employee,"Deduction","SSS",200));
        hr.RemoveAdjustment(p,employee,Assert.Single(Slip(p).Items,i => i.Manual));
        var before = hr.ReviewPayroll(p);
        admin.SaveDeductionProfile(employee,Jan,new() { Basic = 30000 });
        Assert.Throws<InvalidOperationException>(() => hr.FinalizePayroll(before));
        Assert.False(hr.ReviewPayroll(p).Period.Locked);
        hr.FinalizePayroll(hr.ReviewPayroll(p));
        Assert.Throws<InvalidOperationException>(() => admin.SaveDeductionProfile(employee,Jan,new()));
        Assert.Equal(30000,Amounts(p).MonthlyBasic);
    }

    [Fact]
    public void OpeningBalancesForManualPayrollAndAnnualRefund()
    {
        admin.AddWage(employee,new(Mon,RateType.Daily,30000));
        var p = PaidDay(Mon);
        hr.AddAdjustment(p,employee,"Deduction","Tax",1000);
        hr.FinalizePayroll(hr.ReviewPayroll(p));
        var feb = Jan.AddMonths(1);
        admin.SaveDeductionPolicy(feb,Monthly);
        var date = Mon.AddDays(28);
        var second = PaidDay(date);
        Assert.Contains("opening",Slip(second).Problem);
        admin.SaveDeductionProfile(employee,feb,new() { Basic = 30000, OpeningPeriods = 1,
            OpeningTaxable = 30000, OpeningTax = 1000, FinalPay = date.ToDateTime(TimeOnly.MinValue) });
        var result = Amounts(second);
        Assert.Equal("Annual",result.Method);
        Assert.Equal(57550,result.YearTaxable);
        Assert.Equal(-1000,result.Tax);
        Assert.Equal(28550,Slip(second).Net);
        Assert.Equal(30000,Slip(second).Gross);
        Assert.Contains(Slip(second).Items,i => i.Refund && i.Description.Contains("refund"));
        hr.FinalizePayroll(hr.ReviewPayroll(second));
        Assert.Equal(30000,Slip(second).Gross);
        Assert.Equal(1450,Slip(second).Deductions);
        Assert.Contains(hr.PayslipReport(second,employee).Rows,r => r[3] is -1000m);
        Assert.Equal(result,Amounts(second));
        Assert.Null(Slip(p).Statutory);
        Assert.Equal(29000,Slip(p).Net);
        Assert.Contains("final pay",Slip(PaidDay(date.AddDays(7))).Problem);
        var next = hr.DeductionProfile(employee,Jan.AddYears(1));
        Assert.Equal(0,next.OpeningTax);
        Assert.Null(next.FinalPay);
        Assert.Equal(30000,next.Basic);
    }

    [Fact]
    public void OvertimeAndAllowancesUseSeparateBases()
    {
        admin.AddWage(employee,new(Mon,RateType.Hourly,100));
        admin.SaveDeductionPolicy(Jan,Monthly);
        long p = PaidDay(Mon,19);
        admin.AddAdjustment(p,employee,"Allowance","Reimbursement",500,exemptTax:true,exemptSss:true);
        hr.AddAdjustment(p,employee,"Allowance","Transport",1000);
        hr.AddAdjustment(p,employee,"Deduction","Loan",100);
        var r = Amounts(p);
        Assert.Equal(20800,r.MonthlyBasic);
        Assert.Equal(2050,r.Compensation);
        Assert.Equal(1080,r.Taxable);
        Assert.Equal("Cumulative",r.Method);
        admin.SaveDeductionProfile(employee,Jan,new() { MinimumWage=true, FundSalary=1500, Health=false });
        var exempt = Amounts(p);
        Assert.Equal(0,exempt.Health);
        Assert.Equal(15,exempt.Fund);
        Assert.Equal(735,exempt.Taxable);
        Assert.Equal(2050,exempt.Compensation);
    }

    [Fact]
    public void PriorEmploymentAverageAndYearEndReconciliation()
    {
        admin.AddWage(employee,new(Mon,RateType.Daily,30000));
        admin.SaveDeductionPolicy(Jan,Monthly);
        admin.SaveDeductionProfile(employee,Jan,new() { Basic=30000, OpeningPeriods=10,
            OpeningTaxable=302450, OpeningTax=13000 });
        var p = PaidDay(new DateOnly(2025,11,3));
        var calc = Amounts(p);
        Assert.Equal("Cumulative",calc.Method);
        Assert.Equal(330000,calc.YearTaxable);
        Assert.Equal(2125.55m,calc.Tax);
        hr.FinalizePayroll(hr.ReviewPayroll(p));
        var last = PaidDay(new DateOnly(2025,12,31));
        Assert.Equal("Annual",Amounts(last).Method);
        Assert.Equal(16132.50m,Amounts(last).Tax+calc.Tax+13000);
    }

    [Fact]
    public void EarlyDecemberCloseAndLoanDoNotDuplicatePremiums()
    {
        admin.SaveDeductionPolicy(Jan,Monthly with { DecemberClose=23 });
        admin.AddWage(employee,new(Mon,RateType.Daily,30000));
        admin.SaveDeductionProfile(employee,Jan,new() { Basic=30000 });
        long p = PaidDay(new DateOnly(2025,12,23));
        hr.AddAdjustment(p,employee,"Deduction","Pag-IBIG housing loan",2000);
        Assert.Equal("Annual",Amounts(p).Method);
        Assert.Equal(0,Amounts(p).Tax);
        Assert.Equal(25550,Slip(p).Net);
        hr.FinalizePayroll(hr.ReviewPayroll(p));
        var later = PaidDay(new DateOnly(2025,12,29));
        Assert.False(Slip(later).Ready);
    }

    [Fact]
    public void TerminationAfterFirstPayAllowsClosingDateOnly()
    {
        admin.SaveDeductionPolicy(Jan,new());
        admin.AddWage(employee,new(Mon,RateType.Daily,15000));
        admin.SaveDeductionProfile(employee,Jan,new() { Basic=30000 });
        long one = PaidDay(Mon);
        hr.FinalizePayroll(hr.ReviewPayroll(one));
        var sameCycle = PaidDay(Mon.AddDays(1));
        Assert.Contains("pay cycle",Slip(sameCycle).Problem);
        hr.RemoveFromDraft(sameCycle,null);
        long two = PaidDay(Mon.AddDays(14));
        var profile = admin.DeductionProfile(employee,Jan);
        profile.FinalPay=Mon.AddDays(14).ToDateTime(TimeOnly.MinValue);
        Assert.Throws<InvalidOperationException>(() => admin.SaveDeductionProfile(employee,Jan,profile with { Health=false }));
        admin.SaveDeductionProfile(employee,Jan,profile);
        Assert.Equal("Annual",Amounts(two).Method);
        Assert.Equal(-Amounts(one).Tax,Amounts(two).Tax);
        Assert.Equal(375,Amounts(two).Health);
        Assert.Equal(375,Amounts(one).Health);
    }

    [Fact]
    public void NoPayHasNoChargesAndNegativeNetCannotLock()
    {
        admin.AddWage(employee,new(Mon,RateType.Daily,300));
        admin.SaveDeductionPolicy(Jan,Monthly);
        long p = hr.CreateCutoff(Mon,Mon);
        Assert.Equal(0,Amounts(p).EmployeeTotal);
        Assert.Equal(0,Amounts(p).EmployerTotal);
        hr.CorrectDtr(hr.PreviewDtr(employee,Mon,Mon).Days.Single(),DtrAction.PaidLeave,"Verified");
        Assert.True(Slip(p).Net < 0);
        Assert.Throws<InvalidOperationException>(() => hr.FinalizePayroll(hr.ReviewPayroll(p)));
    }

    [Fact]
    public Task SetupReviewAndReadOnlyBreakdown() => RunDesktop(_ =>
    {
        admin.AddWage(employee,new(Mon,RateType.Daily,30000));
        long p = PaidDay(Mon);
        using var payroll = new PayrollForm(admin);
        OpenHidden(payroll);
        var button = Get<Button>(payroll,"statutory");
        ClickDialog<StatutoryForm>(button, form =>
        {
            var values = Get<PropertyGrid>(form,"values");
            var policy = Assert.IsType<StatutoryPolicy>(values.SelectedObject);
            policy.Frequency = PayFrequency.Monthly;
            policy.DaysPerYear = 12;
            values.Refresh();
            Snapshot(form,"statutory-setup");
            Get<Button>(form,"save").PerformClick();
            Assert.Equal(DialogResult.OK,form.DialogResult);
        });
        Assert.Equal(26542.45m, Slip(p).Net);
        Snapshot(payroll,"statutory-payroll");
        ClickDialog<StatutoryForm>(button,form =>
        {
            Assert.Equal(10,Get<DataGridView>(form,"breakdown").RowCount);
            Get<ComboBox>(form,"mode").SelectedIndex=1;
            var profile = Assert.IsType<StatutoryProfile>(Get<PropertyGrid>(form,"values").SelectedObject);
            profile.Basic=30000;
            Snapshot(form,"statutory-employee");
            Get<Button>(form,"save").PerformClick();
        });
        Assert.Equal(30000,hr.DeductionProfile(employee,Mon).Basic);
        hr.FinalizePayroll(hr.ReviewPayroll(p));
        using var read = new PayrollForm(hr);
        OpenHidden(read);
        ClickDialog<StatutoryForm>(Get<Button>(read,"statutory"),form =>
        {
            var grid = Get<DataGridView>(form,"breakdown");
            Assert.Equal("1,007.55",grid.Rows[9].Cells[3].Value);
            Snapshot(form,"statutory-detail");
            Get<ComboBox>(form,"mode").SelectedIndex=0;
            Assert.False(Get<Button>(form,"save").Visible);
            Assert.False(Get<PropertyGrid>(form,"values").Enabled);
        });
    });
}
