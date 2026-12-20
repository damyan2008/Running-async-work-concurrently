using System.Data;
using System.Diagnostics;

namespace Ex4;

class Program
{
    static async Task Main(string[] args)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        Task<int> row1 = RollDiceAsync();
        Task<int> row2 = RollDiceAsync();
        Task<int> row3 = RollDiceAsync();

        int[] rows = await Task.WhenAll(row1, row2, row3);
        stopwatch.Stop();

        int sum = 0;
        for (int i = 0; i < rows.Length; i++)
        {
            Console.WriteLine($"Player {i+1}: {rows[i]}");
            sum += rows[i];
        }
        Console.WriteLine($"Total: {sum}");
        Console.WriteLine($"Took {stopwatch.Elapsed.TotalSeconds:F1} seconds");
    }

    static async Task<int> RollDiceAsync()
    {
        Random random = new Random(1);
        await Task.Delay(1000);
        return random.Next(7);
    }
}
