namespace Ex17;

class Program
{
    static readonly SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
    static int visitors = 0;

    static async Task Main()
    {
        await Task.WhenAll(AddVisitorAsync(), AddVisitorAsync(), AddVisitorAsync());
        Console.WriteLine($"Visitors: {visitors}");
    }

    static async Task AddVisitorAsync()
    {
        await semaphore.WaitAsync();
        try
        {
            int current = visitors;
            await Task.Delay(100);
            visitors = current + 1;
        }
        finally
        {
            semaphore.Release();
        }
    }
}
