// 1,000,000 products. A few are popular, most are rarely looked at:
// product number n is viewed in proportion to 1/n (an assumption).
const int products = 1_000_000;
var shares = new double[products];
double sum = 0;
for (int i = 0; i < products; i++) shares[i] = sum += 1.0 / (i + 1);

Console.WriteLine("products in cache   answered by cache   db cores at peak");
foreach (int size in new[] { 0, 1_000, 10_000, 100_000 })
{
    var random = new Random(3);
    var cache = new Lru(size);
    int hits = 0;
    const int views = 3_000_000, warmUp = 1_000_000;
    for (int i = 0; i < views; i++)
    {
        int found = Array.BinarySearch(shares, random.NextDouble() * sum);
        bool hit = cache.Get(found < 0 ? ~found : found);
        if (hit && i >= warmUp) hits++;
    }
    double rate = (double)hits / (views - warmUp);
    double cores = 11_574 * (1 - rate) * 5 / 1000;     // 5 ms per page
    Console.WriteLine($"{size,17:N0}   {rate,17:P0}   {cores,16:F0}");
}

// keeps the products that were used last ("least recently used" leaves)
class Lru(int size)
{
    private readonly Dictionary<int, LinkedListNode<int>> _nodes = [];
    private readonly LinkedList<int> _order = new();

    public bool Get(int key)
    {
        if (_nodes.TryGetValue(key, out var node))
        {
            _order.Remove(node);
            _order.AddFirst(node);
            return true;
        }
        if (size == 0) return false;
        if (_nodes.Count == size)
        {
            _nodes.Remove(_order.Last!.Value);
            _order.RemoveLast();
        }
        _nodes[key] = _order.AddFirst(key);
        return false;
    }
}
