#:sdk Microsoft.NET.Sdk.Web
#:package Yarp.ReverseProxy@2.3.0
using System.Net;
using System.Net.Sockets;
using Yarp.ReverseProxy.Configuration;

var a = await StartServer("A");
var b = await StartServer("B");
string tcp = StartTcpForwarder(new Uri(a), new Uri(b));      // layer 4
string http = await StartHttpProxy(a, b);                    // layer 7

Console.WriteLine($"layer 4, one client:   {await Ask(tcp, 6)}");
Console.WriteLine($"layer 7, one client:   {await Ask(http, 6)}");
Console.WriteLine($"layer 4, new client:   {await Ask(tcp, 6)}");

static async Task<string> Ask(string url, int times)
{
    using var client = new HttpClient();     // keeps its connection open
    var answers = new List<string>();
    for (int i = 0; i < times; i++)
        answers.Add(await client.GetStringAsync(url));
    return string.Join(" ", answers);
}

static string StartTcpForwarder(params Uri[] servers)
{
    var listener = new TcpListener(IPAddress.Loopback, 0);
    listener.Start();
    int next = 0;
    _ = Task.Run(async () =>
    {
        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            var target = servers[next++ % servers.Length];   // per connection
            _ = Forward(client, target);
        }
    });
    return $"http://{listener.LocalEndpoint}";
}

static async Task Forward(TcpClient client, Uri target)
{
    using var _ = client;
    using var server = new TcpClient();
    await server.ConnectAsync(target.Host, target.Port);
    var one = client.GetStream();
    var two = server.GetStream();
    await Task.WhenAny(one.CopyToAsync(two), two.CopyToAsync(one));
}

static async Task<string> StartHttpProxy(params string[] servers)
{
    var cluster = new ClusterConfig
    {
        ClusterId = "shop",
        LoadBalancingPolicy = "RoundRobin",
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
    return app.Urls.First();
}

static async Task<string> StartServer(string name)
{
    var builder = WebApplication.CreateBuilder();
    builder.Logging.ClearProviders();
    var app = builder.Build();
    app.Urls.Add("http://127.0.0.1:0");
    app.MapGet("/", () => name);
    await app.StartAsync();
    return app.Urls.First();
}
