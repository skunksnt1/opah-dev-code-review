using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

public class Downloader
{
    private static readonly HttpClient http = new HttpClient();
    private static readonly ConcurrentBag<string> cache = new ConcurrentBag<string>();

    public static async Task Main(string[] args)
    {
        var tasks = new List<Task>();
        for (int i = 0; i < 10; i++)
        {
            var url = $"https://example.com/data/{i}";
            tasks.Add(DownloadAsync(url));
        }

        Console.WriteLine("Downloads started");
        try
        {
            await Task.WhenAll(tasks);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Pelo menos um download falhou: {ex.Message}");
        }
        Console.WriteLine($"Cache size: {cache.Count}");
    }

    private static async Task DownloadAsync(string url)
    {
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            var data = await http.GetStringAsync(url, cts.Token);
            cache.Add(data);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Falha ao baixar {url}: {ex.Message}");
        }
    }
}
