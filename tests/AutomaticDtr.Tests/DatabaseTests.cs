using AutomaticDtr.Data;
using AutomaticDtr.Services;
using Microsoft.Data.Sqlite;
using Xunit;

namespace AutomaticDtr.Tests;

public sealed class DatabaseTests : IDisposable
{
    private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory("AutomaticDtr-");
    private readonly DtrDatabase database;
    private readonly SqliteConnection connection;

    public DatabaseTests()
    {
        database = new DtrDatabase(Path.Combine(directory.FullName, "test; database.db"));
        database.Initialize();
        connection = database.OpenConnection();
    }

    public void Dispose()
    {
        connection.Dispose();
        directory.Delete(recursive: true);
    }

    private SqliteCommand Command(string sql, params object[] args)
    {
        var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        for (var i = 0; i < args.Length; i++)
            cmd.Parameters.AddWithValue($"$p{i}", args[i]);
        return cmd;
    }

    private void Execute(string sql, params object[] args)
    {
        using var cmd = Command(sql, args);
        cmd.ExecuteNonQuery();
    }

    private long Number(string sql, params object[] args)
    {
        using var cmd = Command(sql, args);
        return Assert.IsType<long>(cmd.ExecuteScalar());
    }

    private void Reject(string sql, params object[] args)
    {
        var error = Assert.Throws<SqliteException>(() => Execute(sql, args));
        Assert.Equal(19, error.SqliteErrorCode); // SQLITE_CONSTRAINT, not a syntax error
    }

    private void AddStaff()
    {
        Execute("""
            INSERT INTO users(id, username, password_hash, role) VALUES
              (1, 'admin-test', $p0, 'Admin'), (2, 'hr-test', $p0, 'HR');
            INSERT INTO employees(id, employee_no, biometric_user_id, full_name)
              VALUES (1, 'E-0001', '0001', $p1);
            """, "test-only-unusable-hash", "O'Brien");
    }

    [Fact]
    public async Task StartupIsRepeatableAndExposesOnlySchemaMetadata()
    {
        Assert.Equal(0, Number("SELECT count(*) FROM users"));
        AddStaff();
        var service = new DatabaseService(database.FilePath);
        var fields = service.Initialize();
        Assert.Equal(24, fields.Select(field => field.Table).Distinct().Count());
        Assert.DoesNotContain(fields, field => field.Area == "Other");
        Assert.Contains(fields, field => field.Table == "wage_history" &&
            field.Column == "employee_id" && field.References == "employees.id");
        Assert.DoesNotContain(fields, field => field.Type == "BLOB" || field.Column.Contains("template"));
        Assert.Equal(1, Number("SELECT count(*) FROM employees WHERE full_name = $p0", "O'Brien"));
        Assert.Equal(1, Number("SELECT count(*) FROM pay_rules"));
        Assert.Equal(service.Version, Number("PRAGMA user_version"));
        Assert.Equal(1, Number("PRAGMA foreign_keys"));
        Assert.Equal(1, Number("PRAGMA recursive_triggers"));
        await service.VerifyAsync();
    }

    [Fact]
    public void RejectsUnrelatedOrNewerDatabasesWithoutOverwritingThem()
    {
        var other = new DtrDatabase(Path.Combine(directory.FullName, "other.db"));
        using var external = new SqliteConnection(new SqliteConnectionStringBuilder
            { DataSource = other.FilePath, Pooling = false }.ToString());
        external.Open();
        using var cmd = external.CreateCommand();
        cmd.CommandText = "CREATE TABLE existing(data TEXT); INSERT INTO existing VALUES ('keep');";
        cmd.ExecuteNonQuery();
        Assert.Throws<InvalidDataException>(other.Initialize);
        cmd.CommandText = "SELECT data FROM existing";
        Assert.Equal("keep", cmd.ExecuteScalar());
        Execute("PRAGMA user_version = 99;");
        Assert.Throws<InvalidDataException>(database.Initialize);
        Assert.Equal(99, Number("PRAGMA user_version"));
    }

