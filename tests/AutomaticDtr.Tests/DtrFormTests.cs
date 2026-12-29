using AutomaticDtr.Models;
using AutomaticDtr.Services;
using AutomaticDtr.UI;
using Xunit;
using static AutomaticDtr.Tests.FormTest;

namespace AutomaticDtr.Tests;

public sealed class DtrFormTests
{
    [Fact]
    public Task EmployeeSidebarPreviewGenerateFilterCorrectAndRestore() => RunOnFormThread(Exercise);

    [Fact]
    public Task JanuarySamplePersistsAcrossReopenAndSupportsLeaveAndOvernightReview() =>
        RunOnFormThread(VerifySampleWeek);

    private static async Task RunOnFormThread(Action<DatabaseService> exercise)
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                var directory = Directory.CreateTempSubdirectory("DtrWindow-");
                try { exercise(new DatabaseService(Path.Combine(directory.FullName, "test.db"))); }
                finally { directory.Delete(true); }
                done.SetResult();
            }
            catch (Exception ex) { done.SetException(ex); }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        await done.Task.WaitAsync(TimeSpan.FromSeconds(40));
    }

    private static void VerifySampleWeek(DatabaseService database)
    {
        database.Initialize();
        var access = new AccessService(database);
        access.CreateFirstAdmin("Manager", "Test1!");
        using var session = access.SignIn("Manager", "Test1!");
        var id = DtrTests.CreateEmployee(session);
        DtrTests.ImportSample(session);
        var start = new DateTime(2025, 1, 6);
        using var office = new EmployeesForm(session, database);
        OpenHidden(office);
        var open = Get<Button>(office, "dtrButton");
        void Week(DtrForm form)
        {
            var from = Get<DateTimePicker>(form, "from");
            var through = Get<DateTimePicker>(form, "through");
            through.Value = start.AddDays(6);
            from.Value = start;
            Get<Button>(form, "refresh").PerformClick();
            Assert.Equal(start, from.Value.Date);
            Assert.Equal(start.AddDays(6), through.Value.Date);
            var grid = Get<DataGridView>(form, "records");
            Assert.Equal(7, grid.RowCount);
            Assert.Contains("33:30 worked", Get<Label>(form, "totals").Text);
            Assert.Equal("0:10", grid[7, 1].Value);
            Assert.Equal("0:15", grid[8, 1].Value);
            Assert.Equal("2:00", grid[9, 3].Value);
            Assert.Equal("Absent", grid[2, 5].Value);
            Assert.Equal("Off", grid[2, 6].Value);
        }
        ClickDialog<DtrForm>(open, form =>
        {
            Week(form);
            Get<Button>(form, "generate").PerformClick();
            Assert.False(Get<Button>(form, "generate").Enabled);
        });
        ClickDialog<DtrForm>(open, form =>
        {
            Week(form);
            var grid = Get<DataGridView>(form, "records");
            Assert.All(grid.Rows.Cast<DataGridViewRow>(), row => Assert.Equal("Saved", row.Cells[11].Value));
            Snapshot(form, "january-2025-saved");
            grid.CurrentCell = grid[0, 5];
            void Change(string choice)
            {
                ClickDialog<DtrReviewForm>(Get<Button>(form, "review"), editor =>
                {
                    Get<ComboBox>(editor, "change").SelectedItem = choice;
                    Get<TextBox>(editor, "reason").Text = "Sample leave verification";
                    Get<Button>(editor, "save").PerformClick();
                    Assert.Equal(DialogResult.OK, editor.DialogResult);
                });
            }
            Change("Paid leave");
            Assert.Equal("Paid Leave", grid[2, 5].Value);
            Assert.Equal(0, Assert.IsType<DtrDay>(grid.Rows[5].Tag).Record.Worked);
            Change("Restore imported punches");
            Assert.Equal("Absent", grid[2, 5].Value);
        });
        var night = session.CreateShift("Night", new(22, 0), new(6, 0), 0, []);
        session.SaveEmployee(id, new("E-041", "0041", "Sofia Santos", true,
            new(DtrTests.Monday.AddDays(7), "Operations", "Clerk", night, 7)));
        ClickDialog<DtrForm>(open, form =>
        {
            Get<DateTimePicker>(form, "through").Value = start.AddDays(7);
            Get<DateTimePicker>(form, "from").Value = start.AddDays(7);
            ClickDialog<DtrReviewForm>(Get<Button>(form, "review"), editor =>
            {
                Get<ComboBox>(editor, "change").SelectedItem = "Replace time in and out";
                Get<DateTimePicker>(editor, "timeIn").Value = start.AddDays(7).AddHours(22);
                Get<DateTimePicker>(editor, "timeOut").Value = start.AddDays(8).AddHours(7);
                Get<TextBox>(editor, "reason").Text = "Sample night shift";
                Get<Button>(editor, "save").PerformClick();
                Assert.Equal(DialogResult.OK, editor.DialogResult);
            });
            var grid = Get<DataGridView>(form, "records");
            Assert.Equal("07:00 +1", grid[4, 0].Value);
            Assert.Equal("9:00", grid[5, 0].Value);
            Assert.Equal("1:00", grid[9, 0].Value);
            Assert.Equal("8:00", grid[10, 0].Value);
            Snapshot(form, "january-overnight");
        });
    }

    private static void Exercise(DatabaseService database)
    {
        database.Initialize();
        var access = new AccessService(database);
        access.CreateFirstAdmin("Manager", "Test1!");
        using var admin = access.SignIn("Manager", "Test1!");
        using (var empty = new DtrForm(admin, null))
        {
            OpenHidden(empty);
            Assert.False(Get<Button>(empty, "generate").Enabled);
            Assert.False(Get<Button>(empty, "review").Enabled);
        }
        admin.CreateAccount("Personnel", "Staff2!", UserRole.HR);
        using var session = access.SignIn("Personnel", "Staff2!");
        var employee = DtrTests.CreateEmployee(session);
        DtrTests.ImportSample(session);
        var monday = DtrTests.Monday;
        session.SaveCalendarDay(session.Calendar(monday), monday.AddDays(8), CalendarDayType.RegularHoliday, "Sample holiday");
        session.SaveCalendarDay(session.Calendar(monday), monday.AddDays(10), CalendarDayType.HalfDay, "Early closing");
        using var office = new EmployeesForm(session, database);
        OpenHidden(office);
        ClickDialog<DtrForm>(Get<Button>(office, "dtrButton"), form =>
        {
            var grid = Get<DataGridView>(form, "records");
            var filter = Get<ComboBox>(form, "filter");
            var search = Get<TextBox>(form, "search");
            var generate = Get<Button>(form, "generate");
            var review = Get<Button>(form, "review");
            var from = Get<DateTimePicker>(form, "from");
            var through = Get<DateTimePicker>(form, "through");
            var january = new DateTime(OfficeSession.Today.Year + 1, 1, 1);
            from.Value = january;
            Assert.Equal(january, through.Value.Date);
            through.Value = january.AddDays(30);
            Get<Button>(form, "refresh").PerformClick();
            Assert.Equal(january, from.Value.Date);
            Assert.Equal(january.AddDays(30), through.Value.Date);
            Assert.Equal(31, grid.RowCount);
            Assert.Equal("Pending", grid.Rows[30].Cells[2].Value);
            Assert.False(generate.Enabled);
            Snapshot(form, "january-future");
            ClickDialog<DtrReviewForm>(review, editor =>
            {
                Assert.False(Get<ComboBox>(editor, "change").Enabled);
                Assert.False(Get<Button>(editor, "save").Enabled);
            });
            through.Value = new DateTime(2025, 1, 18);
            Assert.Equal(through.Value.Date, from.Value.Date);
            from.Value = new DateTime(2025, 1, 6);
            Assert.Equal(13, grid.RowCount);
            Assert.Equal("8:00", grid.Rows[0].Cells[5].Value);
            Assert.Equal("Incomplete", grid.Rows[2].Cells[2].Value);
            Assert.True(generate.Enabled);
            search.Text = "missing";
            Assert.Equal(0, grid.RowCount);
            Assert.False(review.Enabled);
            search.Text = "0041";
            Assert.Equal(13, grid.RowCount);
            grid.CurrentCell = grid.Rows[2].Cells[0];
            Snapshot(form, "dtr-week");
            filter.SelectedItem = "Incomplete";
            Assert.Equal(1, grid.RowCount);
            generate.PerformClick();
            Assert.False(generate.Enabled);
            Assert.All(session.PreviewDtr(employee, monday, monday.AddDays(12)).Days, d => Assert.True(d.Saved));
            ClickDialog<DtrReviewForm>(review, editor =>
            {
                var action = Get<ComboBox>(editor, "change");
                var save = Get<Button>(editor, "save");
                Assert.Equal(1, Get<DataGridView>(editor, "raw").RowCount);
                Assert.False(save.Enabled);
                action.SelectedItem = "Replace time in and out";
                save.PerformClick();
                Assert.Contains("reason", Get<Label>(editor, "error").Text);
                Get<TextBox>(editor, "reason").Text = "Supervisor verified the missing time out";
                Snapshot(editor, "dtr-correction");
                save.PerformClick();
                Assert.Equal(DialogResult.OK, editor.DialogResult);
            });
            Assert.Equal(0, grid.RowCount);
            filter.SelectedItem = "Corrected";
            Assert.Equal(1, grid.RowCount);
            Assert.Equal("8:00", grid.Rows[0].Cells[5].Value);
            ClickDialog<DtrReviewForm>(review, editor =>
            {
                Assert.Equal(1, Get<DataGridView>(editor, "history").RowCount);
                Assert.Equal(1, Get<DataGridView>(editor, "raw").RowCount);
                Get<ComboBox>(editor, "change").SelectedItem = "Restore imported punches";
                Get<TextBox>(editor, "reason").Text = "Recheck the original file";
                editor.Size = editor.MinimumSize;
                Snapshot(editor, "dtr-restore");
                Get<Button>(editor, "save").PerformClick();
                Assert.Equal(DialogResult.OK, editor.DialogResult);
            });
            filter.SelectedItem = "All days";
            Assert.Equal("Incomplete", grid.Rows[2].Cells[2].Value);
            form.Size = form.MinimumSize;
            Snapshot(form, "dtr-small");
        });
        var revised = admin.PreviewDtr(employee, monday, monday.AddDays(6)).Days[2];
        Assert.True(revised.Saved);
        Assert.Equal(2, revised.History.Count);
        Assert.Single(revised.Punches);
    }
}
