#:sdk Microsoft.NET.Sdk.Web
// A payment service that is slow today. The shop gives up after 1 second
// and tries again.
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder();
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

int charged = 0;
ConcurrentDictionary<string, Lazy<Task<string>>> known = new();

app.MapPost("/pay", () => Charge());
app.MapPost("/pay-with-key", (HttpRequest request) =>
    known.GetOrAdd(request.Headers["Idempotency-Key"]!, _ => new(Charge)).Value);
await app.StartAsync();

await Checkout("/pay");
await Checkout("/pay-with-key");
await app.StopAsync();

async Task<string> Charge()
{
    await Task.Delay(1_500);                 // slow
    return $"payment {Interlocked.Increment(ref charged)}";
}

async Task Checkout(string path)
{
    charged = 0;
    using var client = new HttpClient { BaseAddress = new(app.Urls.First()) };
    client.Timeout = TimeSpan.FromSeconds(1);
    client.DefaultRequestHeaders.Add("Idempotency-Key", "order-7");
    for (int attempt = 1; attempt <= 3; attempt++)
    {
        try
        {
            var answer = await client.PostAsync(path, null);
            Console.WriteLine($"  attempt {attempt}: "
                + await answer.Content.ReadAsStringAsync());
            break;
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine($"  attempt {attempt}: no answer in 1 second");
        }
    }
    await Task.Delay(2_000);
    Console.WriteLine($"{path}: charged: {charged}");
}
