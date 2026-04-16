using Gr8FoodManagementSystem.Data;
using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Services;

public class AuthenticationService
{
    private readonly UserRepository _userRepository;

    public AuthenticationService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public LoggedInUser Login(string loginId, string password)
    {
        ValidationHelper.EnsureNotEmpty(loginId, "Login ID");
        ValidationHelper.EnsureNotEmpty(password, "Password");

        var user = _userRepository.GetByCredentials(loginId, password);
        if (user == null)
        {
            throw new BusinessException("Invalid login ID or password.");
        }

        return user;
    }
}
