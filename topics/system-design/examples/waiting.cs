// One server with 4 cores. A page needs 25 ms of processor time on average.
// Visitors arrive at random moments and wait until a core is free.
Console.WriteLine("visitors/day   busy   average     p50     p99");
foreach (int visitors in new[] { 20_000, 60_000, 100_000, 120_000, 135_000 })
{
    double perSecond = visitors * 20 / 86_400.0 * 5;       // at the peak
    double[] times = Simulate(perSecond, cores: 4, workMs: 25);
    Console.WriteLine($"{visitors,12:N0}  {perSecond * 0.025 / 4,5:P0}"
        + $"  {times.Average(),5:F0} ms  {Percentile(times, 50),4:F0} ms"
        + $"  {Percentile(times, 99),4:F0} ms");
}

static double Percentile(double[] sorted, int p) =>
    sorted[sorted.Length * p / 100];

static double[] Simulate(double perSecond, int cores, double workMs)
{
    var random = new Random(7);
    double Next(double mean) => -mean * Math.Log(1 - random.NextDouble());
    var freeAt = new double[cores];
    var times = new double[1_000_000];
    double now = 0;
    for (int i = 0; i < times.Length; i++)
    {
        now += Next(1000 / perSecond);                     // next arrival
        int core = Array.IndexOf(freeAt, freeAt.Min());
        double start = Math.Max(now, freeAt[core]);        // wait for a core
        freeAt[core] = start + Next(workMs);
        times[i] = freeAt[core] - now;
    }
    Array.Sort(times);
    return times;
}
