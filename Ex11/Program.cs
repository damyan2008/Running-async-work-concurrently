namespace Ex11;

class Program
{
    static async Task Main(string[] args)
    {
        Console.Write("Server delay (ms): ");
        int delay = int.Parse(Console.ReadLine()!);

        Task<string> waitForServer = await Task.WhenAny(AskServerAsync(2000));
        
        if(delay <= 2000)
        {
            Console.WriteLine($"Answer: {waitForServer.Result}");
        }
        else
        {
            Console.WriteLine($"Timeout! The server did not answer in 2 seconds.");
        }
    }

    static async Task<string> AskServerAsync(int ms)
    {
        await Task.Delay(ms);
        return "Hello from the server";
    }
}
