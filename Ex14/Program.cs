namespace Ex14;

class Program
{
    static async Task Main()
    {
        try
        {
            await SaveGameAsync();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("Program finished.");
    }

    static async Task SaveGameAsync()
    {
        await Task.Delay(500);
        throw new InvalidOperationException("Disk is full");
    }

}
