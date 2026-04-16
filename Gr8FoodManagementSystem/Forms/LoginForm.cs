using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Forms;

public class LoginForm : Form
{
    private readonly TextBox _loginIdTextBox;
    private readonly TextBox _passwordTextBox;

    public LoginForm()
    {
        Text = "Gr8Food Management System - Login";
        Width = 420;
        Height = 260;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var titleLabel = new Label
        {
            Text = "Gr8Food Management System",
            Left = 70,
            Top = 20,
            Width = 260,
            Height = 30,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var loginIdLabel = new Label { Text = "Login ID", Left = 40, Top = 80, Width = 100 };
        _loginIdTextBox = new TextBox { Left = 150, Top = 75, Width = 200 };

        var passwordLabel = new Label { Text = "Password", Left = 40, Top = 120, Width = 100 };
        _passwordTextBox = new TextBox { Left = 150, Top = 115, Width = 200, PasswordChar = '*' };

        var loginButton = new Button { Text = "Login", Left = 150, Top = 160, Width = 95, Height = 35 };
        var exitButton = new Button { Text = "Exit", Left = 255, Top = 160, Width = 95, Height = 35 };

        loginButton.Click += LoginButton_Click;
        exitButton.Click += (_, _) => Close();

        AcceptButton = loginButton;

        Controls.Add(titleLabel);
        Controls.Add(loginIdLabel);
        Controls.Add(_loginIdTextBox);
        Controls.Add(passwordLabel);
        Controls.Add(_passwordTextBox);
        Controls.Add(loginButton);
        Controls.Add(exitButton);
    }

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        try
        {
            var loggedInUser = AppServices.AuthenticationService.Login(_loginIdTextBox.Text.Trim(), _passwordTextBox.Text);
            OpenDashboard(loggedInUser);
        }
        catch (BusinessException exception)
        {
            UiHelper.ShowError(exception.Message);
        }
        catch (Exception exception)
        {
            UiHelper.ShowError($"Login failed.\n{exception.Message}");
        }
    }

    private void OpenDashboard(LoggedInUser loggedInUser)
    {
        Form dashboard = loggedInUser.RoleName switch
        {
            var role when role == ApplicationConstants.Roles.SystemAdmin => new AdminDashboardForm(loggedInUser),
            var role when role == ApplicationConstants.Roles.Manager => new ManagerDashboardForm(loggedInUser),
            var role when role == ApplicationConstants.Roles.Chef => new ChefDashboardForm(loggedInUser),
            var role when role == ApplicationConstants.Roles.Customer => new CustomerDashboardForm(loggedInUser),
            _ => throw new BusinessException("The user role is not configured in the application.")
        };

        Hide();
        dashboard.ShowDialog(this);
        _passwordTextBox.Clear();
        Show();
        Activate();
    }
}
