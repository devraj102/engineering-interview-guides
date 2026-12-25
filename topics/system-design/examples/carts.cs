// Two servers take turns, and Anna fills her cart.
Console.WriteLine("-- each server keeps its own carts");
Run(new Server("A", []), new Server("B", []));

Console.WriteLine("-- both servers use one shared store");
Dictionary<string, List<string>> store = [];
Run(new Server("A", store), new Server("B", store));

static void Run(Server a, Server b)
{
    a.Add("anna", "Helmet");
    b.Add("anna", "Lock");
    a.Show("anna");
    b.Show("anna");
}

class Server(string name, Dictionary<string, List<string>> carts)
{
    public void Add(string user, string item)
    {
        if (!carts.ContainsKey(user)) carts[user] = [];
        carts[user].Add(item);
        Console.WriteLine($"{name}: added {item}");
    }

    public void Show(string user) =>
        Console.WriteLine($"{name}: cart is [{string.Join(", ", carts[user])}]");
}
