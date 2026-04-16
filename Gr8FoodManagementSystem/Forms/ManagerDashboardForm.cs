using Gr8FoodManagementSystem.Models;

namespace Gr8FoodManagementSystem.Forms;

public class ManagerDashboardForm : DashboardFormBase
{
    public ManagerDashboardForm(LoggedInUser currentUser) : base(currentUser, "Manager Dashboard")
    {
        CreateMenuButton("Feedback Management", 40, 100, (_, _) => new FeedbackManagementForm(CurrentUser, true).ShowDialog(this));
        CreateMenuButton("Wallet Report", 40, 150, (_, _) => new WalletReportForm().ShowDialog(this));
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
