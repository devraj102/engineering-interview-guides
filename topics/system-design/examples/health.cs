#:sdk Microsoft.NET.Sdk.Web
#:package Yarp.ReverseProxy@2.3.0
using Yarp.ReverseProxy.Configuration;

foreach (bool checks in new[] { false, true })
{
    var a = await Start(app => Server(app, "A"));
    var b = await Start(app => Server(app, "B"));
    var proxy = await StartProxy(checks, a.Urls.First(), b.Urls.First());
    using var client = new HttpClient { BaseAddress = new(proxy.Urls.First()) };

    Console.WriteLine(checks ? "-- health check every second" : "-- no checks");
    Console.WriteLine($"both up:           {await Ask(client, 6)}");
    await b.StopAsync();                                   // B dies
    Console.WriteLine($"B has just died:   {await Ask(client, 6)}");
    await Task.Delay(TimeSpan.FromSeconds(4));
    Console.WriteLine($"4 seconds later:   {await Ask(client, 6)}");
}

static void Server(WebApplication app, string name)
{
    app.MapGet("/", () => name);
    app.MapGet("/health", () => "ok");
}

static async Task<string> Ask(HttpClient client, int times)
{
    var answers = new List<string>();
    for (int i = 0; i < times; i++)
    {
        var response = await client.GetAsync("/");
        answers.Add(response.IsSuccessStatusCode
            ? await response.Content.ReadAsStringAsync()
            : $"{(int)response.StatusCode}");
    }
    return string.Join(" ", answers);
}

static Task<WebApplication> StartProxy(bool checks, params string[] servers)
{
    var cluster = new ClusterConfig
    {
        ClusterId = "shop",
        LoadBalancingPolicy = "RoundRobin",
        HealthCheck = new HealthCheckConfig
        {
            Active = new ActiveHealthCheckConfig
            {
                Enabled = checks,
                Interval = TimeSpan.FromSeconds(1),
                Timeout = TimeSpan.FromSeconds(0.5),
                Path = "/health",
                Policy = "ConsecutiveFailures",    // 2 failures in a row
            },
        },
        Destinations = servers.ToDictionary(
            s => s, s => new DestinationConfig { Address = s }),
    };
    return Proxy(cluster);
}

static Task<WebApplication> Proxy(ClusterConfig cluster)
{
    var route = new RouteConfig
    {
        RouteId = "all",
        ClusterId = cluster.ClusterId,
        Match = new RouteMatch { Path = "{**path}" },
    };
    var builder = WebApplication.CreateBuilder();
    builder.Logging.ClearProviders();
    builder.Services.AddReverseProxy().LoadFromMemory([route], [cluster]);
    var app = builder.Build();
    app.Urls.Add("http://127.0.0.1:0");
    app.MapReverseProxy();
    return app.StartAsync().ContinueWith(_ => app);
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
