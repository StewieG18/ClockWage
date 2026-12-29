using System.Globalization;
using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class PayItemForm : Form
{
    public PayItemForm(OfficeSession session, Cutoff period, Payee employee, bool issue)
    {
        InitializeComponent();
        exemptTax.Visible = exemptSss.Visible = supplementary.Visible = false;
        who.Text = $"{employee}    ·    {period.From:dd MMM} – {period.Through:dd MMM yyyy}";
        if (issue)
        {
            title.Text = "Issue cash advance";
            kind.Items.Add("Cash advance");
            kind.Enabled = reference.Visible = description.Enabled = false;
            refLabel.Text = "&Issued on";
            issued.Value = OfficeSession.Today.ToDateTime(TimeOnly.MinValue);
            hint.Text = "Issuing an advance creates a balance. Add repayments to the relevant cutoff separately.";
        }
        else
        {
            issued.Visible = false;
            kind.Items.AddRange(["Allowance", "Deduction", "Advance Repayment"]);
            reference.Items.AddRange(session.Advances(employee.Id)
                .Where(a => a.Remaining > 0 && a.Issued <= period.Through).ToArray());
            if (reference.Items.Count > 0) reference.SelectedIndex = 0;
            kind.SelectedIndexChanged += (_, _) =>
            {
                reference.Enabled = kind.SelectedIndex == 2;
                exemptTax.Visible = exemptSss.Visible = supplementary.Visible = session.IsAdmin && kind.SelectedIndex == 0;
                hint.Text = reference.Enabled
                    ? "Only advances issued by the cutoff end date with an available balance are listed."
                    : "Use a positive PHP amount with up to two decimal places.";
            };
        }
        kind.SelectedIndex = 0;
        AcceptButton = save;
        save.Click += (_, _) =>
        {
            try
            {
                if (!decimal.TryParse(amount.Text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value))
                    throw new ArgumentException("Enter an amount without commas, for example 450.50.");
                if (issue) session.IssueAdvance(employee.Id, Ui.Day(issued), value);
                else session.AddAdjustment(period.Id, employee.Id, kind.Text, description.Text, value,
                    kind.SelectedIndex == 2 ? (reference.SelectedItem as Advance)?.Id : null,
                    exemptTax.Visible && exemptTax.Checked, exemptSss.Visible && exemptSss.Checked,
                    supplementary.Visible && supplementary.Checked);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { error.Text = ex.Message; }
        };
    }
}
