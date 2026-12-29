using AutomaticDtr.Models;
using AutomaticDtr.Services;
using AutomaticDtr.UI;
using Xunit;
using static AutomaticDtr.Tests.FormTest;

namespace AutomaticDtr.Tests;

public sealed class CalendarFormTests
{
    private static void Press(DataGridView grid, Keys key)
    {
        // Target the hidden test control without sending a key to the user's desktop.
        var onKeyDown = typeof(DataGridView).GetMethod("OnKeyDown",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        onKeyDown.Invoke(grid, [new KeyEventArgs(key)]);
    }

    [Fact]
    public async Task SidebarMonthEditorFiltersAndDepartmentViewsStayInSync()
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                var directory = Directory.CreateTempSubdirectory("AutomaticDtr-CalendarUI-");
                try { Exercise(new DatabaseService(Path.Combine(directory.FullName, "calendar.db"))); }
                finally { directory.Delete(true); }
                done.SetResult();
            }
            catch (Exception ex) { done.SetException(ex); }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        await done.Task.WaitAsync(TimeSpan.FromSeconds(40));
    }

    private static void Exercise(DatabaseService db)
    {
        db.Initialize();
        var access = new AccessService(db);
        access.CreateFirstAdmin("Manager", "Test1!");
        using var admin = access.SignIn("Manager", "Test1!");
        admin.CreateAccount("Staff", "Test2!", UserRole.HR);
        using var hr = access.SignIn("Staff", "Test2!");
        var date = new DateOnly(2026, 8, 1);
        using (var blank = new CalendarEntryForm(admin, admin.Calendar(date), date, null))
        {
            OpenHidden(blank);
            Assert.True(Get<RadioButton>(blank, "company").Checked);
            Assert.False(Get<RadioButton>(blank, "specific").Enabled);
        }
        long shift = admin.CreateShift("Day", new(8, 0), new(17, 0), 5, []);
        foreach (var dept in new[] { "Office", "Sales", "Warehouse" })
            admin.SaveEmployee(null, new EmployeeEdit(dept, dept, "Sample", true,
                new Assignment(date, dept, "Clerk", shift, 7)));

        var starting = admin.Calendar(date);
        admin.SaveCalendarDay(starting, date.AddDays(3), CalendarDayType.SpecialNonWorking, "Local holiday");
        admin.SaveCalendarDay(starting, date.AddDays(6), CalendarDayType.NoWork, "Site maintenance");
        admin.SaveCalendarDay(starting, date.AddDays(13), CalendarDayType.DoublePay, "Inventory");
        admin.SaveCalendarDay(starting, date.AddDays(18), CalendarDayType.HalfDay, "Early closing");
        admin.SaveCalendarDay(starting, date.AddDays(23), CalendarDayType.NoWork, "Closure", [3]);

        using var staff = new EmployeesForm(hr, db);
        OpenHidden(staff);
        ClickDialog<CalendarForm>(Get<Button>(staff, "calendarButton"), form =>
        {
            var grid = Get<DataGridView>(form, "calendar");
            var month = Get<ComboBox>(form, "month");
            var year = Get<NumericUpDown>(form, "year");
            var scope = Get<ComboBox>(form, "department");
            var set = Get<Button>(form, "setDay");
            var remove = Get<Button>(form, "remove");
            var search = Get<TextBox>(form, "search");
            var entries = Get<DataGridView>(form, "entries");
            year.Value = 2026;
            month.SelectedIndex = 7;
            Assert.Equal(6, grid.RowCount);
            Assert.Equal(7, grid.ColumnCount);
            Assert.Null(grid[0, 0].Tag);
            Assert.Contains("01 Aug 2026", grid[5, 0].ToolTipText);
            Assert.Contains("31 Aug 2026", grid[0, 5].ToolTipText);
            grid.CurrentCell = grid[6, 1]; // Sunday, August 9
            Assert.False(remove.Enabled);
            ClickDialog<CalendarEntryForm>(set, editor =>
            {
                Get<ComboBox>(editor, "kind").SelectedItem = "Regular Holiday";
                Get<TextBox>(editor, "description").Text = "Sample holiday";
                Get<Button>(editor, "save").PerformClick();
                Assert.Equal(1, editor.Changes);
            });
            Assert.Equal("Regular Holiday", Get<Label>(form, "typeLabel").Text);
            Assert.True(remove.Enabled);
            scope.SelectedIndex = 1;
            Assert.False(remove.Enabled);
            Assert.Contains("Inherited", Get<Label>(form, "scopeLabel").Text);
            ClickDialog<CalendarEntryForm>(set, editor =>
            {
                var list = Get<CheckedListBox>(editor, "departments");
                Assert.True(list.GetItemChecked(0));
                list.SetItemChecked(0, false);
                Get<Button>(editor, "save").PerformClick();
                Assert.Contains("Check at least", Get<Label>(editor, "error").Text);
                list.SetItemChecked(0, true);
                list.SetItemChecked(1, true);
                Assert.Equal("", Get<Label>(editor, "error").Text);
                Get<ComboBox>(editor, "kind").SelectedItem = "Ordinary";
                Get<TextBox>(editor, "description").Text = "Normal schedule";
                Snapshot(editor, "calendar-editor");
                Get<Button>(editor, "save").PerformClick();
                Assert.Equal(2, editor.Changes);
            });
            Assert.True(remove.Enabled);
            Assert.Equal("Ordinary", Get<Label>(form, "typeLabel").Text);
            scope.SelectedIndex = 2;
            Assert.Equal("Normal schedule", Get<Label>(form, "descriptionLabel").Text);
            scope.SelectedIndex = 3;
            Assert.Equal("Regular Holiday", Get<Label>(form, "typeLabel").Text);
            search.Text = "Normal";
            Assert.Equal(2, entries.RowCount);
            Ui.SelectRow(entries, 0);
            Press(entries, Keys.Enter);
            Assert.Equal("Office", scope.Text);
            Assert.Equal("Ordinary", Get<Label>(form, "typeLabel").Text);
            Assert.Equal(2, entries.RowCount);
            search.Clear();
            Assert.Equal(8, entries.RowCount);
            scope.SelectedIndex = 0;
            Assert.Contains("2 depts.", grid[6, 1].ToolTipText);
            foreach (var (type, color) in new[] {
                ("Regular Holiday", "F6D5D3"), ("Special Non-Working", "FCE8C3"),
                ("Double Pay", "D5E8DA"), ("No Work", "E4E7EB"), ("Half Day", "D6E4F0"),
                ("Ordinary", "FFFFFF") })
            {
                var cell = grid.Rows.Cast<DataGridViewRow>().SelectMany(r => r.Cells.Cast<DataGridViewCell>())
                    .First(c => c.ToolTipText.Contains(type));
                Assert.Equal(ColorTranslator.FromHtml("#" + color).ToArgb(), cell.Style.BackColor.ToArgb());
            }
            Snapshot(form, "calendar-month");
            form.Size = form.MinimumSize;
            Assert.Equal(grid.ClientSize.Height, grid.Rows.Cast<DataGridViewRow>().Sum(r => r.Height) + grid.ColumnHeadersHeight);
            Snapshot(form, "calendar-small");
            grid.CurrentCell = grid[0, 5];
            Press(grid, Keys.Right);
            Assert.Equal(8, month.SelectedIndex);
            Assert.Contains("01 September 2026", Get<Label>(form, "dateLabel").Text);
            Press(grid, Keys.Left);
            Assert.Equal(7, month.SelectedIndex);
            Assert.Contains("31 August 2026", Get<Label>(form, "dateLabel").Text);
            Press(grid, Keys.PageDown);
            Assert.Equal(8, month.SelectedIndex);
            Assert.Contains("30 September 2026", Get<Label>(form, "dateLabel").Text);
            month.SelectedIndex = 11;
            Get<Button>(form, "next").PerformClick();
            Assert.Equal(2027m, year.Value);
            Assert.Equal(0, month.SelectedIndex);
            Get<Button>(form, "previous").PerformClick();
            Assert.Equal(2026m, year.Value);
            Get<Button>(form, "today").PerformClick();
            Assert.Equal(OfficeSession.Today.Month - 1, month.SelectedIndex);
        });
        var final = admin.Calendar(date);
        Assert.Equal(CalendarDayType.Ordinary, final.Resolve(date.AddDays(8), 1).Type);
        Assert.Equal(CalendarDayType.RegularHoliday, final.Resolve(date.AddDays(8), 3).Type);
    }
}
