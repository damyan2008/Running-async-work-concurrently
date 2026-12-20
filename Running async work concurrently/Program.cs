using System.Diagnostics;

namespace Running_async_work_concurrently
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            Task espresso = MakeCoffeeAsync("Espresso", 2000);
            Task latte  = MakeCoffeeAsync("Latte", 3000);

            await Task.WhenAll(espresso, latte);

            stopwatch.Stop();
            Console.WriteLine($"Both coffees ready in {stopwatch:F1} seconds");
        }

        static async Task MakeCoffeeAsync(string name, int ms)
        {
            Console.WriteLine($"Making {name}...");
            await Task.Delay(ms);
            Console.WriteLine($"{name} is ready");
        }
    }
}
