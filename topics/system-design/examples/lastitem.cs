#:package Microsoft.Data.SqlClient@8.0.0
#:package Microsoft.Bcl.Cryptography@10.0.16
// One helmet is left, and 20 customers click "Buy" at the same moment.
// Runs on SQL Server LocalDB, in the temporary database.
using Microsoft.Data.SqlClient;

const string server =
    @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Database=tempdb";
using var setup = new SqlConnection(server);
await setup.OpenAsync();
await Run(setup, "CREATE TABLE ##stock (product int PRIMARY KEY, amount int)");

await Sale("first look, then take", LookThenTake);
await Sale("take only if one is left", TakeIfLeft);

async Task Sale(string name, Func<SqlConnection, Task<bool>> buy)
{
    await Run(setup, "DELETE ##stock; INSERT ##stock VALUES (7, 1)");
    bool[] sold = await Task.WhenAll(Enumerable.Range(0, 20).Select(async _ =>
    {
        using var connection = new SqlConnection(server);
        await connection.OpenAsync();
        return await buy(connection);
    }));
    using var left = new SqlCommand("SELECT amount FROM ##stock", setup);
    Console.WriteLine($"{name}: sold {sold.Count(s => s)},"
        + $" stock is now {await left.ExecuteScalarAsync()}");
}

static async Task<bool> LookThenTake(SqlConnection connection)
{
    using var look = new SqlCommand(
        "SELECT amount FROM ##stock WHERE product = 7", connection);
    if ((int)(await look.ExecuteScalarAsync())! < 1) return false;
    await Task.Delay(50);                       // the program does other things
    await Run(connection, "UPDATE ##stock SET amount = amount - 1 WHERE product = 7");
    return true;
}

static async Task<bool> TakeIfLeft(SqlConnection connection)
{
    int rows = await Run(connection, """
        UPDATE ##stock SET amount = amount - 1
        WHERE product = 7 AND amount > 0
        """);
    return rows == 1;                           // 0 rows: sold out
}

static async Task<int> Run(SqlConnection connection, string sql)
{
    using var command = new SqlCommand(sql, connection);
    return await command.ExecuteNonQueryAsync();
}
