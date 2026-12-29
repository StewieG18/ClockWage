using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class PayRulesForm : Form
{
    public PayRulesForm(OfficeSession session)
    {
        session.RequireAdmin();
        InitializeComponent();
        var history = session.PayRuleHistory();
        effective.Value = OfficeSession.Today.ToDateTime(TimeOnly.MinValue);
        foreach (var version in history)
            versions.Items.Add(version.From == DateOnly.MinValue ? "Initial defaults" : $"{version.From:dd MMM yyyy}    Version {version.Id}");
        versions.SelectedIndexChanged += (_, _) =>
        {
            values.SelectedObject = history[versions.SelectedIndex] with { };
            error.Text = "";
        };
        versions.SelectedIndex = history.TakeWhile(r => r.From > OfficeSession.Today).Count();
        save.Click += (_, _) =>
        {
            try
            {
                if (values.SelectedObject is not PayRules edited) return;
                session.SavePayRules(Ui.Day(effective), edited);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { error.Text = ex.Message; }
        };
    }
}
