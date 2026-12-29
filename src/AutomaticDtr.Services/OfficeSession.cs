using AutomaticDtr.Data;
using AutomaticDtr.Models;

namespace AutomaticDtr.Services;

// Only a successful sign-in can construct a session. Calls never take an actor
// ID or a role from the form. Recheck the account within each transaction.
public sealed partial class OfficeSession : IDisposable
{
    private readonly DtrDatabase database;
    private LoginRecord? login;

    internal OfficeSession(DtrDatabase database, LoginRecord login)
    {
        this.database = database;
        this.login = login;
    }

    private LoginRecord Login => login ?? throw new UnauthorizedAccessException("Please sign in again.");
    public bool SignedOut => login == null;
    public Account User => Login.Account;
    public bool IsAdmin => User.Role == UserRole.Admin;

    private OfficeStore Open(bool write = false, bool admin = false)
    {
        var identity = Login;
        var store = new OfficeStore(database, write);
        try
        {
            if (identity != store.FindLogin(identity.Account.Username))
            {
                login = null;
                throw new UnauthorizedAccessException("This account has changed. Sign in again.");
            }
            if (admin && !IsAdmin)
                throw new UnauthorizedAccessException("Only an Admin can perform this action.");
            return store;
        }
        catch
        {
            store.Dispose();
            throw;
        }
    }

    public void RequireAdmin()
    {
        using var store = Open(admin: true);
    }

    public IReadOnlyList<Account> Accounts()
    {
        using var store = Open(admin: true);
        return store.Accounts();
    }

    public Account CreateAccount(string username, string password, UserRole role)
    {
        if (!IsAdmin) throw new UnauthorizedAccessException("Only an Admin can create accounts.");
        if (!Enum.IsDefined(role)) throw new ArgumentException("Choose Admin or HR.");
        var name = AccessService.ValidateUsername(username);
        var hash = Passwords.Create(password);
        using var store = Open(write: true, admin: true);
        var account = store.InsertAccount(name, role, hash);
        store.Audit(User.Id, "Create", "User", account.Id, $"Created a {role} account.");
        store.Commit();
        return account;
    }

    private void RequireOtherAccount(OfficeStore store, long id)
    {
        if (id == User.Id)
            throw new InvalidOperationException("Select another account. Use Change password for your own account.");
        if (!store.Accounts().Any(a => a.Id == id))
            throw new ArgumentException("Select an existing account.");
    }

    public void SetAccountActive(long id, bool active)
    {
        using var store = Open(write: true, admin: true);
        RequireOtherAccount(store, id);
        store.SetAccountActive(id, active);
        store.Audit(User.Id, active ? "Enable" : "Disable", "User", id,
            active ? "Enabled account." : "Disabled account.");
        store.Commit();
    }

    public void ResetPassword(long id, string newPassword)
    {
        if (!IsAdmin) throw new UnauthorizedAccessException("Only an Admin can reset passwords.");
        var hash = Passwords.Create(newPassword);
        using var store = Open(write: true, admin: true);
        RequireOtherAccount(store, id);
        store.UpdatePassword(id, hash);
        store.Audit(User.Id, "ResetPassword", "User", id, "Reset password.");
        store.Commit();
    }

    public void ChangePassword(string current, string newPassword)
    {
        if (!Passwords.Matches(current, Login.PasswordHash))
            throw new ArgumentException("The current password is incorrect.");
        var hash = Passwords.Create(newPassword);
        using var store = Open(write: true);
        store.UpdatePassword(User.Id, hash);
        store.Audit(User.Id, "ChangePassword", "User", User.Id, "Changed password.");
        store.Commit();
        login = Login with { PasswordHash = hash };
    }

    public void Dispose()
    {
        if (login == null) return;
        var id = login.Account.Id;
        login = null;
        using var store = new OfficeStore(database, write: true);
        store.Audit(id, "SignOut", "User", id, "Signed out.");
        store.Commit();
    }
}
