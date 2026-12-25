// The whole story in numbers: how busy is each part at the peak?
// One page needs 20 ms of processor time in our program, and 5 ms in the database.
const double appMs = 20, dbMs = 5;

Console.WriteLine("visitors/day  pages/s   machines                            busy at the peak");
Row(20_000, "1 server with 4 cores", all: 4);
Row(135_000, "1 server with 4 cores", all: 4);
Row(135_000, "1 server with 16 cores", all: 16);
Row(200_000, "1 server with 16 cores", all: 16);
Row(200_000, "1 app server (8), database (16)", app: 8, db: 16);
Row(300_000, "1 app server (8), database (16)", app: 8, db: 16);
Row(300_000, "2 app servers (8), database (16)", app: 16, db: 16);
Row(400_000, "2 app servers (8), database (16)", app: 16, db: 16);
Row(400_000, "3 app servers (8), database (16)", app: 24, db: 16);
Row(2_000_000, "10 app servers (8), database (16)", app: 80, db: 16);
Row(2_500_000, "12 app servers (8), database (16)", app: 96, db: 16);

static void Row(double visitors, string machines, double all = 0, double app = 0, double db = 0)
{
    double perSecond = visitors * 20 / 86_400 * 5;         // 20 pages each, peak = 5 x average
    string busy = all > 0
        ? $"{perSecond * (appMs + dbMs) / 1000 / all:P0}"
        : $"app {perSecond * appMs / 1000 / app:P0}, database {perSecond * dbMs / 1000 / db:P0}";
    Console.WriteLine($"{visitors,12:N0}  {perSecond,7:N0}   {machines,-34}  {busy}");
}
