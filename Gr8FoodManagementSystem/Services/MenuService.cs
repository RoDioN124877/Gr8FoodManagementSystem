using System.Data;
using Gr8FoodManagementSystem.Data;
using Gr8FoodManagementSystem.Models;

namespace Gr8FoodManagementSystem.Services;

public class MenuService
{
    private readonly MenuRepository _menuRepository;
    private readonly CategoryRepository _categoryRepository;

    public MenuService(MenuRepository menuRepository, CategoryRepository categoryRepository)
    {
        _menuRepository = menuRepository;
        _categoryRepository = categoryRepository;
    }

    public DataTable GetCategories() => _categoryRepository.GetCategories();

    public DataTable GetMenuItems(bool includeUnavailable, int? categoryId = null) => _menuRepository.GetMenuItems(includeUnavailable, categoryId);

    public void SaveMenuItem(MenuItem menuItem) => _menuRepository.SaveMenuItem(menuItem);

    public void DeleteMenuItem(int menuItemId) => _menuRepository.DeleteMenuItem(menuItemId);
}
