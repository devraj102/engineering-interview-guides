using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

var numbers = new Dictionary<int, int>();
for (int i = 0; i < 1000; i++) numbers[i] = i;
int n = 0, sum = 0;
Time("look up a value in memory", 10_000_000,
    () => sum += numbers[n++ % 1000]);

var data = new byte[4096];
using var file = File.Create(Path.GetTempFileName(), 4096,
    FileOptions.DeleteOnClose);
Time("write 4 KB to disk", 200,
    () => { file.Position = 0; file.Write(data); file.Flush(true); });

var listener = new TcpListener(IPAddress.Loopback, 0);   // this computer
listener.Start();
using var client = new TcpClient();
client.Connect((IPEndPoint)listener.LocalEndpoint);
using var server = listener.AcceptTcpClient();
client.NoDelay = server.NoDelay = true;
NetworkStream c = client.GetStream(), s = server.GetStream();
var one = new byte[1];
Time("message there and back, same computer", 5000, () =>
{
    c.Write(one); s.ReadExactly(one);        // there
    s.Write(one); c.ReadExactly(one);        // and back
});
listener.Stop();

static void Time(string what, int rounds, Action work)
{
    work();                                              // warm up
    var watch = Stopwatch.StartNew();
    for (int i = 0; i < rounds; i++) work();
    double micros = watch.Elapsed.TotalMilliseconds * 1000 / rounds;
    Console.WriteLine($"{what,-40}{micros,10:F3} us");
}
