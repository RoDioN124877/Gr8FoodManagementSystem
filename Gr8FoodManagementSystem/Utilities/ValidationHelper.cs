namespace Gr8FoodManagementSystem.Utilities;

public static class ValidationHelper
{
    public static void EnsureNotEmpty(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BusinessException($"{fieldName} is required.");
        }
    }

    public static void EnsureNonNegative(decimal value, string fieldName)
    {
        if (value < 0)
        {
            throw new BusinessException($"{fieldName} cannot be negative.");
        }
    }

    public static void EnsurePositive(decimal value, string fieldName)
    {
        if (value <= 0)
        {
            throw new BusinessException($"{fieldName} must be greater than zero.");
        }
    }

    public static void EnsurePositive(int value, string fieldName)
    {
        if (value <= 0)
        {
            throw new BusinessException($"{fieldName} must be greater than zero.");
        }
    }
}
