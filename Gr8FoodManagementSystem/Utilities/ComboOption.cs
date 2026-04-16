namespace Gr8FoodManagementSystem.Utilities;

public class ComboOption
{
    public int Value { get; set; }
    public string Text { get; set; } = string.Empty;

    public override string ToString()
    {
        return Text;
    }
}
