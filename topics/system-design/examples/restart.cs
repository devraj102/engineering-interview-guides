// The app server restarts. What does Anna notice? With real ASP.NET Core sessions.
#:sdk Microsoft.NET.Sdk.Web
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

Console.WriteLine("-- sessions and cache in the memory of the app server");
await Day(() => NewStore());                       // every start begins with an empty memory
Console.WriteLine("-- sessions and cache on a server of their own");
var cacheServer = NewStore();                      // stays alive when the app restarts
await Day(() => cacheServer);

static async Task Day(Func<IDistributedCache> store)
{
    using var browser = new HttpClient { BaseAddress = new("http://127.0.0.1:5092") };
    var app = await Start(store());
    await browser.GetStringAsync("/login");
    await browser.GetStringAsync("/helmet");
    Console.WriteLine($"before the restart:   {await browser.GetStringAsync("/helmet")}");
    await app.StopAsync();
    app = await Start(store());
    Console.WriteLine($"after the restart:    {await browser.GetStringAsync("/helmet")}");
    await app.StopAsync();
}

static async Task<WebApplication> Start(IDistributedCache store)
{
    var builder = WebApplication.CreateBuilder();
    builder.Logging.ClearProviders();
    builder.Services.AddSingleton(store);
    builder.Services.AddSession();
    var app = builder.Build();
    app.Urls.Add("http://127.0.0.1:5092");
    app.UseSession();
    app.MapGet("/login", (HttpContext http) => http.Session.SetString("name", "Anna"));
    app.MapGet("/helmet", async (HttpContext http, IDistributedCache cache) =>
    {
        string who = http.Session.GetString("name") ?? "please log in";
        string from = await cache.GetStringAsync("helmet") is null ? "database" : "cache";
        await cache.SetStringAsync("helmet", "49 euros");
        return $"{who}, price from the {from}";
    });
    await app.StartAsync();
    return app;
}

static IDistributedCache NewStore() =>
    new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
