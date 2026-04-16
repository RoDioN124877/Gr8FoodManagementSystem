using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Forms;

public class ProfileForm : Form
{
    private readonly LoggedInUser _currentUser;
    private readonly TextBox _loginIdTextBox;
    private readonly TextBox _passwordTextBox;
    private readonly TextBox _fullNameTextBox;
    private readonly TextBox _emailTextBox;
    private readonly TextBox _phoneTextBox;
    private readonly TextBox _addressTextBox;

    public ProfileForm(LoggedInUser currentUser)
    {
        _currentUser = currentUser;

        Text = "My Profile";
        Width = 540;
        Height = 430;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Controls.Add(new Label { Text = "Login ID", Left = 30, Top = 30, Width = 100 });
        Controls.Add(new Label { Text = "Password", Left = 30, Top = 70, Width = 100 });
        Controls.Add(new Label { Text = "Full Name", Left = 30, Top = 110, Width = 100 });
        Controls.Add(new Label { Text = "Email", Left = 30, Top = 150, Width = 100 });
        Controls.Add(new Label { Text = "Phone", Left = 30, Top = 190, Width = 100 });
        Controls.Add(new Label { Text = "Address", Left = 30, Top = 230, Width = 100 });

        _loginIdTextBox = new TextBox { Left = 140, Top = 25, Width = 330 };
        _passwordTextBox = new TextBox { Left = 140, Top = 65, Width = 330 };
        _fullNameTextBox = new TextBox { Left = 140, Top = 105, Width = 330 };
        _emailTextBox = new TextBox { Left = 140, Top = 145, Width = 330 };
        _phoneTextBox = new TextBox { Left = 140, Top = 185, Width = 330 };
        _addressTextBox = new TextBox { Left = 140, Top = 225, Width = 330, Height = 70, Multiline = true };

        var saveButton = new Button { Text = "Save", Left = 280, Top = 320, Width = 90, Height = 35 };
        var closeButton = new Button { Text = "Close", Left = 380, Top = 320, Width = 90, Height = 35 };

        saveButton.Click += SaveButton_Click;
        closeButton.Click += (_, _) => Close();

        Controls.Add(_loginIdTextBox);
        Controls.Add(_passwordTextBox);
        Controls.Add(_fullNameTextBox);
        Controls.Add(_emailTextBox);
        Controls.Add(_phoneTextBox);
        Controls.Add(_addressTextBox);
        Controls.Add(saveButton);
        Controls.Add(closeButton);

        LoadProfile();
    }

    private void LoadProfile()
    {
        var details = AppServices.UserService.GetUserDetails(_currentUser.UserId);
        _loginIdTextBox.Text = details.User.LoginId;
        _passwordTextBox.Text = details.User.Password;
        _fullNameTextBox.Text = details.Profile.FullName;
        _emailTextBox.Text = details.Profile.Email;
        _phoneTextBox.Text = details.Profile.Phone;
        _addressTextBox.Text = details.Profile.Address;
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        try
        {
            var profile = new UserProfile
            {
                UserId = _currentUser.UserId,
                FullName = _fullNameTextBox.Text.Trim(),
                Email = _emailTextBox.Text.Trim(),
                Phone = _phoneTextBox.Text.Trim(),
                Address = _addressTextBox.Text.Trim()
            };

            AppServices.UserService.UpdateOwnProfile(
                _currentUser.UserId,
                _loginIdTextBox.Text.Trim(),
                _passwordTextBox.Text,
                profile);

            var refreshedUser = AppServices.UserService.GetLoggedInUserById(_currentUser.UserId);
            if (refreshedUser != null)
            {
                _currentUser.LoginId = refreshedUser.LoginId;
                _currentUser.FullName = refreshedUser.FullName;
                _currentUser.RoleId = refreshedUser.RoleId;
                _currentUser.RoleName = refreshedUser.RoleName;
                _currentUser.WalletBalance = refreshedUser.WalletBalance;
            }

            UiHelper.ShowInfo("Profile updated successfully.");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (BusinessException exception)
        {
            UiHelper.ShowError(exception.Message);
        }
        catch (Exception exception)
        {
            UiHelper.ShowError($"Profile update failed.\n{exception.Message}");
        }
    }
}
