// A small ring with 100 places, so that we can follow every step by eye.
#:package System.IO.Hashing@10.0.0
using System.IO.Hashing;
using System.Text;

string[] products = ["helmet", "lock", "lamp", "bell", "pump", "gloves", "saddle", "basket"];

Console.WriteLine("-- with the remainder: number % servers");
foreach (var c in products)
    Console.WriteLine($"{c,-6} number {Place(c),2}   3 servers: {"ABC"[Place(c) % 3]}   4 servers: {"ABCD"[Place(c) % 4]}"
        + (Place(c) % 3 == Place(c) % 4 ? "" : "   moves"));

string[] three = ["A", "B", "C"], four = ["A", "B", "C", "D"];
Console.WriteLine("-- on the ring");
Console.WriteLine("servers: " + string.Join(", ", four.OrderBy(s => Place("server " + s)).Select(s => $"{s} at {Place("server " + s)}")));
foreach (var c in products.OrderBy(Place))
    Console.WriteLine($"{c,-6} number {Place(c),2}   3 servers: {Owner(c, three)}   4 servers: {Owner(c, four)}"
        + (Owner(c, three) == Owner(c, four) ? "" : "   moves"));

// the first server at this place or after it. If there is none, start again at 0
string Owner(string product, string[] servers) =>
    servers.OrderBy(s => (Place("server " + s) - Place(product) + 100) % 100).First();

static int Place(string text) =>
    (int)(XxHash3.HashToUInt64(Encoding.UTF8.GetBytes(text)) % 100);