    [Fact]
    public void SeedsOnlyTheSpecifiedRules()
    {
        Assert.Equal(1, Number("""
            SELECT count(*) FROM pay_rules WHERE standard_minutes = 480 AND ordinary_bp = 10000
              AND rest_bp = 13000 AND special_bp = 13000 AND special_rest_bp = 15000
              AND regular_holiday_bp = 20000 AND regular_holiday_rest_bp = 26000 AND double_pay_bp = 20000
              AND unworked_regular_bp = 10000 AND require_preceding_workday = 1 AND paid_leave_qualifies = 1
              AND unworked_special_bp = 0 AND unworked_no_work_bp = 0 AND ordinary_ot_bp = 12500
              AND premium_ot_bp = 13000 AND night_extra_bp = 1000 AND night_start_minute = 1320
              AND night_end_minute = 360 AND half_day_minutes IS NULL AND half_day_pay_bp IS NULL
              AND monthly_divisor_hundredths IS NULL
            """));
    }

    [Fact]
    public void RejectsInvalidRolesDuplicateIdsAndUnauthorizedWages()
    {
        AddStaff();
        Reject("INSERT INTO users(username,password_hash,role) VALUES ('test','invalid','Manager')");
        Reject("INSERT INTO employees(employee_no,biometric_user_id,full_name) VALUES ('E-2','0001','Test')");
        const string addWage = """
            INSERT INTO wage_history(employee_id,effective_from,rate_type,rate_centavos,created_by)
            VALUES (1,$p0,'Daily',$p1,$p2)
            """;
        Reject(addWage, "2026-01-01", 50000, 2);
        Reject(addWage, "2026-02-30", 50000, 1);
        Reject(addWage, "2026-01-01", 123.45, 1);
        Execute(addWage, "2026-01-01", 50000, 1);
        Execute(addWage, "2026-03-01", 55000, 1);
        Assert.Equal(50000, Number("""
            SELECT rate_centavos FROM wage_history WHERE employee_id = $p0 AND effective_from <= $p1
            ORDER BY effective_from DESC, id DESC LIMIT 1
            """, 1, "2026-02-01"));
        Reject("UPDATE wage_history SET rate_centavos=1");
        Reject("DELETE FROM wage_history");
        Execute("UPDATE users SET is_active=0 WHERE id=1");
        Reject(addWage, "2026-04-01", 60000, 1);
    }

    [Fact]
    public void RuleChangesRequireAnActiveAdminAndPreserveHistory()
    {
        AddStaff();
        const string addVersion = """
            INSERT INTO pay_rules SELECT NULL, $p0, standard_minutes, ordinary_bp, rest_bp, special_bp,
                special_rest_bp, regular_holiday_bp, regular_holiday_rest_bp, double_pay_bp, unworked_regular_bp,
                require_preceding_workday, paid_leave_qualifies, unworked_special_bp, unworked_no_work_bp,
                ordinary_ot_bp, premium_ot_bp, night_extra_bp, night_start_minute, night_end_minute,
                240, 5000, monthly_divisor_hundredths, $p1, CURRENT_TIMESTAMP FROM pay_rules WHERE id = 1
            """;
        Reject(addVersion, "2026-01-01", 2);
        Reject(addVersion, "2026-01-01", DBNull.Value);
        Execute(addVersion, "2026-01-01", 1);
        Reject("UPDATE pay_rules SET ordinary_bp = 0");
        Reject("DELETE FROM pay_rules");
        Assert.Equal(2, Number("SELECT count(*) FROM pay_rules"));
    }

    [Fact]
    public void ConvertsExactCentavosWithoutFloatingPointOrTruncation()
    {
        Assert.Equal(12345678901L, Money.ToCentavos(123456789.01m));
        Assert.Equal(123456789.01m, Money.ToPesos(12345678901L));
        Assert.Equal(long.MaxValue, Money.ToCentavos(Money.ToPesos(long.MaxValue)));
        Assert.Throws<ArgumentException>(() => Money.ToCentavos(1.001m));
        Assert.Throws<OverflowException>(() => Money.ToCentavos(decimal.MaxValue));
    }

