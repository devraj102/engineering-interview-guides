// From visitors per day to busy processor cores.
// The assumptions of our invented shop:
const double pagesPerVisitor = 20;
const double secondsPerDay = 86_400;
const double peakFactor = 5;          // the busiest hours, against the average
const double appMs = 20;              // processor time per page: our program
const double dbMs = 5;                // processor time per page: the database

Console.WriteLine("visitors/day  pages/s  at peak  busy cores: app    db");
foreach (double visitors in new[] { 2_000, 100_000, 400_000, 2_000_000, 10_000_000 })
{
    double average = visitors * pagesPerVisitor / secondsPerDay;
    double peak = average * peakFactor;
    Console.WriteLine($"{visitors,12:N0}  {average,7:N1}  {peak,7:N0}"
        + $"  {peak * appMs / 1000,15:N1}  {peak * dbMs / 1000,4:N1}");
}
