// One day of page views is written to 4 shards. Which shard gets how many?
var random = new Random(6);
string[] countries = ["DE", "DE", "DE", "DE", "DE", "DE", "FR", "FR", "IT", "ES"];
var views = Enumerable.Range(0, 1_000_000).Select(_ =>
{
    int customer = random.Next(1, 500_000);
    // one customer is a program that reads prices all day
    if (random.NextDouble() < 0.15) customer = 10;
    return (Customer: customer, Country: countries[customer % 10], Month: 12);
}).ToList();

Show("by month", v => v.Month);
Show("by country", v => Array.IndexOf(["DE", "FR", "IT", "ES"], v.Country));
Show("by customer", v => Mix(v.Customer));
Show("by customer, without the program",
    v => Mix(v.Customer), views.Where(v => v.Customer != 10).ToList());

void Show(string rule, Func<(int Customer, string Country, int Month), int> shard,
    List<(int Customer, string Country, int Month)>? from = null)
{
    var counts = new int[4];
    from ??= views;
    foreach (var v in from) counts[shard(v) % 4]++;
    Console.WriteLine($"{rule + ":",-34}"
        + string.Join(" ", counts.Select(c => $"{(double)c / from.Count,5:P0}")));
}

// a simple hash: spreads neighbouring numbers
static int Mix(int x) => (int)((uint)x * 2_654_435_761 >> 16);
