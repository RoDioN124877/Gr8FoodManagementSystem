using System.Data;
using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Forms;

public class UserManagementForm : Form
{
    private readonly LoggedInUser _currentUser;
    private readonly DataGridView _userGrid;
    private readonly TextBox _loginIdTextBox;
    private readonly TextBox _passwordTextBox;
    private readonly TextBox _fullNameTextBox;
    private readonly TextBox _emailTextBox;
    private readonly TextBox _phoneTextBox;
    private readonly TextBox _addressTextBox;
    private readonly ComboBox _roleComboBox;
    private readonly NumericUpDown _walletBalanceInput;
    private readonly CheckBox _activeCheckBox;
    private int _selectedUserId;

    public UserManagementForm(LoggedInUser currentUser)
    {
        _currentUser = currentUser;

        Text = "User Management";
        Width = 1120;
        Height = 640;
        StartPosition = FormStartPosition.CenterParent;

        _userGrid = UiHelper.CreateReadOnlyGrid(20, 20, 680, 540);
        _userGrid.SelectionChanged += UserGrid_SelectionChanged;

        Controls.Add(_userGrid);
        Controls.Add(new Label { Text = "Login ID", Left = 730, Top = 30, Width = 120 });
        Controls.Add(new Label { Text = "Password", Left = 730, Top = 70, Width = 120 });
        Controls.Add(new Label { Text = "Full Name", Left = 730, Top = 110, Width = 120 });
        Controls.Add(new Label { Text = "Email", Left = 730, Top = 150, Width = 120 });
        Controls.Add(new Label { Text = "Phone", Left = 730, Top = 190, Width = 120 });
        Controls.Add(new Label { Text = "Address", Left = 730, Top = 230, Width = 120 });
        Controls.Add(new Label { Text = "Role", Left = 730, Top = 310, Width = 120 });
        Controls.Add(new Label { Text = "Wallet Balance", Left = 730, Top = 350, Width = 120 });

        _loginIdTextBox = new TextBox { Left = 850, Top = 25, Width = 220 };
        _passwordTextBox = new TextBox { Left = 850, Top = 65, Width = 220 };
        _fullNameTextBox = new TextBox { Left = 850, Top = 105, Width = 220 };
        _emailTextBox = new TextBox { Left = 850, Top = 145, Width = 220 };
        _phoneTextBox = new TextBox { Left = 850, Top = 185, Width = 220 };
        _addressTextBox = new TextBox { Left = 850, Top = 225, Width = 220, Height = 70, Multiline = true };
        _roleComboBox = new ComboBox { Left = 850, Top = 305, Width = 220 };
        _walletBalanceInput = new NumericUpDown
        {
            Left = 850,
            Top = 345,
            Width = 220,
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 100000
        };
        _activeCheckBox = new CheckBox { Text = "Active", Left = 850, Top = 385, Width = 100, Checked = true };

        _roleComboBox.SelectedIndexChanged += (_, _) => UpdateWalletInputState();

        var saveButton = new Button { Text = "Save User", Left = 730, Top = 430, Width = 160, Height = 35 };
        var clearButton = new Button { Text = "New / Clear", Left = 910, Top = 430, Width = 160, Height = 35 };
        var deleteButton = new Button { Text = "Delete User", Left = 730, Top = 480, Width = 160, Height = 35 };
        var refreshButton = new Button { Text = "Refresh", Left = 910, Top = 480, Width = 160, Height = 35 };

        saveButton.Click += SaveButton_Click;
        clearButton.Click += (_, _) => ClearForm();
        deleteButton.Click += DeleteButton_Click;
        refreshButton.Click += (_, _) => LoadUsers();

        Controls.Add(_loginIdTextBox);
        Controls.Add(_passwordTextBox);
        Controls.Add(_fullNameTextBox);
        Controls.Add(_emailTextBox);
        Controls.Add(_phoneTextBox);
        Controls.Add(_addressTextBox);
        Controls.Add(_roleComboBox);
        Controls.Add(_walletBalanceInput);
        Controls.Add(_activeCheckBox);
        Controls.Add(saveButton);
        Controls.Add(clearButton);
        Controls.Add(deleteButton);
        Controls.Add(refreshButton);

        LoadRoles();
        LoadUsers();
        ClearForm();
    }

    private void LoadRoles()
    {
        UiHelper.BindComboBox(_roleComboBox, AppServices.UserService.GetRoles(), "RoleId", "RoleName");
    }

    private void LoadUsers()
    {
        _userGrid.DataSource = AppServices.UserService.GetUsers();
        _userGrid.ClearSelection();
    }

    private void UserGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_userGrid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        _selectedUserId = Convert.ToInt32(rowView["UserId"]);
        var details = AppServices.UserService.GetUserDetails(_selectedUserId);

        _loginIdTextBox.Text = details.User.LoginId;
        _passwordTextBox.Text = details.User.Password;
        _fullNameTextBox.Text = details.Profile.FullName;
        _emailTextBox.Text = details.Profile.Email;
        _phoneTextBox.Text = details.Profile.Phone;
        _addressTextBox.Text = details.Profile.Address;
        _roleComboBox.SelectedValue = details.User.RoleId;
        _walletBalanceInput.Value = details.Profile.WalletBalance;
        _activeCheckBox.Checked = details.User.IsActive;
        UpdateWalletInputState();
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        try
        {
            var user = new User
            {
                UserId = _selectedUserId,
                LoginId = _loginIdTextBox.Text.Trim(),
                Password = _passwordTextBox.Text,
                RoleId = Convert.ToInt32(_roleComboBox.SelectedValue),
                IsActive = _activeCheckBox.Checked
            };

            var profile = new UserProfile
            {
                UserId = _selectedUserId,
                FullName = _fullNameTextBox.Text.Trim(),
                Email = _emailTextBox.Text.Trim(),
                Phone = _phoneTextBox.Text.Trim(),
                Address = _addressTextBox.Text.Trim(),
                WalletBalance = _roleComboBox.Text == ApplicationConstants.Roles.Customer ? _walletBalanceInput.Value : 0
            };

            AppServices.UserService.SaveUser(user, profile);
            UiHelper.ShowInfo("User saved successfully.");
            LoadUsers();
            ClearForm();
        }
        catch (BusinessException exception)
        {
            UiHelper.ShowError(exception.Message);
        }
        catch (Exception exception)
        {
            UiHelper.ShowError($"User save failed.\n{exception.Message}");
        }
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (_selectedUserId == 0)
        {
            UiHelper.ShowError("Please select a user to delete.");
            return;
        }

        if (!UiHelper.Confirm("Are you sure you want to delete the selected user?"))
        {
            return;
        }

        try
        {
            AppServices.UserService.DeleteUser(_selectedUserId, _currentUser.UserId);
            UiHelper.ShowInfo("User deleted successfully.");
            LoadUsers();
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
        _selectedUserId = 0;
        _loginIdTextBox.Clear();
        _passwordTextBox.Clear();
        _fullNameTextBox.Clear();
        _emailTextBox.Clear();
        _phoneTextBox.Clear();
        _addressTextBox.Clear();
        _roleComboBox.SelectedIndex = 0;
        _walletBalanceInput.Value = 0;
        _activeCheckBox.Checked = true;
        UpdateWalletInputState();
    }

    private void UpdateWalletInputState()
    {
        var isCustomer = _roleComboBox.Text == ApplicationConstants.Roles.Customer;
        _walletBalanceInput.Enabled = isCustomer;

        if (!isCustomer)
        {
            _walletBalanceInput.Value = 0;
        }
    }
}
