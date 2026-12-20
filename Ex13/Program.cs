namespace Ex13;

class Program
{
    static async Task Main(string[] args)
    {
        Console.Write("Ticket number: ");
        int n = int.Parse(Console.ReadLine()!);

        try
        {
            string result = await CheckTicketAsync(n);
            Console.WriteLine(result);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Next, please!");
        }
    }

    static async Task<string> CheckTicketAsync(int number)
    {
        await Task.Delay(500);

        if (number <= 0)
        {
            throw new ArgumentException("Invalid ticket number");
        }
        else
        {
            return $"Ticket {number} is valid";
        }
    }
}
