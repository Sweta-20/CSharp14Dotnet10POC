using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CSharp14Dotnet10POC;

public static class LockObjectDemo
{
    public static void Run()
    {
        Console.WriteLine("--- Lock Object Demo ---");

        var counter = new ThreadSafeCounter();

        var tasks = new List<Task>();
        for (int i = 0; i < 5; i++)
        {
            tasks.Add(Task.Run(() => counter.Increment()));
        }

        Task.WaitAll(tasks.ToArray());
        Console.WriteLine($"Final counter value: {counter.Value}");

        Console.WriteLine();
    }
}
