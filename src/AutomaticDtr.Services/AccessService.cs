using AutomaticDtr.Data;
using AutomaticDtr.Models;

namespace AutomaticDtr.Services;

public sealed class AccessService
{
    private readonly DtrDatabase database;
    public AccessService(DatabaseService service) => database = new DtrDatabase(service.FilePath);

    public bool NeedsSetup()
    {
        using var store = new OfficeStore(database);
        return !store.HasAccounts();
    }

    internal static string ValidateUsername(string username)
    {
        username = username.Trim().Normalize();
        if (username.Length is 0 or > 64 || username.Any(char.IsControl))
            throw new ArgumentException("Enter a username between 1 and 64 characters.");
        return username;
    }

    public void CreateFirstAdmin(string username, string password)
    {
        var name = ValidateUsername(username);
        var hash = Passwords.Create(password);
        using var store = new OfficeStore(database, write: true);
        if (store.HasAccounts())
            throw new InvalidOperationException("Setup is complete. Sign in with an existing account.");
        var admin = store.InsertAccount(name, UserRole.Admin, hash);
        store.Audit(admin.Id, "Setup", "User", admin.Id, "Created the first Admin account.");
        store.Commit();
    }

    public OfficeSession SignIn(string username, string password)
    {
        var name = ValidateUsername(username);
        LoginRecord? login;
        using (var read = new OfficeStore(database))
            login = read.FindLogin(name);
        bool verified = Passwords.Matches(password, login?.PasswordHash);
        using var store = new OfficeStore(database, write: true);
        if (!verified || login == null || !login.Account.Active || login != store.FindLogin(name))
        {
            store.Audit(null, "SignInFailed", "User", login?.Account.Id, "Sign-in failed.");
            store.Commit();
            throw new UnauthorizedAccessException("Sign-in failed. Check your username and password or contact an Admin.");
        }
        store.Audit(login.Account.Id, "SignIn", "User", login.Account.Id, "Signed in.");
        store.Commit();
        return new OfficeSession(database, login);
    }
}
