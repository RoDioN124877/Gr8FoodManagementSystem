using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Forms;

public class SalesReportForm : Form
{
    private readonly ComboBox _monthComboBox;
    private readonly ComboBox _yearComboBox;
    private readonly ComboBox _categoryComboBox;
    private readonly ComboBox _chefComboBox;
    private readonly DataGridView _reportGrid;
    private readonly Label _totalSalesLabel;

    public SalesReportForm()
    {
        Text = "Sales Report";
        Width = 1120;
        Height = 640;
        StartPosition = FormStartPosition.CenterParent;

        _monthComboBox = CreateOptionComboBox(20, 30, 150, CreateMonthOptions());
        _yearComboBox = CreateOptionComboBox(190, 30, 150, CreateYearOptions());
        _categoryComboBox = new ComboBox { Left = 360, Top = 30, Width = 180 };
        _chefComboBox = new ComboBox { Left = 560, Top = 30, Width = 180 };
        var applyButton = new Button { Text = "Apply Filters", Left = 760, Top = 27, Width = 130, Height = 30 };
        applyButton.Click += (_, _) => LoadReport();

        _reportGrid = UiHelper.CreateReadOnlyGrid(20, 80, 1060, 470);
        _totalSalesLabel = new Label { Left = 20, Top = 565, Width = 300, Height = 25, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

        Controls.Add(new Label { Text = "Month", Left = 20, Top = 10, Width = 100 });
        Controls.Add(new Label { Text = "Year", Left = 190, Top = 10, Width = 100 });
        Controls.Add(new Label { Text = "Category", Left = 360, Top = 10, Width = 100 });
        Controls.Add(new Label { Text = "Chef", Left = 560, Top = 10, Width = 100 });
        Controls.Add(_monthComboBox);
        Controls.Add(_yearComboBox);
        Controls.Add(_categoryComboBox);
        Controls.Add(_chefComboBox);
        Controls.Add(applyButton);
        Controls.Add(_reportGrid);
        Controls.Add(_totalSalesLabel);

        LoadLookups();
        LoadReport();
    }

    private void LoadLookups()
    {
        UiHelper.BindComboBox(_categoryComboBox, AppServices.ReportService.GetCategories(), "CategoryId", "CategoryName", "All Categories");
        UiHelper.BindComboBox(_chefComboBox, AppServices.ReportService.GetChefs(), "UserId", "FullName", "All Chefs");
    }

    private void LoadReport()
    {
        var month = ((ComboOption)_monthComboBox.SelectedItem).Value;
        var year = ((ComboOption)_yearComboBox.SelectedItem).Value;
        var categoryId = Convert.ToInt32(_categoryComboBox.SelectedValue);
        var chefUserId = Convert.ToInt32(_chefComboBox.SelectedValue);

        _reportGrid.DataSource = AppServices.ReportService.GetSalesReport(month, year, categoryId, chefUserId);
        _totalSalesLabel.Text = $"Total Sales: {CurrencyHelper.ToDollarAmount(AppServices.ReportService.GetTotalSales(month, year, categoryId, chefUserId))}";
    }

    private static ComboBox CreateOptionComboBox(int left, int top, int width, List<ComboOption> options)
    {
        var comboBox = new ComboBox
        {
            Left = left,
            Top = top,
            Width = width,
            DropDownStyle = ComboBoxStyle.DropDownList,
            DataSource = options
        };
        return comboBox;
    }

    private static List<ComboOption> CreateMonthOptions()
    {
        var options = new List<ComboOption> { new() { Value = 0, Text = "All Months" } };
        for (var month = 1; month <= 12; month++)
        {
            options.Add(new ComboOption { Value = month, Text = month.ToString() });
        }

        return options;
    }

    private static List<ComboOption> CreateYearOptions()
    {
        var currentYear = DateTime.Now.Year;
        return new List<ComboOption>
        {
            new() { Value = 0, Text = "All Years" },
            new() { Value = currentYear - 1, Text = (currentYear - 1).ToString() },
            new() { Value = currentYear, Text = currentYear.ToString() },
            new() { Value = currentYear + 1, Text = (currentYear + 1).ToString() }
        };
    }
}
