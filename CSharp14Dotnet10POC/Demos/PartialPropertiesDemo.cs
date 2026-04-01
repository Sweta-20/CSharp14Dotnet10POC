namespace CSharp14Dotnet10POC;

public static class PartialPropertiesDemo
{
    public static void Run()
    {
        Console.WriteLine("--- Partial Properties Demo ---");

        var config = new Configuration();
        config.Setting = "Production";
        Console.WriteLine($"Configuration Setting: {config.Setting}");

        Console.WriteLine();
    }
}
