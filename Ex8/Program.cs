namespace Ex8;

class Program
{
    static async Task Main(string[] args)
    {
        Task write1 = File.WriteAllTextAsync("monday.txt", "Math, Programming");
        Task write2 = File.WriteAllTextAsync("tuesday.txt", "English, History");
        Task write3 = File.WriteAllTextAsync("wednesday.txt", "PE, Physics");

        await Task.WhenAll(write1, write2, write3);
        Console.WriteLine("3 files saved.");

        Task<string> read1 = File.ReadAllTextAsync("monday.txt");
        Task<string> read2 = File.ReadAllTextAsync("tuesday.txt");
        Task<string> read3 = File.ReadAllTextAsync("wednesday.txt");

        string[] days = await Task.WhenAll(read1, read2, read3);

        Console.WriteLine($"Monday: {days[0]}");
        Console.WriteLine($"Tuesday: {days[1]}");
        Console.WriteLine($"Wednesday: {days[2]}");
    }
}