    [Fact]
    public void PunchesAreImmutableAndDeduplicatedAcrossImports()
    {
        AddStaff();
        Execute("""
            INSERT INTO import_batches(id,file_name,format,imported_by)
            VALUES (1,'day1.dat','DAT',2), (2,'week.xlsx','XLSX',2)
            """);
        const string punch = """
            INSERT INTO raw_punches(batch_id,source_row,employee_id,biometric_user_id,punched_at)
            VALUES ($p0,1,1,$p1,'2026-01-10 20:00:00')
            ON CONFLICT(biometric_user_id,punched_at) DO NOTHING
            """;
        Execute(punch, 1, "0001");
        Reject(punch, 2, "1");
        Execute(punch, 2, "0001");
        Assert.Equal(0, Number("SELECT changes()"));
        Reject("UPDATE raw_punches SET direction = 'In'");
        Reject("DELETE FROM raw_punches");
        Reject("""
            INSERT OR REPLACE INTO raw_punches(batch_id,source_row,employee_id,biometric_user_id,punched_at,direction)
            VALUES (2,1,1,'0001','2026-01-10 20:00:00','Out')
            """);
        Assert.Equal(1, Number("SELECT batch_id FROM raw_punches"));
    }

    [Fact]
    public void OvernightCorrectionsAndAuditHistoryAreAppendOnly()
    {
        AddStaff();
        Execute("""
            INSERT INTO shifts(id,name,start_minute,end_minute,grace_minutes) VALUES (1,'Night',1200,300,5);
            INSERT INTO shift_breaks(shift_id,offset_minutes,duration_minutes) VALUES (1,240,60);
            """);
        const string correction = """
            INSERT INTO dtr_corrections(employee_id,work_date,time_in,time_out,reason,corrected_by)
            VALUES (1,'2026-01-10','2026-01-10 20:00:00',$p0,$p1,2)
            """;
        Reject(correction, "2026-01-11 05:00:00", "  \t\r\n");
        Reject(correction, "2026-01-10 05:00:00", "Wrong date");
        Execute(correction, "2026-01-11 05:00:00", "Verified missing out punch");
        Reject("UPDATE dtr_corrections SET reason = 'Edited'");
        Reject("DELETE FROM dtr_corrections");
        Execute("""
            INSERT INTO audit_log(actor_id,action,entity_type,entity_key,summary)
            VALUES (2,'Correct','DTR','1','Recorded missing out punch')
            """);
        Reject("UPDATE audit_log SET summary='Edited'");
        Reject("DELETE FROM audit_log");
    }

    [Fact]
    public void CalendarSupportsGlobalAndDepartmentEntriesWithoutAmbiguousDuplicates()
    {
        AddStaff();
        Execute("INSERT INTO departments(id,name) VALUES (1,'Sales'), (2,'Accounts')");
        const string addDay = """
            INSERT INTO calendar_days(work_date,department_id,day_type,changed_by)
            VALUES ('2026-01-01',$p0,$p1,2)
            """;
        Execute(addDay, DBNull.Value, "Regular Holiday");
        Execute(addDay, 1, "Half Day");
        Execute(addDay, 2, "Ordinary");
        Reject(addDay, 1, "No Work");
        Reject(addDay, DBNull.Value, "Special Non-Working");
        Reject(addDay, 99, "Double Pay");
        Assert.Equal(3, Number("SELECT count(*) FROM calendar_days"));
    }

