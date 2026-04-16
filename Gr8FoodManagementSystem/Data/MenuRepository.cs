using System.Data;
using Microsoft.Data.SqlClient;
using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Data;

public class MenuRepository
{
    private readonly DatabaseHelper _databaseHelper;

    public MenuRepository(DatabaseHelper databaseHelper)
    {
        _databaseHelper = databaseHelper;
    }

    public DataTable GetMenuItems(bool includeUnavailable, int? categoryId = null)
    {
        return _databaseHelper.ExecuteDataTable(
            @"SELECT
                mi.MenuItemId,
                mi.CategoryId,
                mi.ItemName,
                c.CategoryName,
                mi.[Description],
                mi.Price,
                mi.IsAvailable
              FROM MenuItems mi
              INNER JOIN Categories c ON c.CategoryId = mi.CategoryId
              WHERE (@CategoryId = 0 OR mi.CategoryId = @CategoryId)
                AND (@IncludeUnavailable = 1 OR mi.IsAvailable = 1)
              ORDER BY c.CategoryName, mi.ItemName;",
            new SqlParameter("@CategoryId", categoryId ?? 0),
            new SqlParameter("@IncludeUnavailable", includeUnavailable));
    }

    public void SaveMenuItem(MenuItem menuItem)
    {
        ValidationHelper.EnsureNotEmpty(menuItem.ItemName, "Item name");
        ValidationHelper.EnsurePositive(menuItem.Price, "Price");

        if (menuItem.MenuItemId == 0)
        {
            _databaseHelper.ExecuteNonQuery(
                @"INSERT INTO MenuItems (CategoryId, ItemName, [Description], Price, IsAvailable)
                  VALUES (@CategoryId, @ItemName, @Description, @Price, @IsAvailable);",
                new SqlParameter("@CategoryId", menuItem.CategoryId),
                new SqlParameter("@ItemName", menuItem.ItemName),
                new SqlParameter("@Description", menuItem.Description),
                new SqlParameter("@Price", menuItem.Price),
                new SqlParameter("@IsAvailable", menuItem.IsAvailable));
        }
        else
        {
            if (_databaseHelper.ExecuteNonQuery(
                    @"UPDATE MenuItems
                      SET CategoryId = @CategoryId,
                          ItemName = @ItemName,
                          [Description] = @Description,
                          Price = @Price,
                          IsAvailable = @IsAvailable
                      WHERE MenuItemId = @MenuItemId;",
                    new SqlParameter("@CategoryId", menuItem.CategoryId),
                    new SqlParameter("@ItemName", menuItem.ItemName),
                    new SqlParameter("@Description", menuItem.Description),
                    new SqlParameter("@Price", menuItem.Price),
                    new SqlParameter("@IsAvailable", menuItem.IsAvailable),
                    new SqlParameter("@MenuItemId", menuItem.MenuItemId)) == 0)
            {
                throw new BusinessException("Menu item was not found.");
            }
        }
    }

    public void DeleteMenuItem(int menuItemId)
    {
        var referenceCount = Convert.ToInt32(_databaseHelper.ExecuteScalar(
            "SELECT COUNT(*) FROM OrderItems WHERE MenuItemId = @MenuItemId;",
            new SqlParameter("@MenuItemId", menuItemId)) ?? 0);

        if (referenceCount > 0)
        {
            throw new BusinessException("This menu item already appears in orders. Mark it as unavailable instead of deleting it.");
        }

        if (_databaseHelper.ExecuteNonQuery(
                "DELETE FROM MenuItems WHERE MenuItemId = @MenuItemId;",
                new SqlParameter("@MenuItemId", menuItemId)) == 0)
        {
            throw new BusinessException("Menu item was not found.");
        }
    }
}
