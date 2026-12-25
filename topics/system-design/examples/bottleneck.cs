// Which part stops the shop? Peak: 463 pages per second.
const double perAppServer = 400;    // 8 cores, 20 ms per page
const double database = 3_200;      // 16 cores, 5 ms per page

foreach (int servers in new[] { 1, 2, 3, 8, 12 })
{
    double app = servers * perAppServer;
    string limit = app < database ? "app servers" : "database";
    Console.WriteLine($"{servers,2} app servers: {Math.Min(app, database),5:N0}"
        + $" pages/s, limited by the {limit}");
}
