// 100,000 products. How many places should each server get on the ring?
#:package System.IO.Hashing@10.0.0
using System.IO.Hashing;
using System.Text;

string[] products = [.. Enumerable.Range(1, 100_000).Select(i => $"product {i}")];

foreach (int places in new[] { 1, 10, 200 })
{
    var three = Build("ABC", places);
    var four = Build("ABCD", places);
    Console.WriteLine($"{places} place(s) for each server");
    Console.WriteLine($"   3 servers:   {Share(three)}");
    Console.WriteLine($"   D joins:     {Share(four)}   {Moved(three, four)} of the products move");
    Console.WriteLine($"   B is lost:   {Share(Build("ACD", places))}   {Moved(four, Build("ACD", places))} of the products move");
}

string Share(Ring ring) => string.Join("  ", "ABCD".Select(s =>
    $"{s} {(double)products.Count(c => Owner(c, ring) == s) / products.Length,5:P0}"));

string Moved(Ring old, Ring now) =>
    $"{(double)products.Count(c => Owner(c, old) != Owner(c, now)) / products.Length:P0}";

static Ring Build(string servers, int places)
{
    var all = servers.SelectMany(s => Enumerable.Range(0, places)
        .Select(i => (Place: Hash($"server {s} {i}"), Server: s))).Order().ToArray();
    return new([.. all.Select(x => x.Place)], [.. all.Select(x => x.Server)]);
}

static char Owner(string product, Ring ring)
{
    int i = Array.BinarySearch(ring.Places, Hash(product));
    if (i < 0) i = ~i;                          // the next place clockwise
    return ring.Servers[i % ring.Servers.Length]; // past the end: start again
}

static uint Hash(string text) => (uint)(XxHash3.HashToUInt64(Encoding.UTF8.GetBytes(text)) >> 32);

record Ring(uint[] Places, char[] Servers);
