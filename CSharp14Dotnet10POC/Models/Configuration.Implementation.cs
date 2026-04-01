namespace CSharp14Dotnet10POC;

public partial class Configuration
{
    private string _setting = "Default";
    
    public partial string Setting
    {
        get => _setting;
        set
        {
            Console.WriteLine($"Setting changed from '{_setting}' to '{value}'");
            _setting = value;
        }
    }
}
