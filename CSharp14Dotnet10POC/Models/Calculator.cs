using System;
using System.Runtime.CompilerServices;

namespace CSharp14Dotnet10POC;

public class Calculator
{
    // This overload will be preferred when both match
    [OverloadResolutionPriority(1)]
    public void Process(int value)
    {
        Console.WriteLine($"Processing int (PREFERRED): {value}");
    }

    public void Process(long value)
    {
        Console.WriteLine($"Processing long: {value}");
    }

    public void Process(double value)
    {
        Console.WriteLine($"Processing double: {value}");
    }
}
