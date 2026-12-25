// The price of a popular product expires. 500 requests want it at once.
using System.Collections.Concurrent;

int queries = 0;
ConcurrentDictionary<string, string> cache = new();
ConcurrentDictionary<string, Lazy<Task<string>>> running = new();

await Run("everybody asks", Simple);
await Run("one asks, the others wait", Shared);

async Task Run(string name, Func<string, Task<string>> get)
{
    queries = 0;
    cache.Clear();                              // the entry has expired
    await Task.WhenAll(Enumerable.Range(0, 500).Select(_ => get("helmet")));
    Console.WriteLine($"{name}: database queries = {queries}");
}

async Task<string> Simple(string key)
{
    if (cache.TryGetValue(key, out var value)) return value;
    return cache[key] = await AskDatabase();
}

async Task<string> Shared(string key)
{
    if (cache.TryGetValue(key, out var value)) return value;
    var query = running.GetOrAdd(key, _ => new(AskDatabase));
    try { return cache[key] = await query.Value; }
    finally { running.TryRemove(key, out _); }
}

async Task<string> AskDatabase()
{
    Interlocked.Increment(ref queries);
    await Task.Delay(50);
    return "49 euros";
}
