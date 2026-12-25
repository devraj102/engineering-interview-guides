#:sdk Microsoft.NET.Sdk.Web
#:package Yarp.ReverseProxy@2.3.0
using Yarp.ReverseProxy.Configuration;

bool databaseUp = true;

foreach (var (check, policy) in new[]
{
    ("/health-deep", "HealthyAndUnknown"),      // fails closed
    ("/health-deep", "HealthyOrPanic"),         // YARP's default
    ("/health", "HealthyAndUnknown"),
})
{
    databaseUp = true;
    var a = await Start(Server);
    var b = await Start(Server);
    var proxy = await StartProxy(check, policy, a.Urls.First(), b.Urls.First());
    using var client = new HttpClient { BaseAddress = new(proxy.Urls.First()) };

    databaseUp = false;
    await Task.Delay(TimeSpan.FromSeconds(4));       // let the checks run

    var products = await client.GetAsync("/products");     // from memory
    var orders = await client.GetAsync("/orders");         // needs database
    Console.WriteLine($"{check,-13}{policy,-19}"
        + $"products {(int)products.StatusCode}   "
        + $"orders {(int)orders.StatusCode}");
}

void Server(WebApplication app)
{
    app.MapGet("/health", () => Results.Ok());                 // shallow
    app.MapGet("/health-deep", () =>                           // deep
        databaseUp ? Results.Ok() : Results.StatusCode(503));
    app.MapGet("/products", () => "helmet, lock");
    app.MapGet("/orders", () =>
        databaseUp ? Results.Ok() : Results.StatusCode(500));
}

static async Task<WebApplication> StartProxy(
    string path, string policy, params string[] servers)
{
    var cluster = new ClusterConfig
    {
        ClusterId = "shop",
        HealthCheck = new HealthCheckConfig
        {
            AvailableDestinationsPolicy = policy,
            Active = new ActiveHealthCheckConfig
            {
                Enabled = true,
                Interval = TimeSpan.FromSeconds(1),
                Path = path,
                Policy = "ConsecutiveFailures",
            },
        },
        Destinations = servers.ToDictionary(
            s => s, s => new DestinationConfig { Address = s }),
    };
    var route = new RouteConfig
    {
        RouteId = "all",
        ClusterId = "shop",
        Match = new RouteMatch { Path = "{**path}" },
    };
    var builder = WebApplication.CreateBuilder();
    builder.Logging.ClearProviders();
    builder.Services.AddReverseProxy().LoadFromMemory([route], [cluster]);
    var app = builder.Build();
    app.Urls.Add("http://127.0.0.1:0");
    app.MapReverseProxy();
    await app.StartAsync();
    return app;
}

static async Task<WebApplication> Start(Action<WebApplication> map)
{
    var builder = WebApplication.CreateBuilder();
    builder.Logging.ClearProviders();
    var app = builder.Build();
    app.Urls.Add("http://127.0.0.1:0");
    map(app);
    await app.StartAsync();
    return app;
}
