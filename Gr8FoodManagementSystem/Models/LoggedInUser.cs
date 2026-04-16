namespace Gr8FoodManagementSystem.Models;

public class LoggedInUser
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string LoginId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public decimal WalletBalance { get; set; }
}
