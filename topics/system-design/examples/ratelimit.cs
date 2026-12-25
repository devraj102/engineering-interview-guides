// The rule: 10 requests per second for each client.
// A program sends 10 requests at 0.9 s, 10 at 1.1 s, and 10 at 1.2 s.
int[] times = [.. Enumerable.Repeat(900, 10),           // in milliseconds
    .. Enumerable.Repeat(1_100, 10), .. Enumerable.Repeat(1_200, 10)];

var window = new FixedWindow(10);
Show("fixed window", window.Allow);
var bucket = new TokenBucket(msPerToken: 100);
Show("token bucket", bucket.Allow);

void Show(string name, Func<int, bool> allow) =>
    Console.WriteLine(name + ": " + string.Join(", ", times
        .Select(t => (Time: t, Ok: allow(t))).GroupBy(x => x.Time)
        .Select(g => $"at {g.Key / 1000.0:F1} s {g.Count(x => x.Ok)} pass")));

class FixedWindow(int limit)
{
    private int _window = -1, _count;

    public bool Allow(int now)
    {
        if (now / 1000 != _window) { _window = now / 1000; _count = 0; }
        return ++_count <= limit;
    }
}

class TokenBucket(int msPerToken)
{
    private const int Size = 10;
    private int _tokens = Size, _last;

    public bool Allow(int now)
    {
        int refilled = (now - _last) / msPerToken;
        _tokens = Math.Min(Size, _tokens + refilled);
        _last += refilled * msPerToken;
        if (_tokens == 0) return false;              // the bucket is empty
        _tokens--;                                   // take one token
        return true;
    }
}
