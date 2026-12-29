using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class StatutoryForm : Form
{
    private readonly OfficeSession session;
    private readonly Payslip? slip;
    private readonly Cutoff? period;
    private DateOnly Month => new(effective.Value.Year, effective.Value.Month, 1);

    public StatutoryForm(OfficeSession session, Cutoff? period, Payslip? slip)
    {
        InitializeComponent();
        this.session = session;
        this.period = period;
        this.slip = slip;
        Text = "Statutory deductions | Automatic DTR";
        who.Text = slip?.Employee.ToString() ?? "Company payroll";
        var date = period?.Through ?? OfficeSession.Today;
        effective.Value = new DateTime(date.Year, date.Month, 1);
        access.Text = session.IsAdmin ? "Admin" : "HR   ·   Read only";
        mode.Items.AddRange(["Company settings", "Employee settings", "Calculation"]);
        Ui.Grid(breakdown, ("Item", 154), ("Basis", 236), ("Base (PHP)", 108),
            ("Employee", 112), ("Employer", 110));
        for (int i = 2; i < 5; i++)
            breakdown.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        mode.SelectedIndexChanged += (_, _) => RefreshView();
        effective.ValueChanged += (_, _) => RefreshView();
        save.Click += (_, _) => SaveVersion();
        mode.SelectedIndex = slip?.Statutory != null ? 2 : 0;
    }

    private void RefreshView()
    {
        message.Text = "";
        bool calculation = mode.SelectedIndex == 2;
        bool company = mode.SelectedIndex == 0;
        breakdown.Visible = calculation;
        values.Visible = !calculation;
        effective.Enabled = !calculation;
        values.Enabled = session.IsAdmin;
        save.Visible = !calculation && session.IsAdmin;
        save.Enabled = false;
        values.SelectedObject = null;
        try
        {
            if (calculation)
            {
                ShowCalculation();
                return;
            }
            if (company)
            {
                var policy = session.DeductionPolicy(Month);
                status.Text = policy == null ? "Manual deductions. An Admin can activate automatic deductions for this month."
                    : $"Automatic deductions    ·    Company settings #{policy.Id} effective {policy.From:MMMM yyyy}";
                values.SelectedObject = policy ?? new StatutoryPolicy();
                explain.Text = "For private-sector employees. Confirm the pay cycle and paid days before activation. " +
                    "Each cutoff end is treated as the pay date. A saved version applies to all employees from the selected month.";
                save.Text = policy == null ? "&Activate" : "&Save settings";
            }
            else
            {
                status.Text = "Select an employee in Payroll to review individual coverage.";
                explain.Text = "";
                if (slip == null) return;
                var profile = session.DeductionProfile(slip.Employee.Id, Month);
                status.Text = profile.Id == 0 ? "Standard coverage    ·    No individual overrides"
                    : $"Employee settings #{profile.Id}    ·    Effective {profile.From:MMMM yyyy}";
                values.SelectedObject = profile;
                explain.Text = "Opening amounts cover earlier pay in the selected year, including previous employers. " +
                    "Enter the last pay date for termination. Leave optional salary bases blank for the wage equivalent.";
                save.Text = "&Save settings";
            }
            save.Enabled = session.IsAdmin;
        }
        catch (Exception ex) { message.Text = ex.Message; }
    }

    private void SaveVersion()
    {
        try
        {
            if (values.SelectedObject is StatutoryPolicy policy)
                session.SaveDeductionPolicy(Month, policy);
            else if (values.SelectedObject is StatutoryProfile profile && slip != null)
                session.SaveDeductionProfile(slip.Employee.Id, Month, profile);
            else return;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { message.Text = ex.Message; }
    }

    private void ShowCalculation()
    {
        breakdown.Rows.Clear();
        if (slip?.Statutory is not { } r || period == null)
        {
            status.Text = "No automatic calculation for this selection.";
            explain.Text = slip is { Ready: false } ? slip.Problem :
                "Select a payslip in an active month. Finalized manual payroll stays unchanged.";
            return;
        }
        status.Text = $"{period.Through:dd MMM yyyy}    ·    {(period.Locked ? "Finalized" : "Draft")}    ·    " +
            $"Employee share PHP {Ui.Php(r.EmployeeTotal)}    ·    Employer share PHP {Ui.Php(r.EmployerTotal)}";
        void Row(string line, string note, decimal? basis, decimal? ee = null, decimal? er = null)
        {
            static string Value(decimal? n) => n.HasValue ? Ui.Php(n.Value) : "";
            Ui.AddRow(breakdown, line, line, note, Value(basis), Value(ee), Value(er));
        }
        Row("SSS earnings", "Current cutoff", r.Compensation);
        Row("SSS earnings", "Month to date", r.MonthCompensation);
        Row("SSS", "Monthly salary credit", r.SalaryCredit, r.Sss, r.EmployerSss);
        Row("EC", "Employer only", null, null, r.EmployerEc);
        Row("PhilHealth", "Monthly basic before limits", r.MonthlyBasic, r.Health, r.EmployerHealth);
        Row("Pag-IBIG", "Fund salary before limit", r.FundSalary, r.Fund, r.EmployerFund);
        Row("Taxable income", "Current cutoff", r.Taxable);
        Row("Taxable income", "Year to date", r.YearTaxable);
        Row("Prior income tax", "Withheld before this cutoff", r.PriorTax);
        Row(r.Tax < 0 ? "Tax refund" : "Withholding tax", r.Method, null, r.Tax);
        explain.Text = $"Amounts in PHP for this cutoff after prior collections. Only the employee column affects net pay. " +
            $"Negative tax is a refund. Company settings #{r.PolicyId}    ·    " +
            (r.ProfileId.HasValue ? $"Employee settings #{r.ProfileId}" : "Standard coverage");
    }
}
