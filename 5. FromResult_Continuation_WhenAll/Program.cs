using System.Collections.Concurrent;
using System.Diagnostics;

namespace _5._FromResult_Continuation_WhenAll
{
    internal class Program
    {
        public static ConcurrentDictionary<string, string> cashedDownloads = new();
        public static HttpClient client = new();
        public static Task<string> DownloadStringAsync(string url)
        {
            if (cashedDownloads.TryGetValue(url, out string content))
            {
                 return Task.FromResult(content);
            }
            return Task.Run(async () =>
            {
                content = await client.GetStringAsync(url);
                cashedDownloads.TryAdd(url, content);
                return content;
            });
        }
        static async Task Main(string[] args)
        {
            string[] urls = new[]
       {
            "https://learn.microsoft.com/aspnet/core",
            "https://learn.microsoft.com/dotnet",
            "https://learn.microsoft.com/dotnet/architecture/dapr-for-net-developers",
            "https://learn.microsoft.com/dotnet/azure",
            "https://learn.microsoft.com/dotnet/desktop/wpf",
            "https://learn.microsoft.com/dotnet/devops/create-dotnet-github-action",
            "https://learn.microsoft.com/dotnet/machine-learning",
            "https://learn.microsoft.com/xamarin",
            "https://dotnet.microsoft.com/",
            "https://www.microsoft.com"
        };
            Stopwatch stopwatch = Stopwatch.StartNew();
            IEnumerable<Task<string>> downloadsTasks = urls.Select(DownloadStringAsync);

            await Task.WhenAll(downloadsTasks).ContinueWith((downloadsTasks) => {

                stopwatch.Stop();
                string[] result = downloadsTasks.Result;
                int countTasks = result.Count();
                Console.WriteLine("First run, no cache");
                Console.WriteLine($"Count of tasks: {countTasks}  Time mls: {stopwatch.Elapsed.Milliseconds})");
          
            });

            Console.WriteLine("await Task.WhenAll is nonblock");


            stopwatch.Restart();
            downloadsTasks = urls.Select(DownloadStringAsync);
            await Task.WhenAll(downloadsTasks).ContinueWith((downloadsTasks) => {

                stopwatch.Stop();
                string[] result = downloadsTasks.Result;
                int countTasks = result.Count();
                
                Console.WriteLine("Second run, from cache");
                Console.WriteLine($"Count of tasks: {countTasks}  Time mls: {stopwatch.Elapsed.Milliseconds})");
                //Console.WriteLine(result[0]);
            });

            client.Dispose();
            


        }
    }
}
