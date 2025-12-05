namespace Basic._00.HelloWorld;
/**
 * 这个类主要测试ide环境是否正常
 */
public class HelloWorld
{
    private string? _testString;
    // Getter Setter
    public String TestString
    {
        get => _testString ?? "";
        set => _testString = value;
    }
    public void Print()
    {
        Console.WriteLine(_testString);
    }
}