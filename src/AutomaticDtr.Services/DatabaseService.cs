using AutomaticDtr.Data;

namespace AutomaticDtr.Services;

public sealed class DatabaseService
{
    private readonly DtrDatabase database;
    public string FilePath => database.FilePath;
    public int Version => DtrDatabase.SchemaVersion;

    public DatabaseService(string filePath) => database = new DtrDatabase(filePath);

    public static DatabaseService ForCurrentUser() => new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Automatic DTR", "automatic-dtr.db"));

    public IReadOnlyList<FieldInfo> Initialize()
    {
        database.Initialize();
        return database.ReadSchema().Select(column => new FieldInfo(
            AreaFor(column.Table), column.Table, column.Name, column.DataType,
            column.Required ? "No" : "Yes",
            column.PrimaryKeyOrder > 0 ? $"PK {column.PrimaryKeyOrder}" : "",
            column.References)).ToArray();
    }

    public Task VerifyAsync() => Task.Run(database.VerifyIntegrity);

    private static string AreaFor(string table) => table switch
    {
        "users" or "audit_log" => "Access and audit",
        "departments" or "shifts" or "shift_breaks" or "employees"
            or "employee_assignments" or "wage_history" => "Employees",
        "import_profiles" or "import_batches" or "import_rejections" or "raw_punches" => "Imports",
        "calendar_days" or "leave_days" => "Calendar",
        "dtr_corrections" or "daily_time_records" => "Daily time records",
        "statutory_policies" or "statutory_profiles" or "statutory_results" => "Payroll",
        "pay_rules" or "payroll_periods" or "payslips" or "payslip_lines" or "cash_advances" => "Payroll",
        _ => "Other"
    };
}

public sealed record FieldInfo(string Area, string Table, string Column, string Type,
    string Nullable, string Key, string References);
