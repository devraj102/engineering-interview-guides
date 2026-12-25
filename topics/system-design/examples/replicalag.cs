// Customers save a new address. The page then reads it back 100 ms later.
// The replica is usually 20 ms behind. 1 time in 20 it is 1 to 10 s behind.
foreach (string rule in new[] { "always the replica",
    "own writes: primary for 5 s", "check the position" })
{
    var random = new Random(4);
    int stale = 0, onPrimary = 0;
    const int saves = 100_000;
    for (int i = 0; i < saves; i++)
    {
        double lag = random.NextDouble() < 0.05
            ? 1_000 + random.NextDouble() * 9_000 : 20;
        // two reads after the save: at once, and 6 seconds later
        foreach (double after in new[] { 100.0, 6_000.0 })
        {
            bool replicaIsOld = after < lag;
            bool usePrimary = rule switch
            {
                "always the replica" => false,
                "own writes: primary for 5 s" => after < 5_000,
                _ => replicaIsOld,       // replica says: I am not there yet
            };
            if (usePrimary) onPrimary++;
            else if (replicaIsOld) stale++;
        }
    }
    Console.WriteLine($"{rule,-29} old address {stale / (2.0 * saves),5:P1}"
        + $"   reads on primary {onPrimary / (2.0 * saves),4:P0}");
}
