using System;

namespace CSharp14Dotnet10POC;

public static class FieldKeywordDemo
{
    public static void Run()
    {
        Console.WriteLine("--- Field Keyword Demo ---");

        var person = new Person
        {
            FirstName = "John",
            LastName = "Doe",
            Age = 30
        };

        Console.WriteLine($"Person: {person.FullName}");
        Console.WriteLine($"Age: {person.Age}");

        // Try to set invalid age
        person.Age = -5;
        Console.WriteLine($"Age after invalid set: {person.Age}");

        Console.WriteLine();
    }
}
