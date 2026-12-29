using AutomaticDtr.Services;
using AutomaticDtr.UI;
using Xunit;

namespace AutomaticDtr.Tests;

public sealed class MainFormTests
{
    [Fact]
    public async Task SchemaBrowserFiltersWithoutExposingDatabaseRows()
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                ExerciseForm();
                completion.SetResult();
            }
            catch (Exception ex)
            {
                completion.SetException(ex);
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        await completion.Task.WaitAsync(TimeSpan.FromSeconds(20));
    }

    private static void ExerciseForm()
    {
        var directory = Directory.CreateTempSubdirectory("AutomaticDtr-UI-");
        try
        {
            var service = new DatabaseService(Path.Combine(directory.FullName, "test.db"));
            var fields = service.Initialize();
            using var form = new MainForm(service, fields);
            T ControlOfType<T>(string name) where T : Control =>
                Assert.IsType<T>(Assert.Single(form.Controls.Find(name, true)));

            var grid = ControlOfType<DataGridView>("grid");
            var search = ControlOfType<TextBox>("searchBox");
            var table = ControlOfType<ComboBox>("tableFilter");
            var area = ControlOfType<ListBox>("areaList");
            form.BindingContext = new BindingContext();
            form.PerformLayout();
            Assert.True(grid.ReadOnly);
            Assert.Equal(fields.Count, grid.RowCount);
            Assert.Equal(6, grid.Columns.Count);
            Assert.True(grid.Width > 550 && grid.Height > 200);
            area.SelectedItem = "Employees";
            table.SelectedItem = "wage_history";
            search.Text = "CENTAVOS";
            Assert.Equal(1, grid.RowCount);
            Assert.Equal("rate_centavos", grid.Rows[0].Cells["nameColumn"].Value);
            search.Text = "no matching field";
            Assert.Equal(0, grid.RowCount);
            search.Clear();
            area.SelectedIndex = 0;
            Assert.Equal(fields.Count, grid.RowCount);
            form.Size = form.MinimumSize;
            Assert.True(search.Width > 100);
            Assert.True(grid.Height > 200);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
