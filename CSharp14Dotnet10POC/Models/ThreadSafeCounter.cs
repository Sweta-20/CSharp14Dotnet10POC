namespace CSharp14Dotnet10POC;
//.net 10
public class ThreadSafeCounter
{
    //Old way : private readonly object _lock = new object();
    private readonly Lock _lock = new Lock();
    private int _value = 0;

    public int Value => _value;

    public void Increment()
    {
        lock (_lock)
        {
            _value++;
            Console.WriteLine($"Thread {Environment.CurrentManagedThreadId}: Incremented to {_value}");
        }
    }
}
