namespace Gr8FoodManagementSystem.Models;

public class User
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public string LoginId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
