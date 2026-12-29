using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class CutoffForm : Form
{
    public long CreatedId { get; private set; }

    public CutoffForm(OfficeSession session)
    {
        InitializeComponent();
        var today = OfficeSession.Today;
        start.Value = new DateTime(today.Year, today.Month, today.Day <= 15 ? 1 : 16);
        end.Value = today.ToDateTime(TimeOnly.MinValue);
        active.Checked = true;
        AcceptButton = save;
        save.Click += (_, _) =>
        {
            try
            {
                CreatedId = session.CreateCutoff(Ui.Day(start), Ui.Day(end), active.Checked);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { error.Text = ex.Message; }
        };
    }
}
