using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

/// <summary>Helper for the examples in the book. For trying things out only.</summary>
static class Try
{
    /// <summary>Response headers that Send prints, if they are there.</summary>
    public static string[] Show { get; set; } = [];

    /// <summary>A normal builder with a fixed environment and no log output.</summary>
    public static WebApplicationBuilder Builder(string environment = "Production")
    {
        var builder = WebApplication.CreateBuilder(
            new WebApplicationOptions { EnvironmentName = environment });
        builder.Logging.ClearProviders();
        return builder;
    }

    /// <summary>
    /// Starts the application on a free port, sends the requests one after the other,
    /// prints the answers and stops the application. A request looks like this:
    /// "POST /orders X-User:asha {"id":7}"
    /// </summary>
    public static async Task Send(this WebApplication app, params string[] requests)
    {
        await app.Listen();
        using var http = app.Client();
        foreach (var request in requests)
        {
            Console.WriteLine($"> {request}");
            Console.WriteLine($"< {await Answer(http, Parse(request))}");
        }
        await app.StopAsync();
    }

    public static async Task Listen(this WebApplication app)
    {
        app.Urls.Add("http://127.0.0.1:0");
        await app.StartAsync();
    }

    public static HttpClient Client(this WebApplication app) =>
        new(new HttpClientHandler { AllowAutoRedirect = false })
        {
            BaseAddress = new Uri(app.Urls.First())
        };

    static HttpRequestMessage Parse(string request)
    {
        var bodyStart = request.IndexOfAny(['{', '"']);
        var head = bodyStart < 0 ? request : request[..bodyStart];
        var parts = head.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var message = new HttpRequestMessage(new HttpMethod(parts[0]), parts[1]);
        foreach (var header in parts[2..])
        {
            var colon = header.IndexOf(':');
            message.Headers.TryAddWithoutValidation(header[..colon], header[(colon + 1)..]);
        }
        if (bodyStart >= 0)
            message.Content = new StringContent(
                request[bodyStart..], Encoding.UTF8, "application/json");
        return message;
    }

    static async Task<string> Answer(HttpClient http, HttpRequestMessage message)
    {
        try
        {
            using var response = await http.SendAsync(message);
            var text = $"{(int)response.StatusCode} {Fold(await response.Content.ReadAsStringAsync())}";
            foreach (var name in Show)
                if (response.Headers.TryGetValues(name, out var values))
                    text += $" [{name}: {string.Join(",", values)}]";
            await Task.Delay(50);   // the code after next() may still be running
            return text.TrimEnd();
        }
        catch (HttpRequestException)
        {
            return "the connection broke before the answer was complete";
        }
    }

    static string Fold(string text)               // long answers over several lines
    {
        var folded = new StringBuilder();
        var column = 0;
        foreach (var part in text.Replace(",\"", ",\n\"").Split('\n'))
        {
            if (column > 0 && column + part.Length > 74)
            {
                folded.Append("\n      ");
                column = 0;
            }
            folded.Append(part);
            column += part.Length;
        }
        return folded.ToString();
    }

    /// <summary>A pretend login: the header X-User says who it is. Never use this for real.</summary>
    public static void AddPretendLogin(this IServiceCollection services) =>
        services.AddAuthentication("Pretend")
            .AddScheme<AuthenticationSchemeOptions, PretendLogin>("Pretend", null);

    class PretendLogin(IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var name = Request.Headers["X-User"].ToString();
            if (name == "") return Task.FromResult(AuthenticateResult.NoResult());
            var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, name)], Scheme.Name);
            var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
