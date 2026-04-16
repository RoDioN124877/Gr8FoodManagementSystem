using Gr8FoodManagementSystem.Models;

namespace Gr8FoodManagementSystem.Forms;

public class AdminDashboardForm : DashboardFormBase
{
    public AdminDashboardForm(LoggedInUser currentUser) : base(currentUser, "System Admin Dashboard")
    {
        CreateMenuButton("User Management", 40, 100, (_, _) => new UserManagementForm(CurrentUser).ShowDialog(this));
        CreateMenuButton("Sales Report", 40, 150, (_, _) => new SalesReportForm().ShowDialog(this));
        CreateMenuButton("My Profile", 40, 200, OpenProfile);
        CreateMenuButton("Logout", 40, 250, (_, _) => Close());
    }

    private void OpenProfile(object? sender, EventArgs e)
    {
        if (new ProfileForm(CurrentUser).ShowDialog(this) == DialogResult.OK)
        {
            RefreshCurrentUserData();
        }
    }
}
