namespace Ex9;

class Program
{
    static async Task Main(string[] args)
    {
        Task<string> mario = DeliverAsync("Mario", 3000);
        Task<string> luigi = DeliverAsync("Luigi", 1500);
        Task<string> roma = DeliverAsync("Roma", 2500);

        Console.WriteLine("Ordering from 3 pizzerias...");
        Task<string> name = await Task.WhenAny(mario, luigi, roma);

        Console.WriteLine($"First pizza from: {name.Result}");
    }

    static async Task<string> DeliverAsync(string pizzeria, int ms)
    {
        await Task.Delay(ms);
        return pizzeria;
    }
}
