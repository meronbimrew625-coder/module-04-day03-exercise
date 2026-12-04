namespace AddisEats.Catalog;

public class Describer
{
    public void Describe(int value)
    {
        Console.WriteLine($"The int overload was selected: {value}");
    }

    public void Describe(string value)
    {
        Console.WriteLine($"The string overload was selected: {value}");
    }

    public void Describe(decimal value)
    {
        Console.WriteLine($"The decimal overload was selected: {value}");
    }

    // This would not compile:
    // public string Describe(int value) => $"Number: {value}";
    // C# cannot overload methods by return type alone.
}
