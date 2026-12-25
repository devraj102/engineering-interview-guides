// A forward proxy stands in front of people. A reverse proxy stands in front of servers.
// Every program here gets an address of its own on this computer, so we can see who talks to whom.
#:sdk Microsoft.NET.Sdk.Web
using System.Net;
using System.Net.Sockets;

const string Anna = "127.0.0.11", Ben = "127.0.0.12", OfficeProxy = "127.0.0.50";
const string News = "127.0.0.80", Shop = "127.0.0.90", ServerA = "127.0.0.91";
var names = new Dictionary<string, string>
{
    [Anna] = "Anna", [Ben] = "Ben", [OfficeProxy] = "the office proxy",
    [News] = "news.example", [Shop] = "the reverse proxy", [ServerA] = "server A",
};

// two ordinary web servers. Each one says who connected to it
await Start(News, ctx => ctx.Response.WriteAsync($"visitor is {Visitor(ctx)}"));
await Start(ServerA, ctx => ctx.Response.WriteAsync(
    $"visitor is {Visitor(ctx)}, X-Forwarded-For says {Name(ctx.Request.Headers["X-Forwarded-For"]!)}"));

// the forward proxy: asked for ANY website, it checks the list of the company and fetches the page
await Start(OfficeProxy, async ctx =>
{
    string site = ctx.Request.Host.Host;
    if (site == "games.example") { ctx.Response.StatusCode = 403; return; }
    var from = Client(OfficeProxy);
    await ctx.Response.WriteAsync(await from.GetStringAsync($"http://{News}:5080/"));
});

// the reverse proxy: whatever is asked, it goes to OUR server
await Start(Shop, async ctx =>
{
    var request = new HttpRequestMessage(HttpMethod.Get, $"http://{ServerA}:5080{ctx.Request.Path}");
    request.Headers.Add("X-Forwarded-For", ctx.Connection.RemoteIpAddress!.ToString());
    var answer = await Client(Shop).SendAsync(request);
    await ctx.Response.WriteAsync(await answer.Content.ReadAsStringAsync());
});

Console.WriteLine("-- without a proxy");
Console.WriteLine($"Anna reads news.example:   {await Client(Anna).GetStringAsync($"http://{News}:5080/")}");
Console.WriteLine("-- with a forward proxy");
var viaProxy = new WebProxy($"http://{OfficeProxy}:5080");
Console.WriteLine($"Anna reads news.example:   {await Client(Anna, viaProxy).GetStringAsync("http://news.example/")}");
Console.WriteLine($"Ben reads news.example:    {await Client(Ben, viaProxy).GetStringAsync("http://news.example/")}");
var games = await Client(Ben, viaProxy).GetAsync("http://games.example/");
Console.WriteLine($"Ben opens games.example:   {(int)games.StatusCode} {games.ReasonPhrase}");
Console.WriteLine("-- with a reverse proxy");
Console.WriteLine($"Anna opens shop.example:   {await Client(Anna).GetStringAsync($"http://{Shop}:5080/")}");

string Name(string address) => names[address];
string Visitor(HttpContext ctx) => Name(ctx.Connection.RemoteIpAddress!.ToString());

static async Task Start(string address, RequestDelegate answer)
{
    var builder = WebApplication.CreateBuilder();
    builder.Logging.ClearProviders();
    var app = builder.Build();
    app.Urls.Add($"http://{address}:5080");
    app.Run(answer);
    await app.StartAsync();
}

// an HTTP client that connects from the given address
static HttpClient Client(string from, IWebProxy? proxy = null) => new(new SocketsHttpHandler
{
    Proxy = proxy,
    UseProxy = proxy is not null,
    ConnectCallback = async (context, stop) =>
    {
        var socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
        socket.Bind(new IPEndPoint(IPAddress.Parse(from), 0));
        await socket.ConnectAsync(context.DnsEndPoint, stop);
        return new NetworkStream(socket, ownsSocket: true);
    },
});
