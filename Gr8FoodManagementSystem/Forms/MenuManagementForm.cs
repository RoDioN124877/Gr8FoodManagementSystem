using System.Data;
using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Forms;

public class MenuManagementForm : Form
{
    private readonly DataGridView _menuGrid;
    private readonly ComboBox _categoryComboBox;
    private readonly TextBox _itemNameTextBox;
    private readonly TextBox _descriptionTextBox;
    private readonly NumericUpDown _priceInput;
    private readonly CheckBox _availableCheckBox;
    private int _selectedMenuItemId;

    public MenuManagementForm()
    {
        Text = "Menu Management";
        Width = 1080;
        Height = 620;
        StartPosition = FormStartPosition.CenterParent;

        _menuGrid = UiHelper.CreateReadOnlyGrid(20, 20, 660, 520);
        _menuGrid.SelectionChanged += MenuGrid_SelectionChanged;

        Controls.Add(_menuGrid);
        Controls.Add(new Label { Text = "Category", Left = 710, Top = 30, Width = 120 });
        Controls.Add(new Label { Text = "Item Name", Left = 710, Top = 70, Width = 120 });
        Controls.Add(new Label { Text = "Description", Left = 710, Top = 110, Width = 120 });
        Controls.Add(new Label { Text = "Price", Left = 710, Top = 220, Width = 120 });

        _categoryComboBox = new ComboBox { Left = 830, Top = 25, Width = 220 };
        _itemNameTextBox = new TextBox { Left = 830, Top = 65, Width = 220 };
        _descriptionTextBox = new TextBox { Left = 830, Top = 105, Width = 220, Height = 90, Multiline = true };
        _priceInput = new NumericUpDown
        {
            Left = 830,
            Top = 215,
            Width = 220,
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 10000,
            Value = 1
        };
        _availableCheckBox = new CheckBox { Text = "Available", Left = 830, Top = 255, Width = 100, Checked = true };

        var saveButton = new Button { Text = "Save Item", Left = 710, Top = 320, Width = 160, Height = 35 };
        var clearButton = new Button { Text = "New / Clear", Left = 890, Top = 320, Width = 160, Height = 35 };
        var deleteButton = new Button { Text = "Delete Item", Left = 710, Top = 370, Width = 160, Height = 35 };
        var refreshButton = new Button { Text = "Refresh", Left = 890, Top = 370, Width = 160, Height = 35 };

        saveButton.Click += SaveButton_Click;
        clearButton.Click += (_, _) => ClearForm();
        deleteButton.Click += DeleteButton_Click;
        refreshButton.Click += (_, _) => LoadMenuItems();

        Controls.Add(_categoryComboBox);
        Controls.Add(_itemNameTextBox);
        Controls.Add(_descriptionTextBox);
        Controls.Add(_priceInput);
        Controls.Add(_availableCheckBox);
        Controls.Add(saveButton);
        Controls.Add(clearButton);
        Controls.Add(deleteButton);
        Controls.Add(refreshButton);

        LoadCategories();
        LoadMenuItems();
        ClearForm();
    }

    private void LoadCategories()
    {
        UiHelper.BindComboBox(_categoryComboBox, AppServices.MenuService.GetCategories(), "CategoryId", "CategoryName");
    }

    private void LoadMenuItems()
    {
        _menuGrid.DataSource = AppServices.MenuService.GetMenuItems(true);
        _menuGrid.ClearSelection();
    }

    private void MenuGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_menuGrid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        _selectedMenuItemId = Convert.ToInt32(rowView["MenuItemId"]);
        _categoryComboBox.SelectedValue = Convert.ToInt32(rowView["CategoryId"]);
        _itemNameTextBox.Text = Convert.ToString(rowView["ItemName"]);
        _descriptionTextBox.Text = Convert.ToString(rowView["Description"]);
        _priceInput.Value = Convert.ToDecimal(rowView["Price"]);
        _availableCheckBox.Checked = Convert.ToBoolean(rowView["IsAvailable"]);
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        try
        {
            var menuItem = new MenuItem
            {
                MenuItemId = _selectedMenuItemId,
                CategoryId = Convert.ToInt32(_categoryComboBox.SelectedValue),
                ItemName = _itemNameTextBox.Text.Trim(),
                Description = _descriptionTextBox.Text.Trim(),
                Price = _priceInput.Value,
                IsAvailable = _availableCheckBox.Checked
            };

            AppServices.MenuService.SaveMenuItem(menuItem);
            UiHelper.ShowInfo("Menu item saved successfully.");
            LoadMenuItems();
            ClearForm();
        }
        catch (BusinessException exception)
        {
            UiHelper.ShowError(exception.Message);
        }
        catch (Exception exception)
        {
            UiHelper.ShowError($"Menu save failed.\n{exception.Message}");
        }
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (_selectedMenuItemId == 0)
        {
            UiHelper.ShowError("Please select a menu item to delete.");
            return;
        }

        if (!UiHelper.Confirm("Are you sure you want to delete the selected menu item?"))
        {
            return;
        }

        try
        {
            AppServices.MenuService.DeleteMenuItem(_selectedMenuItemId);
            UiHelper.ShowInfo("Menu item deleted successfully.");
            LoadMenuItems();
            ClearForm();
        }
        catch (BusinessException exception)
        {
            UiHelper.ShowError(exception.Message);
        }
        catch (Exception exception)
        {
            UiHelper.ShowError($"Delete failed.\n{exception.Message}");
        }
    }

    private void ClearForm()
    {
        _selectedMenuItemId = 0;
        _categoryComboBox.SelectedIndex = 0;
        _itemNameTextBox.Clear();
        _descriptionTextBox.Clear();
        _priceInput.Value = 1;
        _availableCheckBox.Checked = true;
    }
}
