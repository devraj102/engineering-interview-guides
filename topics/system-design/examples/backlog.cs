// A sale: 100 orders per second for 10 minutes, then 5 per second.
// The workers can send 40 confirmation mails per second.
double waiting = 0;
for (int second = 1; second <= 30 * 60; second++)
{
    waiting += second <= 600 ? 100 : 5;
    waiting -= Math.Min(waiting, 40);
    if (second % 300 == 0)
        Console.WriteLine($"minute {second / 60,2}: {waiting,6:N0} mails waiting,"
            + $" a new one is sent after {waiting / 40 / 60,4:F1} minutes");
}
