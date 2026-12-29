using AutomaticDtr.Services;

namespace AutomaticDtr.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var service = DatabaseService.ForCurrentUser();
        try
        {
            service.Initialize();
            var access = new AccessService(service);
            string lastUser = "";
            while (true)
            {
                bool setup = access.NeedsSetup();
                using var credentials = new CredentialsForm(access, setup, lastUser);
                if (credentials.ShowDialog() != DialogResult.OK) return;
                lastUser = credentials.Username;
                if (setup) continue;
                using var session = credentials.SignedIn!;
                using var employees = new EmployeesForm(session, service);
                if (employees.ShowDialog() != DialogResult.Retry) return;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Automatic DTR could not continue.\n\n{service.FilePath}\n\n{ex.Message}",
                "Automatic DTR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
    }
}
