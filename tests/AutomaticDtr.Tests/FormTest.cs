using Xunit;
using AutomaticDtr.Services;

namespace AutomaticDtr.Tests;

internal static class FormTest
{
    public static async Task RunDesktop(Action<DatabaseService> exercise)
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                var directory = Directory.CreateTempSubdirectory("DtrDesktop-");
                try
                {
                    var database = new DatabaseService(Path.Combine(directory.FullName, "test.db"));
                    database.Initialize();
                    exercise(database);
                }
                finally { directory.Delete(true); }
                done.SetResult();
            }
            catch (Exception ex) { done.SetException(ex); }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        await done.Task.WaitAsync(TimeSpan.FromSeconds(45));
    }

    public static T Get<T>(Form form, string name) where T : Control =>
        Assert.IsType<T>(Assert.Single(form.Controls.Find(name, true)));

    public static void OpenHidden(Form form)
    {
        form.ShowInTaskbar = false;
        form.Opacity = 0;
        form.Show();
        form.Update();
    }

    public static void ClickDialog<T>(Button button, Action<T> exercise) where T : Form
    {
        Assert.True(button.Enabled);
        Exception? failure = null;
        bool opened = false;
        using var timer = new System.Windows.Forms.Timer { Interval = 15 };
        timer.Tick += (_, _) =>
        {
            var dialog = Application.OpenForms.OfType<T>().FirstOrDefault(f => f.Modal);
            if (dialog == null) return;
            timer.Stop();
            opened = true;
            dialog.Opacity = 0;
            try { exercise(dialog); }
            catch (Exception ex) { failure = ex; }
            finally
            {
                if (dialog.DialogResult == DialogResult.None) dialog.DialogResult = DialogResult.Cancel;
            }
        };
        timer.Start();
        button.PerformClick();
        Assert.True(opened);
        Assert.Null(failure);
    }

    public static void Snapshot(Form form, string name)
    {
        if (Environment.GetEnvironmentVariable("DTR_TEST_PREVIEW") != "1") return;
        using var image = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(image, new Rectangle(Point.Empty, form.Size));
        image.Save(Path.Combine(AppContext.BaseDirectory, name + ".png"));
    }
}
