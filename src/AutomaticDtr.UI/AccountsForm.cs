using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class AccountsForm : Form
{
    private readonly OfficeSession session;
    private readonly long signedInId;
    private IReadOnlyList<Account> accounts = [];
    private Account? Selected => grid.CurrentRow?.Tag as Account;

    public AccountsForm(OfficeSession session)
    {
        this.session = session;
        signedInId = session.User.Id;
        InitializeComponent();
        Ui.Grid(grid, ("Username", 240), ("Role", 120), ("Status", 144));
        create.Click += (_, _) => EditPassword(CredentialAction.CreateUser);
        reset.Click += (_, _) => EditPassword(CredentialAction.ResetPassword);
        toggle.Click += (_, _) => Ui.Try(this, () =>
        {
            if (Selected is not { } user) return;
            if (user.Active && MessageBox.Show(this, $"Disable sign-in for {user.Username}?",
                "Disable account", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            session.SetAccountActive(user.Id, !user.Active);
            Reload();
        });
        search.TextChanged += (_, _) => Filter();
        grid.CurrentCellChanged += (_, _) => UpdateButtons();
        Reload();
    }

    private void EditPassword(CredentialAction action) => Ui.Try(this, () =>
    {
        using var form = new CredentialsForm(action, session, Selected);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        search.Clear();
        Reload();
        status.Text = action == CredentialAction.CreateUser ? "Account created." : "Password reset.";
    });

    private void UpdateButtons()
    {
        toggle.Enabled = reset.Enabled = Selected != null && Selected.Id != signedInId;
        toggle.Text = Selected?.Active == false ? "&Enable" : "&Disable";
    }

    private void Reload()
    {
        accounts = session.Accounts();
        Filter();
    }

    private void Filter()
    {
        var text = search.Text.Trim();
        grid.Rows.Clear();
        foreach (var user in accounts.Where(a => a.Username.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                     a.Role.ToString().Contains(text, StringComparison.OrdinalIgnoreCase)))
        {
            var row = Ui.AddRow(grid, user, user.Username, user.Role, user.Active ? "Active" : "Disabled");
            row.Cells[2].Style.ForeColor = user.Active ? Ui.Success : Ui.Muted;
        }
        status.Text = $"{grid.RowCount} of {accounts.Count} accounts. Use Change password for your own account.";
        UpdateButtons();
    }
}
