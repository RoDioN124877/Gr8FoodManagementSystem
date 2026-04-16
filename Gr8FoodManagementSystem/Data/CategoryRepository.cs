using System.Data;

namespace Gr8FoodManagementSystem.Data;

public class CategoryRepository
{
    private readonly DatabaseHelper _databaseHelper;

    public CategoryRepository(DatabaseHelper databaseHelper)
    {
        _databaseHelper = databaseHelper;
    }

    public DataTable GetCategories()
    {
        return _databaseHelper.ExecuteDataTable(
            "SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName;");
    }
}
