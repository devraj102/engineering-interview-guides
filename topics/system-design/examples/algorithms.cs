// Three servers. 95 of 100 requests take 10 ms, 5 take 200 ms.
// A server works on one request at a time. Every rule gets the same requests.
foreach (string rule in new[] { "random", "round robin", "least connections",
    "best of two random" })
{
    var random = new Random(1);
    var picks = new Random(2);
    List<double>[] open = [[], [], []];        // finish times of open requests
    var times = new List<double>();
    double now = 0;

    for (int n = 0; n < 200_000; n++)
    {
        now += -Math.Log(1 - random.NextDouble()) * 9.3;
        double work = random.NextDouble() < 0.05 ? 200 : 10;
        foreach (var server in open) server.RemoveAll(end => end <= now);

        int chosen = rule switch
        {
            "random" => picks.Next(3),
            "round robin" => n % 3,
            "least connections" => Least(open, [0, 1, 2]),
            _ => BestOfTwo(open, picks),
        };
        double start = open[chosen].Count > 0 ? open[chosen][^1] : now;
        open[chosen].Add(start + work);
        times.Add(start + work - now);
    }
    times.Sort();
    Console.WriteLine($"{rule,-20} average {times.Average(),4:F0} ms"
        + $"   p99 {times[(int)(times.Count * 0.99)],4:F0} ms");
}

static int BestOfTwo(List<double>[] open, Random picks)
{
    int first = picks.Next(3);
    int second = (first + 1 + picks.Next(2)) % 3;      // a different one
    return Least(open, [first, second]);
}

static int Least(List<double>[] open, int[] servers) =>
    servers.MinBy(i => open[i].Count);
