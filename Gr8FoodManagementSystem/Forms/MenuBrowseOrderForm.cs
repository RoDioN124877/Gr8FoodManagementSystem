using System.ComponentModel;
using System.Data;
using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Forms;

public class MenuBrowseOrderForm : Form
{
    private readonly LoggedInUser _currentUser;
    private readonly DataGridView _menuGrid;
    private readonly DataGridView _cartGrid;
    private readonly ComboBox _categoryComboBox;
    private readonly NumericUpDown _quantityInput;
    private readonly BindingList<CartItem> _cartItems = new();
    private readonly Label _walletBalanceLabel;
    private readonly Label _totalLabel;

    public MenuBrowseOrderForm(LoggedInUser currentUser)
    {
        _currentUser = currentUser;

        Text = "Browse Menu and Order";
        Width = 1180;
        Height = 640;
        StartPosition = FormStartPosition.CenterParent;

        _categoryComboBox = new ComboBox { Left = 20, Top = 20, Width = 220 };
        _categoryComboBox.SelectedIndexChanged += (_, _) => LoadMenuItems();

        _menuGrid = UiHelper.CreateReadOnlyGrid(20, 60, 540, 470);
        _cartGrid = UiHelper.CreateReadOnlyGrid(600, 60, 540, 400);

        _quantityInput = new NumericUpDown
        {
            Left = 250,
            Top = 20,
            Width = 80,
            Minimum = 1,
            Maximum = 20,
            Value = 1
        };

        var addToCartButton = new Button { Text = "Add To Cart", Left = 350, Top = 17, Width = 120, Height = 30 };
        var removeFromCartButton = new Button { Text = "Remove Selected", Left = 600, Top = 480, Width = 140, Height = 35 };
        var placeOrderButton = new Button { Text = "Place Order", Left = 990, Top = 480, Width = 150, Height = 35 };

        addToCartButton.Click += AddToCartButton_Click;
        removeFromCartButton.Click += RemoveFromCartButton_Click;
        placeOrderButton.Click += PlaceOrderButton_Click;

        _walletBalanceLabel = new Label { Left = 600, Top = 20, Width = 240, Height = 25, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        _totalLabel = new Label { Left = 850, Top = 20, Width = 290, Height = 25, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

        Controls.Add(new Label { Text = "Category", Left = 20, Top = 0, Width = 100 });
        Controls.Add(new Label { Text = "Quantity", Left = 250, Top = 0, Width = 80 });
        Controls.Add(_categoryComboBox);
        Controls.Add(_quantityInput);
        Controls.Add(addToCartButton);
        Controls.Add(_walletBalanceLabel);
        Controls.Add(_totalLabel);
        Controls.Add(_menuGrid);
        Controls.Add(_cartGrid);
        Controls.Add(removeFromCartButton);
        Controls.Add(placeOrderButton);

        LoadCategories();
        RefreshWalletBalance();
        RefreshCartGrid();
    }

    private void LoadCategories()
    {
        UiHelper.BindComboBox(_categoryComboBox, AppServices.MenuService.GetCategories(), "CategoryId", "CategoryName", "All Categories");
    }

    private void LoadMenuItems()
    {
        if (_categoryComboBox.SelectedValue == null)
        {
            return;
        }

        var categoryId = Convert.ToInt32(_categoryComboBox.SelectedValue);
        _menuGrid.DataSource = AppServices.MenuService.GetMenuItems(false, categoryId == 0 ? null : categoryId);
        _menuGrid.ClearSelection();
    }

    private void AddToCartButton_Click(object? sender, EventArgs e)
    {
        if (_menuGrid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            UiHelper.ShowError("Please select a menu item first.");
            return;
        }

        var menuItemId = Convert.ToInt32(rowView["MenuItemId"]);
        var existingItem = _cartItems.FirstOrDefault(item => item.MenuItemId == menuItemId);

        if (existingItem == null)
        {
            _cartItems.Add(new CartItem
            {
                MenuItemId = menuItemId,
                ItemName = Convert.ToString(rowView["ItemName"]) ?? string.Empty,
                CategoryName = Convert.ToString(rowView["CategoryName"]) ?? string.Empty,
                Quantity = Convert.ToInt32(_quantityInput.Value),
                UnitPrice = Convert.ToDecimal(rowView["Price"])
            });
        }
        else
        {
            existingItem.Quantity += Convert.ToInt32(_quantityInput.Value);
        }

        RefreshCartGrid();
    }

    private void RemoveFromCartButton_Click(object? sender, EventArgs e)
    {
        if (_cartGrid.CurrentRow?.DataBoundItem is not CartItem selectedItem)
        {
            UiHelper.ShowError("Please select a cart item to remove.");
            return;
        }

        _cartItems.Remove(selectedItem);
        RefreshCartGrid();
    }

    private void PlaceOrderButton_Click(object? sender, EventArgs e)
    {
        if (_cartItems.Count == 0)
        {
            UiHelper.ShowError("Your cart is empty.");
            return;
        }

        if (!UiHelper.Confirm("Confirm this order and deduct the total amount from the wallet?"))
        {
            return;
        }

        try
        {
            var orderId = AppServices.OrderService.PlaceOrder(_currentUser.UserId, _cartItems.ToList());
            _cartItems.Clear();
            RefreshCartGrid();
            RefreshWalletBalance();
            UiHelper.ShowInfo($"Order #{orderId} was placed successfully.");
        }
        catch (BusinessException exception)
        {
            UiHelper.ShowError(exception.Message);
        }
        catch (Exception exception)
        {
            UiHelper.ShowError($"Order placement failed.\n{exception.Message}");
        }
    }

    private void RefreshCartGrid()
    {
        _cartGrid.DataSource = null;
        _cartGrid.DataSource = _cartItems;
        _totalLabel.Text = $"Cart Total: {CurrencyHelper.ToDollarAmount(_cartItems.Sum(item => item.LineTotal))}";
    }

    private void RefreshWalletBalance()
    {
        _currentUser.WalletBalance = AppServices.OrderService.GetWalletBalance(_currentUser.UserId);
        _walletBalanceLabel.Text = $"Wallet Balance: {CurrencyHelper.ToDollarAmount(_currentUser.WalletBalance)}";
    }
}