    [Fact]
    public void FinalizationLocksPayslipsLinesDaysCorrectionsAndRepayments()
    {
        AddStaff();
        Execute("""
            INSERT INTO wage_history(id,employee_id,effective_from,rate_type,rate_centavos,created_by)
            VALUES (1,1,'2026-01-01','Daily',60000,1);
            INSERT INTO payroll_periods(id,starts_on,ends_on)
            VALUES (1,'2026-01-01','2026-01-15'), (2,'2026-01-16','2026-01-31');
            INSERT INTO payslips(period_id,employee_id,employee_no,full_name,department_name,position)
            VALUES (1,1,'E-0001','Test','Sales','Clerk'), (2,1,'E-0001','Test','Sales','Clerk');
            INSERT INTO daily_time_records(employee_id,work_date,period_id,wage_id,pay_rules_id,day_type,
                is_rest_day,status,time_in,time_out,worked_minutes,break_minutes)
            VALUES (1,'2026-01-15',1,1,1,'Ordinary',0,'Present','2026-01-15 20:00:00','2026-01-16 05:00:00',480,60);
            INSERT INTO cash_advances(id,employee_id,issued_on,amount_centavos,issued_by)
            VALUES (1,1,'2026-01-05',20000,2);
            INSERT INTO payslip_lines(id,period_id,employee_id,category,description,amount_centavos,advance_id) VALUES
              (1,1,1,'Basic','Daily wages',60000,NULL), (2,1,1,'Allowance','Meal',5000,NULL),
              (3,1,1,'Deduction','Contribution',3000,NULL), (4,1,1,'Advance Repayment','Installment',10000,1),
              (5,2,1,'Allowance','Meal',5000,NULL);
            """);
        Assert.Equal(52000, Number("SELECT net_centavos FROM payslip_totals WHERE period_id=1"));
        Reject("UPDATE daily_time_records SET work_date='2026-01-16'");
        Reject("UPDATE payroll_periods SET ends_on='2026-01-14' WHERE id=1");
        Reject("UPDATE payslip_lines SET amount_centavos=20001 WHERE id=4");
        Execute("INSERT INTO leave_days VALUES (1,'2026-01-02',1,2)");
        Execute("UPDATE daily_time_records SET period_id=NULL");
        Reject("UPDATE payroll_periods SET finalized_by=1, finalized_utc=CURRENT_TIMESTAMP WHERE id=1");
        Execute("UPDATE daily_time_records SET period_id=1");
        Execute("UPDATE payroll_periods SET finalized_by=1, finalized_utc=CURRENT_TIMESTAMP WHERE id=1");
        Reject("UPDATE payroll_periods SET finalized_by=NULL, finalized_utc=NULL WHERE id=1");
        Reject("DELETE FROM payroll_periods WHERE id=1");
        Reject("UPDATE payslips SET full_name='Changed' WHERE period_id=1");
        Reject("DELETE FROM payslips WHERE period_id=1");
        Reject("UPDATE payslip_lines SET period_id=2 WHERE id=1");
        Reject("UPDATE payslip_lines SET period_id=1 WHERE id=5");
        Reject("DELETE FROM payslip_lines WHERE id=1");
        Reject("INSERT INTO payslip_lines(id,period_id,employee_id,category,description,amount_centavos,advance_id) VALUES (6,1,1,'Allowance','Meal',1000,NULL)");
        Reject("UPDATE cash_advances SET amount_centavos=30000");
        Reject("UPDATE daily_time_records SET period_id=NULL");
        Reject("DELETE FROM daily_time_records");
        Reject("UPDATE leave_days SET is_paid=0");
        Reject("DELETE FROM leave_days");
        Reject("INSERT INTO leave_days VALUES (1,'2026-01-04',0,2)");
        const string addDay = """
            INSERT INTO daily_time_records(employee_id,work_date,pay_rules_id,day_type,is_rest_day,status)
            VALUES (1,$p0,1,'Ordinary',0,'Absent')
            """;
        Reject(addDay, "2026-01-03");
        Execute(addDay, "2026-01-16");
        Reject("UPDATE daily_time_records SET work_date='2026-01-03' WHERE period_id IS NULL");
        Reject("INSERT INTO dtr_corrections(employee_id,work_date,reason,corrected_by) VALUES (1,'2026-01-15','Change',2)");
        Execute("UPDATE payslip_lines SET amount_centavos=4000 WHERE id=5");
        Assert.Equal(4000, Number("SELECT net_centavos FROM payslip_totals WHERE period_id=2"));
        database.VerifyIntegrity();
    }
}
