namespace Ex12;

class Program
{
    static readonly HttpClient client = new HttpClient();

    static async Task Main(string[] args)
    {
        Console.Write("Timeout (ms): ");
        int timeout = int.Parse(Console.ReadLine()!);

        string url = "https://jsonplaceholder.typicode.com/photos";

        Task<string> download = client.GetStringAsync(url);
        Task delay = Task.Delay(timeout);

        Task finished = await Task.WhenAny(download, delay);

        if (finished == delay)
        {
            Console.WriteLine($"Timeout! No answer in {timeout} ms.");
        }
        else
        {
            Console.WriteLine("Download finished in time.");
        }
    }
}
