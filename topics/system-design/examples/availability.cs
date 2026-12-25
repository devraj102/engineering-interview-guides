// How often is the shop down, if a server works 99% of the time?
const double server = 0.99, database = 0.999;
double pair = 1 - (1 - server) * (1 - server);     // down only if both are down

Show("one server", server);
Show("two servers, one is enough", pair);
Show("server, then database", server * database);
Show("two servers, then database", pair * database);
Show("two servers, bad release 0.2%", pair * 0.998);

static void Show(string name, double up) =>
    Console.WriteLine($"{name,-31}{up:P2}  down {(1 - up) * 43_200,4:F0}"
        + " minutes a month");
