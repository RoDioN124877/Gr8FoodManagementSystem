using System.Data;
using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Forms;

public class CustomerOrdersForm : Form
{
    private readonly LoggedInUser _currentUser;
    private readonly DataGridView _orderGrid;

    public CustomerOrdersForm(LoggedInUser currentUser)
    {
        _currentUser = currentUser;

        Text = "My Orders";
        Width = 900;
        Height = 560;
        StartPosition = FormStartPosition.CenterParent;

        _orderGrid = UiHelper.CreateReadOnlyGrid(20, 20, 840, 400);

        var refreshButton = new Button { Text = "Refresh", Left = 20, Top = 440, Width = 120, Height = 35 };
        var cancelButton = new Button { Text = "Cancel Order", Left = 150, Top = 440, Width = 140, Height = 35 };
        var feedbackButton = new Button { Text = "Send Feedback", Left = 300, Top = 440, Width = 140, Height = 35 };
        var closeButton = new Button { Text = "Close", Left = 740, Top = 440, Width = 120, Height = 35 };

        refreshButton.Click += (_, _) => LoadOrders();
        cancelButton.Click += CancelButton_Click;
        feedbackButton.Click += (_, _) =>
        {
            new FeedbackManagementForm(_currentUser, false).ShowDialog(this);
            LoadOrders();
        };
        closeButton.Click += (_, _) => Close();

        Controls.Add(_orderGrid);
        Controls.Add(refreshButton);
        Controls.Add(cancelButton);
        Controls.Add(feedbackButton);
        Controls.Add(closeButton);

        LoadOrders();
    }

    private void LoadOrders()
    {
        _orderGrid.DataSource = AppServices.OrderService.GetOrdersForCustomer(_currentUser.UserId);
        _orderGrid.ClearSelection();
    }

    private void CancelButton_Click(object? sender, EventArgs e)
    {
        if (_orderGrid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            UiHelper.ShowError("Please select an order first.");
            return;
        }

        if (!UiHelper.Confirm("Cancel the selected order?"))
        {
            return;
        }

        try
        {
            var orderId = Convert.ToInt32(rowView["OrderId"]);
            AppServices.OrderService.CancelOrder(orderId, _currentUser.UserId);
            _currentUser.WalletBalance = AppServices.OrderService.GetWalletBalance(_currentUser.UserId);
            UiHelper.ShowInfo("Order cancelled successfully and wallet refunded.");
            LoadOrders();
        }
        catch (BusinessException exception)
        {
            UiHelper.ShowError(exception.Message);
        }
        catch (Exception exception)
        {
            UiHelper.ShowError($"Cancellation failed.\n{exception.Message}");
        }
    }
}
