using System.Data;
using Gr8FoodManagementSystem.Data;
using Gr8FoodManagementSystem.Models;

namespace Gr8FoodManagementSystem.Services;

public class UserService
{
    private readonly UserRepository _userRepository;

    public UserService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public DataTable GetUsers() => _userRepository.GetUsers();

    public DataTable GetRoles() => _userRepository.GetRoles();

    public DataTable GetUsersByRole(string roleName) => _userRepository.GetUsersByRole(roleName);

    public (User User, UserProfile Profile, string RoleName) GetUserDetails(int userId) => _userRepository.GetUserDetails(userId);

    public LoggedInUser? GetLoggedInUserById(int userId) => _userRepository.GetLoggedInUserById(userId);

    public void SaveUser(User user, UserProfile profile) => _userRepository.SaveUser(user, profile);

    public void DeleteUser(int userId, int currentUserId) => _userRepository.DeleteUser(userId, currentUserId);

    public void UpdateOwnProfile(int userId, string loginId, string password, UserProfile profile) =>
        _userRepository.UpdateOwnProfile(userId, loginId, password, profile);
}
