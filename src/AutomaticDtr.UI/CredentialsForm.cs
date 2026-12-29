using AutomaticDtr.Models;
using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal partial class CredentialsForm : Form
{
    private readonly CredentialAction action;
    private readonly AccessService? access;
    private readonly OfficeSession? session;
    private readonly Account? target;
    public OfficeSession? SignedIn { get; private set; }

    public CredentialsForm(AccessService access, bool setup, string lastUser = "")
        : this(setup ? CredentialAction.Setup : CredentialAction.SignIn)
    {
        this.access = access;
        StartPosition = FormStartPosition.CenterScreen;
        username.Text = lastUser;
        if (lastUser.Length > 0) ActiveControl = password;
    }

    public CredentialsForm(CredentialAction action, OfficeSession? session = null, Account? target = null)
    {
        this.action = action;
        this.session = session;
        this.target = target;
        InitializeComponent();
        (heading.Text, submit.Text) = action switch
        {
            CredentialAction.Setup => ("Create the first Admin", "&Create Admin"),
            CredentialAction.CreateUser => ("New user account", "&Create account"),
            CredentialAction.ChangePassword => ("Change password", "&Save password"),
            CredentialAction.ResetPassword => ("Reset password", "&Reset password"),
            _ => ("Sign in", "&Sign in")
        };
        role.DataSource = new[] { UserRole.HR, UserRole.Admin };
        bool hasRole = action == CredentialAction.CreateUser;
        bool changing = action == CredentialAction.ChangePassword;
        bool signingIn = action == CredentialAction.SignIn;
        roleLabel.Visible = role.Visible = hasRole;
        currentLabel.Visible = current.Visible = changing;
        confirmLabel.Visible = confirm.Visible = hint.Visible = !signingIn;
        if (changing || action == CredentialAction.ResetPassword)
        {
            username.Text = (target ?? session!.User).Username;
            username.ReadOnly = true;
            username.TabStop = false;
            passwordLabel.Text = "&New password";
        }
        if (!hasRole && !changing)
        {
            var row = password.Top - current.Top;
            foreach (Control control in Controls)
            {
                if (control.TabIndex < passwordLabel.TabIndex) continue;
                control.Top -= row;
                if (signingIn && control.TabIndex >= showPasswords.TabIndex)
                    control.Top -= row;
                if (signingIn && control.TabIndex >= error.TabIndex)
                    control.Top -= hint.Height;
            }
            MinimumSize = Size.Empty;
            Height -= signingIn ? row * 2 + hint.Height : row;
        }
        showPasswords.CheckedChanged += (_, _) =>
            password.UseSystemPasswordChar = current.UseSystemPasswordChar =
                confirm.UseSystemPasswordChar = !showPasswords.Checked;
        submit.Click += Submit;
        FormClosing += (_, e) => e.Cancel = !submit.Enabled && e.CloseReason == CloseReason.UserClosing;
    }

    private async void Submit(object? sender, EventArgs e)
    {
        if (!submit.Enabled) return;
        if (action != CredentialAction.SignIn && password.Text != confirm.Text)
        {
            error.Text = "The passwords do not match.";
            confirm.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(username.Text) || password.Text.Length == 0)
        {
            error.Text = "Enter your username and password.";
            return;
        }

        string name = username.Text, value = password.Text, old = current.Text;
        var selectedRole = role.SelectedItem is UserRole selected ? selected : UserRole.HR;
        error.Text = "";
        submit.Enabled = cancel.Enabled = false;
        UseWaitCursor = true;
        try
        {
            await Task.Run(() =>
            {
                switch (action)
                {
                    case CredentialAction.Setup: access!.CreateFirstAdmin(name, value); break;
                    case CredentialAction.SignIn: SignedIn = access!.SignIn(name, value); break;
                    case CredentialAction.CreateUser: session!.CreateAccount(name, value, selectedRole); break;
                    case CredentialAction.ChangePassword: session!.ChangePassword(old, value); break;
                    case CredentialAction.ResetPassword: session!.ResetPassword(target!.Id, value); break;
                }
            });
            password.Clear();
            current.Clear();
            confirm.Clear();
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            error.Text = ex.Message;
            if (action == CredentialAction.SignIn)
            {
                password.Clear();
                password.Focus();
                await Task.Delay(750);
            }
        }
        finally
        {
            UseWaitCursor = false;
            submit.Enabled = cancel.Enabled = true;
        }
    }

    public string Username => username.Text.Trim();
}

internal enum CredentialAction { Setup, SignIn, CreateUser, ChangePassword, ResetPassword }
