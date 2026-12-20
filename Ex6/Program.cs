using System.Diagnostics;

namespace Ex6;

class Program
{
    static async Task Main()
    {
        string[] students = { "Ana", "Boris", "Maria", "Petar", "Vlad" };
        Stopwatch stopwatch = Stopwatch.StartNew();

        List<Task<int>> points = new List<Task<int>> ();
        foreach (string student in students)
        {
            points.Add(GetPointsAsync(student));
        }

        int[] waitedPoints = await Task.WhenAll(points);

        for(int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"{students[i]}: {waitedPoints[i]} points");
        }

        stopwatch.Stop();
        Console.WriteLine($"All tests checked in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
    }

    static async Task<int> GetPointsAsync(string student)
    {
        await Task.Delay(1000);
        switch (student)
        {
            case "Ana": return 85;
            case "Boris": return 72;
            case "Maria": return 91;
            case "Petar": return 64;
            default: return 58;
        }
    }

}
