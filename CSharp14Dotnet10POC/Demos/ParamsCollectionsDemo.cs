namespace CSharp14Dotnet10POC;

public static class ParamsCollectionsDemo
{
    public static void Run()
    {
        Console.WriteLine("--- Params Collections Demo ---");

        // Works with any collection type now, not just arrays
        PrintNumbers(1, 2, 3, 4, 5);
        PrintItems("apple", "banana", "cherry");

        var numbers = new List<int> { 10, 20, 30 };
        Sum(numbers.ToArray());

        Console.WriteLine();
    }

    static void PrintNumbers(params IEnumerable<int> numbers)
    {
        Console.WriteLine($"Numbers: {string.Join(", ", numbers)}");
    }

    static void PrintItems(params ReadOnlySpan<string> items)
    {
        Console.WriteLine($"Items: {string.Join(", ", items.ToArray())}");
    }

    static int Sum(params int[] numbers)
    {
        int total = numbers.Sum();
        Console.WriteLine($"Sum: {total}");
        return total;
    }
}
