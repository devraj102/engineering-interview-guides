// Two slow pages. Does a server with twice the cores help? A real web server and 40 customers.
#:sdk Microsoft.NET.Sdk.Web
#:property Optimize=true
#:property NoWarn=CA1416
using System.Diagnostics;
using System.Security.Cryptography;

if (args is ["server", _]) { await RunServer(int.Parse(args[1])); return; }

Console.WriteLine("                                 pages/s   time    CPU");
await Try("page A: calculates, 2 cores", "/a", cores: 2, queryMs: 400);
await Try("page A: calculates, 4 cores", "/a", cores: 4, queryMs: 400);
await Try("page B: slow query, 2 cores", "/b", cores: 2, queryMs: 400);
await Try("page B: slow query, 4 cores", "/b", cores: 4, queryMs: 400);
await Try("page B: fast query, 2 cores", "/b", cores: 2, queryMs: 40);

static async Task Try(string name, string page, int cores, int queryMs)
{
    var start = new ProcessStartInfo(Environment.ProcessPath!, $"server {queryMs}");
    start.Environment["DOTNET_PROCESSOR_COUNT"] = $"{cores}";
    start.Environment["DOTNET_gcServer"] = "0";
    using var server = Process.Start(start)!;
    server.ProcessorAffinity = (nint)(cores == 2 ? 0b101 : 0b1010101);
    using var client = new HttpClient { BaseAddress = new("http://127.0.0.1:5091") };
    while (true)
        try { await client.GetStringAsync("/"); break; }
        catch (HttpRequestException) { await Task.Delay(50); }
    await Load(client, page, 1);                                            // warm up
    server.Refresh();
    var cpuBefore = server.TotalProcessorTime;
    var clock = Stopwatch.StartNew();
    int pages = await Load(client, page, 5);
    double seconds = clock.Elapsed.TotalSeconds;
    server.Refresh();
    double cpu = (server.TotalProcessorTime - cpuBefore).TotalSeconds / seconds / cores;
    Console.WriteLine($"{name}   {pages / seconds,10:F0}   {seconds * 1000 * 40 / pages,5:F0} ms  {cpu,4:P0}");
    server.Kill();
    server.WaitForExit();
}

static async Task<int> Load(HttpClient client, string page, double seconds)
{
    int pages = 0;
    var clock = Stopwatch.StartNew();
    await Task.WhenAll(Enumerable.Range(0, 40).Select(async _ =>
    {
        while (clock.Elapsed.TotalSeconds < seconds)
        {
            await client.GetStringAsync(page);
            Interlocked.Increment(ref pages);
        }
    }));
    return pages;
}

static async Task RunServer(int queryMs)
{
    var builder = WebApplication.CreateBuilder();
    builder.Logging.ClearProviders();
    var app = builder.Build();
    var connections = new SemaphoreSlim(10);        // the program may open 10 connections
    app.MapGet("/", () => "ready");
    app.MapGet("/a", () =>
    {
        var data = new byte[64];
        for (int i = 0; i < 25_000; i++) SHA256.HashData(data, data);
        return Convert.ToHexString(data);
    });
    app.MapGet("/b", async () =>
    {
        await connections.WaitAsync();              // wait for a free connection
        try { await Task.Delay(queryMs); }          // the database is working
        finally { connections.Release(); }
        return "page B";
    });
    await app.RunAsync("http://127.0.0.1:5091");
}
