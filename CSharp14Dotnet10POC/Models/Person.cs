using System;

namespace CSharp14Dotnet10POC;
//C# 14 feature field
public class Person
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";

    public int Age
    {
        get;
        set
        {
            if (value >= 0 && value <= 150)
                field = value;   
            else
                Console.WriteLine($"Invalid age {value}, keeping previous value");
        }
    }

    public string FullName => $"{FirstName} {LastName}";
}
