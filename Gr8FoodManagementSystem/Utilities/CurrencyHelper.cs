using System.Globalization;

namespace Gr8FoodManagementSystem.Utilities;

public static class CurrencyHelper
{
    private static readonly CultureInfo UsCulture = CultureInfo.GetCultureInfo("en-US");

    public static string ToDollarAmount(decimal amount)
    {
        return amount.ToString("C2", UsCulture);
    }
}
