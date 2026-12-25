// How many pages per second can a server make? A real web server, limited to 1, 2 or 4 cores.
#:sdk Microsoft.NET.Sdk.Web
#:property Optimize=true
#:property NoWarn=CA1416
using System.Diagnostics;
using System.Security.Cryptography;

if (args is ["server", _]) { await RunServer(long.Parse(args[1])); return; }

long steps = StepsFor(milliseconds: 25);     // measured once, then the same work for every run

Console.WriteLine("            one customer      64 customers");
foreach (string page in new[] { "/calculate", "/calculate-and-wait" })
{
    Console.WriteLine(page);
    foreach (int cores in new[] { 1, 2, 4 })
    {
        using var server = StartServer(cores, steps);
        using var client = new HttpClient { BaseAddress = new("http://127.0.0.1:5090") };
        await UntilReady(client);
        await Load(client, page, customers: 8, seconds: 2);                 // warm up
        var (_, alone) = await Load(client, page, customers: 1, seconds: 2);
        var (perSecond, _) = await Load(client, page, customers: 64, seconds: 4);
        Console.WriteLine($"  {cores} core(s)   {alone,4:F0} ms a page   {perSecond,4:F0} pages/s");
        server.Kill();
        server.WaitForExit();
    }
}

// each customer asks for the next page as soon as the last one has arrived
static async Task<(double PerSecond, double AverageMs)> Load(
    HttpClient client, string page, int customers, double seconds)
{
    int pages = 0;
    var clock = Stopwatch.StartNew();
    await Task.WhenAll(Enumerable.Range(0, customers).Select(async _ =>
    {
        while (clock.Elapsed.TotalSeconds < seconds)
        {
            await client.GetStringAsync(page);
            Interlocked.Increment(ref pages);
        }
    }));
    double took = clock.Elapsed.TotalSeconds;
    return (pages / took, took * 1000 * customers / pages);
}

static Process StartServer(int cores, long steps)
{
    var start = new ProcessStartInfo(Environment.ProcessPath!, $"server {steps}");
    start.Environment["DOTNET_PROCESSOR_COUNT"] = $"{cores}";
    start.Environment["DOTNET_gcServer"] = "0";
    var server = Process.Start(start)!;
    // every second logical processor, so that two of them never share one real core
    server.ProcessorAffinity = (nint)(cores switch { 1 => 0b1, 2 => 0b101, _ => 0b1010101 });
    return server;
}

static async Task UntilReady(HttpClient client)
{
    while (true)
        try { await client.GetStringAsync("/"); return; }
        catch (HttpRequestException) { await Task.Delay(50); }
}

static async Task RunServer(long steps)
{
    var builder = WebApplication.CreateBuilder();
    builder.Logging.ClearProviders();
    var app = builder.Build();
    app.MapGet("/", () => "ready");
    app.MapGet("/calculate", () => Calculate(steps));
    app.MapGet("/calculate-and-wait", async () =>
    {
        string page = Calculate(steps);
        await Task.Delay(200);              // wait for another system
        return page;
    });
    await app.RunAsync("http://127.0.0.1:5090");
}

// work for the processor that can't be skipped: hash 64 bytes again and again
static string Calculate(long steps)
{
    var data = new byte[64];
    for (long i = 0; i < steps; i++) SHA256.HashData(data, data);
    return Convert.ToHexString(data);
}

// how many steps does one core of this computer make in the given time?
static long StepsFor(double milliseconds)
{
    Calculate(200_000);                                             // warm up
    var clock = Stopwatch.StartNew();
    Calculate(1_000_000);
    return (long)(1_000_000 / clock.Elapsed.TotalMilliseconds * milliseconds);
}
