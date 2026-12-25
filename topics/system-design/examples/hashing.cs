// 100,000 customers on 3 servers. A 4th server joins. Who has to move?
#:package System.IO.Hashing@10.0.0
using System.IO.Hashing;
using System.Text;

string[] customers = [.. Enumerable.Range(1, 100_000).Select(i => $"customer {i}")];
string[] three = ["A", "B", "C"], four = ["A", "B", "C", "D"];

Show("hash % servers",
    c => three[Hash(c) % 3],
    c => four[Hash(c) % 4]);

var before = Ring(three);
var after = Ring(four);
Show("consistent hashing", c => Find(before, c), c => Find(after, c));

void Show(string rule, Func<string, string> old, Func<string, string> now)
{
    int moved = customers.Count(c => old(c) != now(c));
    Console.WriteLine($"{rule}: {(double)moved / customers.Length:P0} move");
    Console.WriteLine("   " + string.Join("   ", customers.GroupBy(now)
        .OrderBy(g => g.Key).Select(g => $"{g.Key}: {g.Count():N0}")));
}

// every server gets 200 places on the ring
static (uint Place, string Server)[] Ring(string[] servers) =>
    [.. servers.SelectMany(s => Enumerable.Range(0, 200)
        .Select(i => (Hash($"{s} {i}"), s))).Order()];

// go clockwise from the customer to the next server
static string Find((uint Place, string Server)[] ring, string customer)
{
    uint place = Hash(customer);
    int low = 0, high = ring.Length;
    while (low < high)
    {
        int middle = (low + high) / 2;
        if (ring[middle].Place < place) low = middle + 1; else high = middle;
    }
    return ring[low % ring.Length].Server;
}

static uint Hash(string text) =>
    (uint)(XxHash3.HashToUInt64(Encoding.UTF8.GetBytes(text)) >> 32);
