// A sale: 5,000 pages per second are asked for. We add app servers. Does it help?
const double demand = 5_000;
const double perAppServer = 400;    // 8 cores, 20 ms per page
const double database = 3_200;      // 16 cores, 5 ms per page

Console.WriteLine("app servers   pages/s   app servers busy   database busy");
foreach (int servers in new[] { 1, 2, 4, 8, 10, 12, 16 })
{
    double app = servers * perAppServer;
    double finished = Math.Min(demand, Math.Min(app, database));
    Console.WriteLine($"{servers,11}   {finished,7:N0}   {finished / app,16:P0}   {finished / database,13:P0}");
}
