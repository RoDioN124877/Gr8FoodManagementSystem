using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Forms;

public class CustomerDashboardForm : DashboardFormBase
{
    private readonly Label _walletBalanceLabel;
    private readonly NumericUpDown _topUpAmountInput;

    public CustomerDashboardForm(LoggedInUser currentUser) : base(currentUser, "Customer Dashboard")
    {
        _walletBalanceLabel = new Label
        {
            Left = 420,
            Top = 100,
            Width = 250,
            Height = 25,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        var topUpLabel = new Label
        {
            Text = "Top-up Amount",
            Left = 420,
            Top = 145,
            Width = 120
        };

        _topUpAmountInput = new NumericUpDown
        {
            Left = 540,
            Top = 140,
            Width = 130,
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 10000,
            Value = 20
        };

        var topUpButton = new Button
        {
            Text = "Top Up Wallet",
            Left = 420,
            Top = 180,
            Width = 250,
            Height = 35
        };
        topUpButton.Click += TopUpButton_Click;

        CreateMenuButton("Browse Menu and Order", 40, 100, (_, _) =>
        {
            new MenuBrowseOrderForm(CurrentUser).ShowDialog(this);
            RefreshCurrentUserData();
            UpdateWalletLabel();
        });

        CreateMenuButton("My Orders", 40, 150, (_, _) =>
        {
            new CustomerOrdersForm(CurrentUser).ShowDialog(this);
            RefreshCurrentUserData();
            UpdateWalletLabel();
        });

        CreateMenuButton("Send Feedback", 40, 200, (_, _) => new FeedbackManagementForm(CurrentUser, false).ShowDialog(this));
        CreateMenuButton("My Profile", 40, 250, OpenProfile);
        CreateMenuButton("Logout", 40, 300, (_, _) => Close());

        Controls.Add(_walletBalanceLabel);
        Controls.Add(topUpLabel);
        Controls.Add(_topUpAmountInput);
        Controls.Add(topUpButton);

        UpdateWalletLabel();
    }

    private void TopUpButton_Click(object? sender, EventArgs e)
    {
        try
        {
            var newBalance = AppServices.WalletService.TopUpWallet(CurrentUser.UserId, _topUpAmountInput.Value);
            CurrentUser.WalletBalance = newBalance;
            UpdateWalletLabel();
            UiHelper.ShowInfo("Wallet top-up completed successfully.");
        }
        catch (BusinessException exception)
        {
            UiHelper.ShowError(exception.Message);
        }
        catch (Exception exception)
        {
            UiHelper.ShowError($"Top-up failed.\n{exception.Message}");
        }
    }

    private void OpenProfile(object? sender, EventArgs e)
    {
        if (new ProfileForm(CurrentUser).ShowDialog(this) == DialogResult.OK)
        {
            RefreshCurrentUserData();
            UpdateWalletLabel();
        }
    }

    private void UpdateWalletLabel()
    {
        _walletBalanceLabel.Text = $"Wallet Balance: {CurrencyHelper.ToDollarAmount(CurrentUser.WalletBalance)}";
    }
}
