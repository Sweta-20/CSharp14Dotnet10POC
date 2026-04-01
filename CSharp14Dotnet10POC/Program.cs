using System;

namespace CSharp14Dotnet10POC;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== C# 14 Features Demo ===\n");

        // 1. Extension Types Demo
        ExtensionTypesDemo.Run();

        // 2. Field Keyword Demo
        FieldKeywordDemo.Run();

        // 3. Params Collections Demo
        ParamsCollectionsDemo.Run();

        // 4. Lock Object Demo
        LockObjectDemo.Run();

        // 5. Overload Resolution Priority Demo
        OverloadResolutionDemo.Run();

        // 6. Partial Properties Demo
        PartialPropertiesDemo.Run();

        Console.WriteLine("\n=== All Demos Complete ===");
    }
}
