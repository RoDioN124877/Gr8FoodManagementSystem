using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Forms;

public abstract class DashboardFormBase : Form
{
    private readonly Label _welcomeLabel;
    private readonly Label _roleLabel;

    protected DashboardFormBase(LoggedInUser currentUser, string title)
    {
        CurrentUser = currentUser;
        Text = title;
        StartPosition = FormStartPosition.CenterScreen;
        Width = 760;
        Height = 420;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        _welcomeLabel = new Label
        {
            Left = 20,
            Top = 20,
            Width = 500,
            Font = new Font("Segoe UI", 12, FontStyle.Bold)
        };

        _roleLabel = new Label
        {
            Left = 20,
            Top = 50,
            Width = 500,
            Font = new Font("Segoe UI", 9, FontStyle.Regular)
        };

        Controls.Add(_welcomeLabel);
        Controls.Add(_roleLabel);

        UpdateHeader();
    }

    protected LoggedInUser CurrentUser { get; }

    protected Button CreateMenuButton(string text, int left, int top, EventHandler onClick)
    {
        var button = new Button
        {
            Text = text,
            Left = left,
            Top = top,
            Width = 220,
            Height = 40
        };

        button.Click += onClick;
        Controls.Add(button);
        return button;
    }

    protected void RefreshCurrentUserData()
    {
        var refreshedUser = AppServices.UserService.GetLoggedInUserById(CurrentUser.UserId);
        if (refreshedUser == null)
        {
            return;
        }

        CurrentUser.LoginId = refreshedUser.LoginId;
        CurrentUser.FullName = refreshedUser.FullName;
        CurrentUser.RoleId = refreshedUser.RoleId;
        CurrentUser.RoleName = refreshedUser.RoleName;
        CurrentUser.WalletBalance = refreshedUser.WalletBalance;
        UpdateHeader();
    }

    private void UpdateHeader()
    {
        _welcomeLabel.Text = $"Welcome, {CurrentUser.FullName}";
        _roleLabel.Text = $"Role: {CurrentUser.RoleName}    Login ID: {CurrentUser.LoginId}";
    }
}
