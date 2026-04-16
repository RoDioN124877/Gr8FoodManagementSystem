using System.Data;
using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Forms;

public class OrderStatusManagementForm : Form
{
    private readonly LoggedInUser _currentUser;
    private readonly DataGridView _orderGrid;
    private readonly ComboBox _statusComboBox;

    public OrderStatusManagementForm(LoggedInUser currentUser)
    {
        _currentUser = currentUser;

        Text = "Order Status Management";
        Width = 920;
        Height = 560;
        StartPosition = FormStartPosition.CenterParent;

        _orderGrid = UiHelper.CreateReadOnlyGrid(20, 20, 860, 380);
        _statusComboBox = new ComboBox
        {
            Left = 20,
            Top = 430,
            Width = 220,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        _statusComboBox.Items.AddRange(new object[]
        {
            ApplicationConstants.OrderStatuses.Pending,
            ApplicationConstants.OrderStatuses.InProgress,
            ApplicationConstants.OrderStatuses.Completed
        });

        var updateButton = new Button { Text = "Update Status", Left = 260, Top = 425, Width = 160, Height = 35 };
        var refreshButton = new Button { Text = "Refresh", Left = 430, Top = 425, Width = 120, Height = 35 };

        updateButton.Click += UpdateButton_Click;
        refreshButton.Click += (_, _) => LoadOrders();

        Controls.Add(_orderGrid);
        Controls.Add(new Label { Text = "New Status", Left = 20, Top = 405, Width = 120 });
        Controls.Add(_statusComboBox);
        Controls.Add(updateButton);
        Controls.Add(refreshButton);

        LoadOrders();
    }

    private void LoadOrders()
    {
        _orderGrid.DataSource = AppServices.OrderService.GetOrdersForChef();
        _orderGrid.ClearSelection();
    }

    private void UpdateButton_Click(object? sender, EventArgs e)
    {
        if (_orderGrid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            UiHelper.ShowError("Please select an order first.");
            return;
        }

        if (_statusComboBox.SelectedItem == null)
        {
            UiHelper.ShowError("Please select a status.");
            return;
        }

        try
        {
            var orderId = Convert.ToInt32(rowView["OrderId"]);
            var newStatus = _statusComboBox.SelectedItem.ToString() ?? string.Empty;
            AppServices.OrderService.UpdateOrderStatus(orderId, _currentUser.UserId, newStatus);
            UiHelper.ShowInfo("Order status updated successfully.");
            LoadOrders();
        }
        catch (BusinessException exception)
        {
            UiHelper.ShowError(exception.Message);
        }
        catch (Exception exception)
        {
            UiHelper.ShowError($"Status update failed.\n{exception.Message}");
        }
    }
}
