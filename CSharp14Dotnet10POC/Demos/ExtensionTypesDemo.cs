namespace CSharp14Dotnet10POC;

public static class ExtensionTypesDemo
{
    public static void Run()
    {
        Console.WriteLine("--- Number Extension Types Demo ---");

        var numbers = new List<int> { 10, 20, 30, 40, 50 };

        Console.WriteLine($"Sum: {numbers.Sum()}");
        Console.WriteLine($"Average: {numbers.Average()}");
        Console.WriteLine($"Max: {numbers.Max()}");
        Console.WriteLine($"Is Even Count: {numbers.IsEvenCount}");
        Console.WriteLine($"Second Largest: {numbers.SecondLargest()}");

        Console.WriteLine();
    }
}
