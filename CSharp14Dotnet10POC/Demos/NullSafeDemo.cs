namespace CSharp14Dotnet10POC.Demos;

public static class NullSafeDemo
{
    public static class NullSafeUserDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Null-Safe Assignment (User Profile) ===\n");

            User? user = null;

            if (user == null)
            {
                user = new User();
            }
            user.Name = "Johon";
            Console.WriteLine($"OLD: User Name = {user.Name}");

            user = null;

            (user ??= new User()).Name = "Bob";
            Console.WriteLine($"MODERN: User Name = {user.Name}");
        }
    }

}

public class User
{
    public string? Name { get; set; }
}
