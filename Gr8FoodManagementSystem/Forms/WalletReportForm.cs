using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Forms;

public class WalletReportForm : Form
{
    private readonly ComboBox _customerComboBox;
    private readonly ComboBox _monthComboBox;
    private readonly ComboBox _yearComboBox;
    private readonly DataGridView _reportGrid;
    private readonly Label _summaryLabel;

    public WalletReportForm()
    {
        Text = "Wallet Report";
        Width = 1100;
        Height = 620;
        StartPosition = FormStartPosition.CenterParent;

        _customerComboBox = new ComboBox { Left = 20, Top = 30, Width = 220 };
        _monthComboBox = CreateOptionComboBox(260, 30, 150, CreateMonthOptions());
        _yearComboBox = CreateOptionComboBox(430, 30, 150, CreateYearOptions());
        var applyButton = new Button { Text = "Apply Filters", Left = 600, Top = 27, Width = 130, Height = 30 };
        applyButton.Click += (_, _) => LoadReport();

        _reportGrid = UiHelper.CreateReadOnlyGrid(20, 80, 1040, 450);
        _summaryLabel = new Label { Left = 20, Top = 545, Width = 800, Height = 25, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

        Controls.Add(new Label { Text = "Customer", Left = 20, Top = 10, Width = 100 });
        Controls.Add(new Label { Text = "Month", Left = 260, Top = 10, Width = 100 });
        Controls.Add(new Label { Text = "Year", Left = 430, Top = 10, Width = 100 });
        Controls.Add(_customerComboBox);
        Controls.Add(_monthComboBox);
        Controls.Add(_yearComboBox);
        Controls.Add(applyButton);
        Controls.Add(_reportGrid);
        Controls.Add(_summaryLabel);

        LoadCustomers();
        LoadReport();
    }

    private void LoadCustomers()
    {
        UiHelper.BindComboBox(_customerComboBox, AppServices.ReportService.GetCustomers(), "UserId", "FullName", "All Customers");
    }

    private void LoadReport()
    {
        var customerId = Convert.ToInt32(_customerComboBox.SelectedValue);
        var month = ((ComboOption)_monthComboBox.SelectedItem).Value;
        var year = ((ComboOption)_yearComboBox.SelectedItem).Value;

        _reportGrid.DataSource = AppServices.ReportService.GetWalletReport(customerId, month, year);
        var summary = AppServices.ReportService.GetWalletSummary(customerId, month, year);
        _summaryLabel.Text =
            $"Top-up: {CurrencyHelper.ToDollarAmount(summary.TopUp)}    Usage: {CurrencyHelper.ToDollarAmount(summary.Payment)}    Refund: {CurrencyHelper.ToDollarAmount(summary.Refund)}";
    }

    private static ComboBox CreateOptionComboBox(int left, int top, int width, List<ComboOption> options)
    {
        return new ComboBox
        {
            Left = left,
            Top = top,
            Width = width,
            DropDownStyle = ComboBoxStyle.DropDownList,
            DataSource = options
        };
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
