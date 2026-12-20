using System.Diagnostics;
using System.Text.Json;

namespace Ex7;

class Program
{
    static async Task Main(string[] args)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        Task<Post> post1 = GetPostAsync(1);
        Task<Post> post2 = GetPostAsync(2);
        Task<Post> post3 = GetPostAsync(3);

        Post[] posts = await Task.WhenAll(post1, post2, post3);

        stopwatch.Stop();
        foreach(Post post in posts)
        {
            Console.WriteLine($"Post {post.Id}: {post.Title}");
        }
        Console.WriteLine($"Downloaded {posts.Length} posts in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
    }
    static readonly HttpClient client = new HttpClient();

    static async Task<Post> GetPostAsync(int id)
    {
        string json = await client.GetStringAsync($"https://jsonplaceholder.typicode.com/posts/{id}");

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        return JsonSerializer.Deserialize<Post>(json, options)!;
    }
}
