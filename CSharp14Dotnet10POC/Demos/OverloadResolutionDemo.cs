namespace CSharp14Dotnet10POC;

public static class OverloadResolutionDemo
{
    public static void Run()
    {
        Console.WriteLine("--- Overload Resolution Priority Demo ---");

        var calculator = new Calculator();
        calculator.Process(42);  // Will use the preferred overload
        calculator.Process(3.14); // Will use double overload

        Console.WriteLine();
    }
}
