namespace UnitTests;

public class Test
{
    [Fact]
    public async Task Teste1()
    {
        await Task.Delay(2000);
        Console.WriteLine("T1 fim");
    }

    [Fact]
    public async Task Teste2()
    {
        await Task.Delay(2000);
        Console.WriteLine("T2 fim");
    }
}
