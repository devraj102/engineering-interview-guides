// 135,000 visitors a day, 25 ms of processor time per page.
// The same load on bigger and bigger machines:
foreach (int cores in new[] { 4, 8, 16, 32 })
{
    double perSecond = 135_000 * 20 / 86_400.0 * 5;
    double[] times = Simulate(perSecond, cores, workMs: 25);
    Console.WriteLine($"{cores,2} cores: {perSecond * 0.025 / cores,4:P0} busy,"
        + $" average {times.Average(),3:F0} ms,"
        + $" p99 {times[times.Length * 99 / 100],4:F0} ms");
}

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
