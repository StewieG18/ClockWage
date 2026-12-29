using AutomaticDtr.Models;
using AutomaticDtr.Services;
using AutomaticDtr.UI;
using Xunit;

namespace AutomaticDtr.Tests;

public sealed class ImportFormTests
{
    [Fact]
    public async Task ImportScreenValidatesSchedulesFiltersAndShowsSavedHistory()
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                var folder = Directory.CreateTempSubdirectory("DtrScreen-");
                try { RunScreen(Path.Combine(folder.FullName, "ui.db")); }
                finally { folder.Delete(true); }
                done.SetResult();
            }
            catch (Exception error) { done.SetException(error); }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        await done.Task.WaitAsync(TimeSpan.FromSeconds(40));
    }

    private static T Get<T>(Form form, string name) where T : Control =>
        Assert.IsType<T>(Assert.Single(form.Controls.Find(name, true)));

    private static void Snapshot(Form form, string name)
    {
        if (Environment.GetEnvironmentVariable("DTR_TEST_PREVIEW") != "1") return;
        using var image = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(image, new Rectangle(Point.Empty, form.Size));
        image.Save(Path.Combine(AppContext.BaseDirectory, name + ".png"));
    }

    private static void RunScreen(string file)
    {
        var db = new DatabaseService(file);
        db.Initialize();
        var access = new AccessService(db);
        access.CreateFirstAdmin("Operator", "Sample1!");
        using var session = access.SignIn("Operator", "Sample1!");
        long shift = session.CreateShift("Day", new(8, 0), new(17, 0), 0, []);
        session.SaveEmployee(null, new EmployeeEdit("E-0041", "0041", "Sample employee", true,
            new Assignment(new(2025, 1, 1), "Office", "Clerk", shift, 7)));
        using var form = new AttendanceImportForm(session) { ShowInTaskbar = false, Opacity = 0 };
        Exception? failure = null;
        form.Shown += async (_, _) =>
        {
            try { await Exercise(form, session); }
            catch (Exception e) { failure = e; }
            finally { form.Close(); }
        };
        form.ShowDialog();
        Assert.Null(failure);
    }

    private static async Task Exercise(AttendanceImportForm form, OfficeSession session)
    {
        var button = Get<Button>(form, "commit");
        var grid = Get<DataGridView>(form, "grid");
        var message = Get<Label>(form, "status");
        async Task ClickAsync(string name)
        {
            Get<Button>(form, name).PerformClick();
            for (int i = 0; i < 250 && !Get<Panel>(form, "files").Enabled; i++) await Task.Delay(20);
            Assert.True(Get<Panel>(form, "files").Enabled, message.Text);
        }
        Assert.False(button.Enabled);
        await form.OpenFileAsync(ImportTests.Sample("csv"));
        Assert.True(button.Enabled, message.Text);
        Assert.Equal(5, grid.RowCount);
        Assert.Equal("Ready", grid.Rows[0].Cells[5].Value);
        Snapshot(form, "import-preview");
        Get<ComboBox>(form, "directionColumn").SelectedIndex = 0;
        Assert.False(button.Enabled);
        Assert.Equal(0, grid.RowCount);
        Get<ComboBox>(form, "directionColumn").SelectedIndex = 3;
        Get<TextBox>(form, "profileName").Text = "Office clock";
        Get<Button>(form, "saveProfile").PerformClick();
        Assert.Single(session.ImportProfiles());
        Assert.Empty(session.ImportHistory());
        await form.OpenFileAsync(ImportTests.Sample("csv"));
        Assert.True(button.Enabled, message.Text);
        Get<ComboBox>(form, "filter").SelectedItem = "Rejected";
        Assert.Equal(2, grid.RowCount);
        Get<TextBox>(form, "search").Text = "missing";
        Assert.Equal(1, grid.RowCount);
        await ClickAsync("commit");
        Assert.False(button.Enabled);
        Assert.Equal("Imported", grid.Rows[0].Cells[5].Value);
        Assert.Equal(2, Assert.Single(session.ImportHistory()).Imported);
        form.Size = form.MinimumSize;
        Snapshot(form, "import-small");
        await ClickAsync("previewButton");
        Assert.Equal("Duplicate", grid.Rows[0].Cells[5].Value);
        using var history = new ImportHistoryForm(session) { ShowInTaskbar = false, Opacity = 0 };
        history.Show();
        var details = Get<DataGridView>(history, "rows");
        Assert.Equal(2, details.RowCount);
        Snapshot(history, "batch-history");
        Get<ComboBox>(history, "filter").SelectedIndex = 1;
        Assert.Equal(2, details.RowCount);
        Assert.Equal("0041", details.Rows[0].Cells[1].Value);
        Get<ComboBox>(form, "profiles").SelectedIndex = 0;
        await form.OpenFileAsync(ImportTests.Sample("xlsx"));
        Assert.True(button.Enabled, message.Text);
        Get<ComboBox>(form, "sheet").SelectedItem = "SecondShift";
        Assert.False(button.Enabled);
        await ClickAsync("applyLayout");
        Assert.True(button.Enabled, message.Text);
        Assert.Equal(1, grid.RowCount);
    }
}
