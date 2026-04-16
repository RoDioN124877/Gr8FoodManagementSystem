using Gr8FoodManagementSystem.Models;

namespace Gr8FoodManagementSystem.Forms;

public class ChefDashboardForm : DashboardFormBase
{
    public ChefDashboardForm(LoggedInUser currentUser) : base(currentUser, "Chef Dashboard")
    {
        CreateMenuButton("Menu Management", 40, 100, (_, _) => new MenuManagementForm().ShowDialog(this));
        CreateMenuButton("Order Status Management", 40, 150, (_, _) => new OrderStatusManagementForm(CurrentUser).ShowDialog(this));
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
