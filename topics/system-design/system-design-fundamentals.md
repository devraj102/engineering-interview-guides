# System design fundamentals

*Small lessons, one idea at a time: the numbers, the shapes, and how to lead a design conversation*

Last updated: 24 December 2026

"Design an online shop." The question is short, and there is no right answer. What does a good answer look like? It starts with questions, uses a few numbers, adds one part at a time, and says what each part costs. This guide teaches those moves. The example is a small online shop that grows. You should know what a web server, a database and an HTTP request are.

The building blocks, such as load balancers, caches, queues and sharding, are large subjects of their own. This guide shows where each one fits, and not how it works inside.

**How sure is a statement?** A link beside a sentence leads to a source. Printed output comes from small C# programs. Some calculate, some simulate with fixed random seeds, so that you get the same numbers on the same .NET version, and the first one measures your computer. **Experimentally observed** means that we saw it in such a run, and a simulation is simpler than a real system. **Recommendation** means engineering judgment, and good engineers may disagree.

Before a result, you are asked to predict it. Take a moment to do it. Coming back before an interview? Go to [Brush up](#16-brush-up). It takes about 10 minutes.

<!-- toc -->

- [1. Start with questions](#1-start-with-questions)
- [2. Distances inside a computer](#2-distances-inside-a-computer)
  - [Experiment 1: three distances](#experiment-1-three-distances)
- [3. Rough estimates](#3-rough-estimates)
  - [Experiment 2: the shop on a napkin](#experiment-2-the-shop-on-a-napkin)
- [4. The average hides the slow](#4-the-average-hides-the-slow)
  - [Experiment 3: a mixed service](#experiment-3-a-mixed-service)
- [5. A busy server gets slow](#5-a-busy-server-gets-slow)
  - [Experiment 4: waiting in line](#experiment-4-waiting-in-line)
- [6. How many at once](#6-how-many-at-once)
  - [Experiment 5: counting them](#experiment-5-counting-them)
- [7. One page, many calls](#7-one-page-many-calls)
  - [Experiment 6: the more calls, the more slow pages](#experiment-6-the-more-calls-the-more-slow-pages)
- [8. How often is it down?](#8-how-often-is-it-down)
  - [Experiment 7: in a row, and side by side](#experiment-7-in-a-row-and-side-by-side)
- [9. A bigger machine, or more machines](#9-a-bigger-machine-or-more-machines)
  - [Experiment 8: more servers, same result](#experiment-8-more-servers-same-result)
- [10. Servers that remember nothing](#10-servers-that-remember-nothing)
  - [Experiment 9: two servers, two carts](#experiment-9-two-servers-two-carts)
- [11. The building blocks](#11-the-building-blocks)
- [12. Leading the conversation](#12-leading-the-conversation)
- [13. Problems from production](#13-problems-from-production)
  - [Problem 1: everything is slow when one part is slow](#problem-1-everything-is-slow-when-one-part-is-slow)
  - [Problem 2: the deploy took both copies down](#problem-2-the-deploy-took-both-copies-down)
  - [Problem 3: more servers, no more speed](#problem-3-more-servers-no-more-speed)
  - [Problem 4: the metrics are green and users complain](#problem-4-the-metrics-are-green-and-users-complain)
  - [From the sign to the cause](#from-the-sign-to-the-cause)
- [14. Preparing for the interview](#14-preparing-for-the-interview)
  - [What separates the levels](#what-separates-the-levels)
  - [Say it in one minute](#say-it-in-one-minute)
  - [Questions to practise](#questions-to-practise)
  - [Scenarios](#scenarios)
- [15. Answers](#15-answers)
- [16. Brush up](#16-brush-up)
  - [Easy to mix up](#easy-to-mix-up)
  - [What happens if ...](#what-happens-if-)
- [17. Sources](#17-sources)

<!-- /toc -->

## 1. Start with questions

"Design an online shop." How many customers? Do they only browse, or also pay? May a price be a minute old? Without answers, you are designing a system for nobody.

So the first move is to ask. Two kinds of answers matter.

**Functional requirements** say what the system does: customers browse, put things in a cart, pay, and see their orders.

**Non-functional requirements** say how well it does it:

| Quality | The question to ask | Example answer |
| --- | --- | --- |
| Load | How many users, requests and data? | 200,000 visitors a day |
| Latency | How long may one action take? | A page in under 1 second |
| Availability | How long may it be down? | 45 minutes a month |
| Durability | What must never be lost? | Orders and payments |
| Consistency | May data be a little old? | Product pages yes, stock at payment no |
| Cost and team | What can you pay, and who runs it? | A team of five |

Look at the last two rows. They decide more than the technology does. A product page that may be a minute old can be cached. A payment that must never be charged twice needs a very different design.

Then say what is **out of scope**: no recommendations, no admin screens. It keeps the hour focused, and shows that you can cut.

### Check your understanding

**Check yourself 1.** The interviewer says: "It must be always available and never lose data." What do you ask next?

[Answer](#answers-to-lesson-1)

## 2. Distances inside a computer

A design moves data: from memory, from disk, over a network. How different are these?

### Experiment 1: three distances

**Objective.** Feel the difference between memory, disk and network.

```csharp
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

var numbers = new Dictionary<int, int>();
for (int i = 0; i < 1000; i++) numbers[i] = i;
int n = 0, sum = 0;
Time("look up a value in memory", 10_000_000,
    () => sum += numbers[n++ % 1000]);

var data = new byte[4096];
using var file = File.Create(Path.GetTempFileName(), 4096,
    FileOptions.DeleteOnClose);
Time("write 4 KB to disk", 200,
    () => { file.Position = 0; file.Write(data); file.Flush(true); });

var listener = new TcpListener(IPAddress.Loopback, 0);   // this computer
listener.Start();
using var client = new TcpClient();
client.Connect((IPEndPoint)listener.LocalEndpoint);
using var server = listener.AcceptTcpClient();
client.NoDelay = server.NoDelay = true;
NetworkStream c = client.GetStream(), s = server.GetStream();
var one = new byte[1];
Time("message there and back, same computer", 5000, () =>
{
    c.Write(one); s.ReadExactly(one);        // there
    s.Write(one); c.ReadExactly(one);        // and back
});
listener.Stop();

static void Time(string what, int rounds, Action work)
{
    work();                                              // warm up
    var watch = Stopwatch.StartNew();
    for (int i = 0; i < rounds; i++) work();
    double micros = watch.Elapsed.TotalMilliseconds * 1000 / rounds;
    Console.WriteLine($"{what,-40}{micros,10:F3} us");
}
```

**Predict.** How much slower than reading from memory is writing 4 KB to disk and making sure that it arrived?

**Observe.** On a Windows computer with an SSD:

```text
look up a value in memory                    0.050 us
write 4 KB to disk                        1805.770 us
message there and back, same computer       70.291 us
```

**Explain.** A lookup in memory is a few hundredths of a µs (a µs is a millionth of a second). This small table stays in the processor's cache; a read from [main memory is about 0.1 µs](https://norvig.com/21-days.html). A message to a program on **the same computer** and back took 70 µs, about a thousand times longer. A write that is forced to disk took 1,806 µs, many times longer again. These are the numbers of one PC, and yours will differ: server disks with power protection can force a write far faster. Measure what your design depends on.

**Apply.** Every time a design crosses one of these borders, ask how often it happens per request.

A real network adds distance. Light in a glass fibre travels about 200,000 km per second. From Frankfurt to New York is about 6,000 km, so one round trip takes at least 60 ms, whatever you buy. Ten calls one after another across the Atlantic cost more than half a second.

### Check your understanding

**Check yourself 2.** A page makes 30 database queries one after another, each taking 2 ms in the same data centre. The database moves to a region with a 40 ms round trip. What happens to the page?

[Answer](#answers-to-lesson-2)

## 3. Rough estimates

Does the shop need one server or a hundred? You don't need exact numbers. You need the right size.

Two shortcuts help. A day has 86,400 seconds, so think **"about 100,000"**. And load isn't even: a peak is several times the average. **Assume a factor, and say that it's an assumption.**

### Experiment 2: the shop on a napkin

**Objective.** Turn daily numbers into requests per second, storage and traffic.

```csharp
const double usersPerDay = 200_000;
const double pagesPerUser = 20;
const double ordersPerDay = 10_000;
const double secondsPerDay = 86_400;
const double peakFactor = 5;              // an assumption: ask for it
const double orderBytes = 5_000;
const double pageBytes = 500_000;

double reads = usersPerDay * pagesPerUser / secondsPerDay;
double writes = ordersPerDay / secondsPerDay;
double peakReads = reads * peakFactor;
double peakWrites = writes * peakFactor;
Console.WriteLine($"page views/s: average {reads:F0}, peak {peakReads:F0}");
Console.WriteLine($"orders/s:  average {writes:F2}, peak {peakWrites:F2}");

double yearly = ordersPerDay * 365 * orderBytes;
Console.WriteLine($"orders per year: {yearly / 1e9:F0} GB");

double bytes = peakReads * pageBytes;
Console.WriteLine($"peak traffic out: {bytes * 8 / 1e9:F2} Gbit/s");
```

**Predict.** 200,000 visitors and 10,000 orders a day. How many orders per second on average?

**Observe.**

```text
page views/s: average 46, peak 231
orders/s:  average 0.12, peak 0.58
orders per year: 18 GB
peak traffic out: 0.93 Gbit/s
```

**Explain.** 10,000 orders a day is about one order every 9 seconds. Writes are tiny. Reads are a few hundred per second at the peak. Orders need only 18 GB a year. The surprise is the **traffic**, almost 1 Gbit/s. It rests on two more assumptions, 20 pages per visitor and 500 KB per page, mostly pictures.

**Apply.** The estimate changes the design. The problem of this shop isn't writing orders. It's serving pages and pictures, so a **content delivery network** (CDN), which keeps copies close to the customers, matters more than a bigger database.

Say your numbers aloud, and round them hard. "About 50 per second, 250 at the peak" is better than 46.3. [Lesson 9](#9-a-bigger-machine-or-more-machines) turns such numbers into a number of machines.

### Check your understanding

**Check yourself 3.** A chat service has 10 million users who send 20 messages a day each. About how many messages per second, on average and at a peak of 5?

[Answer](#answers-to-lesson-3)

## 4. The average hides the slow

"Our average response time is 90 ms." Is that good?

### Experiment 3: a mixed service

**Objective.** 2 requests in 100 take 2 seconds, the rest about 50 ms. What does the average say?

```csharp
var random = new Random(1);
var times = new List<double>();
for (int i = 0; i < 100_000; i++)
{
    bool slow = random.NextDouble() < 0.02;          // 2 in 100 requests
    times.Add(slow ? 2000 : 40 + random.Next(0, 20));
}
times.Sort();

Console.WriteLine($"average: {times.Average():F0} ms");
foreach (double p in new[] { 50, 95, 99 })
    Console.WriteLine($"p{p}: {times[(int)(times.Count * p / 100)]:F0} ms");
```

**Predict.** Is the average close to what most users feel, or to what the slow ones feel?

**Observe.**

```text
average: 90 ms
p50: 50 ms
p95: 59 ms
p99: 2000 ms
```

**Explain.** The average is 90 ms, which **no request had**. Half of the requests took 50 ms or less, 95 of 100 took 59 ms or less, and the slowest 2 in 100 took 2 seconds.

A **percentile** is a time that a given share of requests doesn't exceed. `p99 = 2000 ms` means that 99 of 100 requests took 2,000 ms or less.

**Apply.** Set goals with percentiles: "99% of page requests in under 1 second". [Google's SRE book](https://sre.google/sre-book/service-level-objectives/) calls such a goal a **service level objective**.

### Check your understanding

**Check yourself 4.** The average got better after a release, and support complains more. How is that possible?

[Answer](#answers-to-lesson-4)

## 5. A busy server gets slow

A server can do 100 requests per second, and it gets 90. That's fine, isn't it?

Two words first. **Latency** is how long one request takes. **Throughput** is how many finish per second. They aren't the same: a lorry full of disks has a huge throughput and a terrible latency.

### Experiment 4: waiting in line

**Objective.** See what happens to waiting time when a server gets busier.

Requests arrive at random moments. Each needs 10 ms of work on average. A worker handles one at a time. This is the core of the program; the rest runs it at four loads and prints the results.

```csharp
// one queue, several workers, requests arrive at random times
static double[] Simulate(double load, int workers, double workMs = 10)
{
    var random = new Random(7);
    double Next(double mean) => -mean * Math.Log(1 - random.NextDouble());
    var freeAt = new double[workers];
    var latency = new double[200_000];
    double now = 0;
    double gap = workMs / (load * workers);       // time between two arrivals

    for (int i = 0; i < latency.Length; i++)
    {
        now += Next(gap);
        int worker = Array.IndexOf(freeAt, freeAt.Min());
        double start = Math.Max(now, freeAt[worker]);
        freeAt[worker] = start + Next(workMs);
        latency[i] = freeAt[worker] - now;
    }
    Array.Sort(latency);
    return latency;
}
```

**Predict.** A single worker is busy 95% of the time. The work takes 10 ms. About how long is a request in the system: 11 ms, 50 ms or 200 ms?

**Observe.**

```text
1 worker(s), 10 ms of work per request
  busy 50%:  average   20 ms   p99   91 ms
  busy 80%:  average   50 ms   p99  230 ms
  busy 90%:  average   97 ms   p99  455 ms
  busy 95%:  average  183 ms   p99  926 ms
10 worker(s), 10 ms of work per request
  busy 50%:  average   10 ms   p99   46 ms
  busy 80%:  average   12 ms   p99   49 ms
  busy 90%:  average   16 ms   p99   62 ms
  busy 95%:  average   25 ms   p99  104 ms
```

**Explain.** Requests don't arrive evenly. They bunch up. A busy worker can't catch up after a bunch, so a queue forms. At 50% busy, a request takes 20 ms, half of it waiting. At 95%, it takes almost 200 ms. The work is still 10 ms. **All the rest is waiting.**

With ten workers at the same percentage of load, which means ten times the requests, the wait is far shorter. A request often still has to queue, but with ten workers one of them finishes about every millisecond, not every 10 ms.

**Apply.** A system needs spare capacity. **Recommendation:** plan so that the busiest part stays well below full, for example below 70%, and watch waiting time, not only processor use.

```mermaid
flowchart LR
  A["requests arrive"] --> Q["queue: waiting"]
  Q --> W["workers: working"]
  W --> D["done"]
```

*Latency is waiting plus working. With one busy worker, waiting is most of it.*

### Check your understanding

**Check yourself 5.** A team cuts the work per request from 10 ms to 8 ms on a server that is 95% busy. Does the waiting time drop by 20%?

[Answer](#answers-to-lesson-5)

## 6. How many at once

The shop gets 200 requests per second, and each takes 150 ms. How many are being handled at the same time? This number sizes your thread pools, connections and memory.

There is a simple rule, **Little's law**:

**average requests in progress = arrival rate × average time in the system**

So 200 × 0.15 = **30**. [It holds for any stable system](https://en.wikipedia.org/wiki/Little%27s_law), whatever the pattern of arrivals.

### Experiment 5: counting them

```csharp
var random = new Random(3);
double perSecond = 200, seconds = 0.150;     // rate, and time inside
var events = new List<(double Time, int Change)>();
double now = 0;
while (now < 1000)
{
    now += -Math.Log(1 - random.NextDouble()) / perSecond;
    double stay = -Math.Log(1 - random.NextDouble()) * seconds;
    events.Add((now, 1));
    events.Add((now + stay, -1));
}

double last = 0, area = 0;
int inside = 0, most = 0;
foreach (var e in events.OrderBy(e => e.Time))
{
    area += inside * (e.Time - last);
    inside += e.Change;
    most = Math.Max(most, inside);
    last = e.Time;
}
Console.WriteLine($"rate x time = {perSecond * seconds:F0}");
Console.WriteLine($"measured average in progress = {area / last:F1}");
Console.WriteLine($"highest at one moment = {most}");
```

```text
rate x time = 30
measured average in progress = 29.8
highest at one moment = 55
```

**Explain.** The measured average is 29.8, as the law says. But at one moment there were 55. **The average isn't the limit that you need.** Size pools for the peaks, or decide what happens when they are full.

**Apply.** A **pool** is a fixed set of things that are ready to use, such as database connections or threads. When all are in use, the next request waits. If a slow database call makes each request take 1.5 s instead of 150 ms, ten times as many requests are in progress: 300. With a pool of 100 connections, the rest now wait, which makes them slower still. This is how one slow part takes a whole system down.

Retries make it worse: three attempts can send three times the load to a part that is already struggling. Retry only calls that are safe to repeat, a few times, with growing pauses.

<!-- pending cross-reference: retries and overload, Resilience -->

### Check your understanding

**Check yourself 6.** Your service calls a partner 50 times per second. The partner usually answers in 100 ms, and today in 10 s. How many calls are now in progress?

[Answer](#answers-to-lesson-6)


## 7. One page, many calls

A page calls 20 services, each slow 1 time in 100. How often is the page slow?

### Experiment 6: the more calls, the more slow pages

**Objective.** See how rare slowness adds up.

```csharp
var random = new Random(5);
foreach (int calls in new[] { 1, 5, 20, 100 })
{
    int slowPages = 0;
    const int pages = 100_000;
    for (int p = 0; p < pages; p++)
    {
        int slow = Enumerable.Range(0, calls)
            .Count(_ => random.NextDouble() < 0.01);
        if (slow > 0) slowPages++;
    }
    double share = (double)slowPages / pages;
    Console.WriteLine($"{calls,3} calls per page: {share:P1} slow pages");
}
```

**Predict.** With 100 calls per page, is it still about 1 page in 100?

**Observe.**

```text
  1 calls per page: 1.0% slow pages
  5 calls per page: 4.8% slow pages
 20 calls per page: 18.4% slow pages
100 calls per page: 63.4% slow pages
```

**Explain.** The page waits for every call, so **any** slow call makes it slow. If calls are slow independently, all 100 are fast with a chance of 0.99¹⁰⁰, about 37%. So 63% of pages are slow. This is often called **tail latency amplification** ([The Tail at Scale](https://research.google/pubs/the-tail-at-scale/)).

**Apply.** Make fewer calls, give each a time limit, and show the page without a late part if you can. Calls in a chain add their times; calls made together cost the slowest.

### Check your understanding

**Check yourself 7.** Three calls take 100, 200 and 300 ms. How long does the page take if they run one after another, and if they run together? What changes if the second needs the result of the first?

[Answer](#answers-to-lesson-7)

## 8. How often is it down?

**Availability** is the share of time, or of requests, in which the system works. People speak of "nines":

| Availability | Down in 30 days |
| --- | --- |
| 99% | 7 hours |
| 99.9% | 43 minutes |
| 99.99% | 4 minutes |

*[More values](https://sre.google/sre-book/availability-table/).*

How do the parts of a system combine?

### Experiment 7: in a row, and side by side

**Objective.** Compare chains of parts with copies of parts.

```csharp
const double MinutesPerMonth = 30 * 24 * 60;

double server = 0.99, database = 0.999;
double pair = 1 - Math.Pow(1 - server, 2);      // fails only if both fail
Show("one server", server);
Show("server and database in a row", server * database);
Show("two servers side by side", pair);
Show("two servers, then the database", pair * database);

// sometimes a bad release breaks both servers at once
double shared = 0.002;
Show("two servers, shared cause 0.2%", pair * (1 - shared));

static void Show(string name, double available) =>
    Console.WriteLine($"{name,-34}{available:P3}  "
        + $"down {(1 - available) * MinutesPerMonth,5:F0} min per month");
```

**Predict.** A server is up 99% of the time. You add a second one beside it. Is the pair 99.5% or 99.99%?

**Observe.**

```text
one server                        99.000%  down   432 min per month
server and database in a row      98.901%  down   475 min per month
two servers side by side          99.990%  down     4 min per month
two servers, then the database    99.890%  down    48 min per month
two servers, shared cause 0.2%    99.790%  down    91 min per month
```

**Explain.** **In a row**, when a request needs every part, you multiply: 99% × 99.9% is **worse** than either. **Side by side**, when one copy is enough, you multiply the chances of failing: 1% × 1% = 0.01% down. So the pair is 99.99%. It also needs something that notices a dead server and quickly stops sending it requests. That part is in the row too.

That is true only if the failures are **independent**. The last line shows a shared cause, such as a bad release or a broken configuration, that takes both at once. A small 0.2% turns 4 minutes into an hour and a half.

**Apply.** A copy protects only against what hits one copy. Ask what both share: the database, the region, the deployment, the certificate. A part that everything needs, with no copy, is a **single point of failure**.

Higher availability costs more: more copies, more automation, more work at night. Compare what an extra nine costs with the downtime it avoids.

### When the database dies

A second copy of the database that is ready to take over is a **standby**. Something must notice the failure and switch to it. That switch is the **failover**, and it takes seconds to minutes.

Is the last order on the standby? With **synchronous** copying, a write is confirmed only when the standby has it too: nothing confirmed is lost, but every write is slower, and writes can stop when the standby is unreachable ([as in PostgreSQL](https://www.postgresql.org/docs/current/warm-standby.html#SYNCHRONOUS-REPLICATION)). Some databases, [such as SQL Server](https://learn.microsoft.com/en-us/sql/database-engine/availability-groups/windows/availability-modes-always-on-availability-groups), carry on alone after a timeout, and writes made then exist in one place. With **asynchronous** copying, writes are faster, and the last moments can be lost.

Two numbers make this a requirement. The **recovery point objective** (RPO) is how much recent data you may lose. The **recovery time objective** (RTO) is how long you may take to work again. And a standby isn't a **backup**: a wrong delete reaches the standby at once. Keep backups, and test restoring them.

### Check your understanding

**Check yourself 8.** A request passes through five services, each with 99.9%. What is the availability of the request?

[Answer](#answers-to-lesson-8)

## 9. A bigger machine, or more machines

The shop is too slow. There are two ways to add capacity.

| | Scale **up** (vertical) | Scale **out** (horizontal) |
| --- | --- | --- |
| How | A bigger machine | More machines |
| Good | Nothing to change in the program | No upper limit in principle, and it survives one failure |
| Bad | A biggest size exists, and one machine can fail | Needs a part that spreads requests (a **load balancer**), and state kept elsewhere |

Start with the simple one. A bigger machine is often the cheapest fix. But no upgrade helps if the slow part is somewhere else.

### Experiment 8: more servers, same result

**Objective.** See what limits a chain.

```csharp
const double perAppServer = 400;      // requests per second
const double database = 1500;         // queries per second
const double queriesPerRequest = 2;

foreach (int servers in new[] { 1, 2, 4, 8 })
{
    double app = servers * perAppServer;
    double db = database / queriesPerRequest;
    string limit = app <= db ? "" : "   the database is the limit";
    double total = Math.Min(app, db);
    Console.WriteLine($"{servers} app servers: {total,4:F0} req/s{limit}");
}
```

**Predict.** Each app server handles 400 requests per second. The database handles 1,500 queries per second, and each request needs 2 queries. What do 8 app servers give?

**Observe.**

```text
1 app servers:  400 req/s
2 app servers:  750 req/s   the database is the limit
4 app servers:  750 req/s   the database is the limit
8 app servers:  750 req/s   the database is the limit
```

**Explain.** The database allows 750 requests per second. More app servers can't pass that. The **bottleneck** is the part of the path that can handle the fewest requests per second, and the whole system can't do more.

**Apply.** Before you add machines, find the bottleneck by measuring. Then reduce what hits it (a cache, fewer queries) or add capacity there (read replicas, sharding). Adding elsewhere only moves the queue.

*A real database doesn't have a flat limit like this. It slows down under load, as in lesson 5, and usually before it's full.*

### How many machines?

Now the estimate of lesson 3 can end in a number. **Assume** that one app server handles 200 page views per second, and say that a load test must confirm it. Plan for 70% of that, 140. The peak is 231, so you need 2 servers, plus 1 so that one may fail: **3**.

The database gets 0.6 new orders per second at the peak. Our disk forced a write in about 2 ms (experiment 1), so one database is nowhere near its limit for writes. Reads are the part to measure.

### Check your understanding

**Check yourself 9.** You double the app servers, and the database connections run out. Why did that make things worse?

[Answer](#answers-to-lesson-9)

## 10. Servers that remember nothing

You start a second server behind a load balancer. Now some customers see an empty cart.

### Experiment 9: two servers, two carts

**Objective.** See what happens to data kept in the server's memory.

```csharp
Console.WriteLine("-- each server keeps its own carts");
Run(new Server("A", new()), new Server("B", new()));

Console.WriteLine("-- both use one shared store");
var store = new Dictionary<string, List<string>>();
Run(new Server("A", store), new Server("B", store));

static void Run(Server a, Server b)
{
    a.Add("anna", "Helmet");       // the load balancer takes turns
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

    public void Show(string user)
    {
        var items = carts.GetValueOrDefault(user, []);
        Console.WriteLine($"{name}: cart is [{string.Join(", ", items)}]");
    }
}
```

**Predict.** A load balancer sends the two requests of one customer to different servers. What does each server show?

**Observe.**

```text
-- each server keeps its own carts
A: added Helmet
B: added Lock
A: cart is [Helmet]
B: cart is [Lock]
-- both use one shared store
A: added Helmet
B: added Lock
A: cart is [Helmet, Lock]
B: cart is [Helmet, Lock]
```

**Explain.** Server A knows only what reached server A. The customer's data is in the memory of one machine. When both use one **shared store**, such as a database or Redis, it doesn't matter which server answers.

A server that keeps nothing of a user between requests is **stateless**. It can be added, removed or restarted at any time. [The twelve-factor app](https://12factor.net/processes) asks for exactly this.

```mermaid
flowchart LR
  U["customers"] --> L["load balancer"]
  L --> A["app server A"]
  L --> B["app server B"]
  A --> S[("shared store")]
  B --> S
```

*State lives in one place that all servers reach.*

The state didn't disappear. It moved. The shared store is now the part that must be fast, available and large enough. **Sticky sessions**, where the load balancer sends a user back to the same server, hide the problem: a restart still loses the cart, and load becomes uneven.

State can also travel with the client, for example in a **signed token** that it sends with each request. The signature stops changes, not reading, so put no secrets in it. And a token is hard to take back before it expires.

One more thing changes with a second server: work that must happen once, such as a nightly job, now runs on each of them unless you arrange otherwise.

### Check your understanding

**Check yourself 10.** A server saves uploaded pictures on its own disk. What goes wrong with two servers, and where should they go?

[Answer](#answers-to-lesson-10)

## 11. The building blocks

A design is built from a few parts. Each solves one problem and brings its own cost. Name the problem first, and the part second.

| Part | Solves | Costs |
| --- | --- | --- |
| Load balancer | Spreads requests over servers | One more hop, and it must not be a single point of failure |
| Content delivery network | Serves files close to the user | Old copies, and cache rules |
| Cache | Avoids repeating the same work | Stale data, and load spikes when it empties |
| Read replica | More read capacity | Reads can be a little behind |
| Sharding | More data and more writes than one database holds | Queries across shards become hard |
| Queue | Takes the peak, and lets work happen later | The answer isn't immediate, and messages can come twice |
| Object storage | Large files, cheaply | Not a database |

Don't start a design with all of them. **Recommendation:** start with one server and one database, and add a part when a number or a requirement forces you to.

```mermaid
flowchart LR
  U["customers"] --> C["CDN: pictures"]
  U --> L["load balancer"]
  L --> A["app servers"]
  A --> K["cache"]
  A --> D[("database")]
  A --> Q["queue"]
  Q --> W["workers: mail, invoices"]
  C --> S[("object storage")]
```

*A common shape for a shop. Every box must earn its place.*

<!-- pending cross-reference: load balancers and gateways, caching, scaling the database, messaging, System Design -->

### Check your understanding

**Check yourself 11.** A colleague adds a cache in front of the database "for speed". Which two questions do you ask before you agree?

[Answer](#answers-to-lesson-11)

## 12. Leading the conversation

Now put it together. An interview, or a design meeting, usually has about 45 minutes. A plan helps you not to get lost:

| Time | Step | What you show |
| --- | --- | --- |
| 5 min | Requirements and scope | You ask before you build |
| 5 min | Estimates | You know what is big |
| 5 min | API and data model | You can be concrete |
| 10 min | A simple design | The whole path works |
| 15 min | Deep dive into one or two parts | Depth, trade-offs, failures |
| 5 min | Summary and next steps | You see what's missing |

### A worked example: the shop's checkout

**Requirements.** A customer pays for a cart. The order must never be lost or charged twice. 0.6 orders per second at the peak, and growth of ten times. A payment may take some seconds.

**Estimates.** About 6 orders per second after growth. Storage grows by 18 GB a year today. This is small: one database is enough.

**API and data.** `POST /orders` with the cart and an **idempotency key**, a unique ID that the client keeps for retries. Tables: orders, order lines, payments, and the key with its result.

**Simple design.** Three stateless app servers behind a load balancer. One database with a **synchronous** standby, so that a confirmed order survives a failover, at the price of slower writes. The payment provider is called from the app.

**Deep dive: the call to the payment provider.** It is slow and can fail halfway. So one transaction first saves the order as `pending`, saves the key, and takes the item from stock. Then the provider is called, with a key of its own, so that a repeated call doesn't charge again. If the answer is lost, the result is **unknown**, not failed, and a job asks the provider what happened. The same job picks up orders that stay pending too long, for example after a crash, and must be safe to run twice. This needs a provider that you can ask. Only the request or job that moves the order out of `pending` may put an item back. A refused payment puts the item back. Mails and invoices go to a queue, so that a slow mail server can't slow the checkout. Saving the order and sending the message are two steps, and a crash can fall between them: the pattern for that is the **transactional outbox**.

<!-- pending cross-reference: transactional outbox, System Design -->

**Two requests at the same moment.** The database must decide, not the app. A **unique constraint** on the key lets only one request create the order. The other gets "in progress". For the last item, the update says "take one only if one is left" (`... WHERE stock > 0`). If no row changed, it's sold out.

**Failures.** The database fails: orders stop, so it needs a standby and tested recovery. The provider is down: refuse quickly with a clear message, and don't pile up waiting requests (lesson 6). A request comes twice: the key finds the first order, finished or still in progress.

**Summary.** "I have a simple design that survives a failed app server or primary database. If the standby fails, orders wait until we add one or stop requiring it. The weakest point is the single database for writes. At 100 times the load I would look at it again."

**What a staff answer adds.** Watch the number and age of pending orders, and the errors and p99 of the provider call. Release to one server first. Name the team that is called at night. Ask whether to build the payment handling or buy more of it from the provider.

Notice what didn't appear: no microservices, no sharding, no event sourcing. Nothing forced them.

### Say the decision, not only the drawing

"I'll use **one database**, with a standby. Six orders a second is far below what it can write, and one place makes stock easy to keep correct. The price is one limit for writes, a short stop at failover, and a stop when the required standby is lost. If writes came near that limit, I would split the data."

That is the shape: choice, reason, price, and what would change it. Then steer. Say which part you want to look at next, and ask whether that's useful. When the interviewer pushes, "why not microservices?", ask what problem they would solve here, and answer with the requirements.

### Check your understanding

**Check yourself 12.** Halfway through, the interviewer says: "Now it's 100 times bigger." What do you do first?

[Answer](#answers-to-lesson-12)


## 13. Problems from production

Four problems, written as you would meet them.

### Problem 1: everything is slow when one part is slow

**What you see.** All pages time out, even those that don't use the slow service.

**The setup.** Every request shares one thread pool and one connection pool.

**What happens.** Calls to the slow part stay in progress longer, so more of them are in progress at once ([lesson 6](#6-how-many-at-once)). They take every connection, and everything else waits.

**How to confirm it.** Count the calls in progress per dependency. One of them has grown many times.

**The fix.** A time limit on every call, a separate limit per dependency, and failing fast when it's full.

**The trade-off.** Some requests fail that would have succeeded after a long wait.

### Problem 2: the deploy took both copies down

**What you see.** Two servers, and still a complete outage at every bad release.

**What happens.** The copies share the release. Their failures aren't independent ([experiment 7](#experiment-7-in-a-row-and-side-by-side)).

**How to confirm it.** The outage starts at the time of the deployment on all copies.

**The fix.** Release to one copy first, watch, and keep a fast way back.

**The trade-off.** Releases take longer, and two versions run side by side for a while.

### Problem 3: more servers, no more speed

**What you see.** The team doubled the app servers, and throughput stayed the same.

**What happens.** The limit is elsewhere, often the database ([experiment 8](#experiment-8-more-servers-same-result)).

**How to confirm it.** The app servers are mostly idle while requests wait. The database is at its limit of processor, disk or connections.

**The fix.** Remove work from the bottleneck: a missing index, repeated queries, a cache. Only then add capacity there.

**The trade-off.** A cache brings stale data.

### Problem 4: the metrics are green and users complain

**What you see.** Average latency is fine, and support is full of "it hangs".

**What happens.** A small share of requests is very slow, and the average hides it ([experiment 3](#experiment-3-a-mixed-service)). With many calls per page, many users hit it ([experiment 6](#experiment-6-the-more-calls-the-more-slow-pages)).

**How to confirm it.** Look at p99 per endpoint and per dependency, and at the time the whole page takes.

**The fix.** Alert on percentiles that users feel. Then find why the slow group is slow.

**The trade-off.** Percentiles cost more to collect. Don't average them across servers: combine the measurements first, for example as [histograms](https://prometheus.io/docs/practices/histograms/).

### From the sign to the cause

| What you see | Look here first |
| --- | --- |
| Latency rises sharply at high load | A queue at a busy part ([experiment 4](#experiment-4-waiting-in-line)) |
| One slow dependency stops everything | Shared pools and no time limits ([lesson 6](#6-how-many-at-once)) |
| Extra servers change nothing | The bottleneck is elsewhere ([experiment 8](#experiment-8-more-servers-same-result)) |
| Users lose their carts | State in a server's memory ([experiment 9](#experiment-9-two-servers-two-carts)) |
| Copies fail together | A shared cause ([experiment 7](#experiment-7-in-a-row-and-side-by-side)) |

## 14. Preparing for the interview

Answer aloud first, then compare. System design is asked mostly at senior level and above.

### What separates the levels

The question: **"Design the checkout of an online shop."**

- **A basic answer** draws boxes: web, API, database, cache, queue.
- **A senior answer** asks about load and consistency, estimates, builds a simple path first, and handles retries and failures of the payment call.
- **A staff answer** also says who owns each part, how the change is released and rolled back, what is monitored, and what happens when the payment provider changes.
- **A principal or architect answer** compares options over years and cost: build or buy payments, one region or two, what it takes from the organisation, and what you would deliberately not build yet.

Staff and principal depth also comes from your own work.

### Say it in one minute

**What is the difference between latency and throughput?**

"Latency is how long one request takes. Throughput is how many finish per second. At low load, more requests change latency only a little. Near full load it explodes, because requests queue. So I plan spare capacity and watch percentiles. The price is paying for machines that are partly idle."

- Follow-up: why does waiting grow so fast? Requests arrive in bunches, and a busy server can't catch up.
- See [lesson 5](#5-a-busy-server-gets-slow).

**What is availability, and how do you raise it?**

- The share of time or requests that work. In a row, multiply. Copies help only if their failures are independent.
- Raise it with redundancy, automatic switching, safe releases and tested recovery. Each nine costs more.
- Follow-up: two servers and one database, what is the weak point? The database.
- See [lesson 8](#8-how-often-is-it-down).

**Scale up or out?**

- Up is simple and limited. Out survives a failure, and costs a load balancer, stateless servers and more parts to run.
- Find the bottleneck first. Go up while it's cheap and one failure is acceptable. Go out for failures, or past the biggest machine.
- Follow-up: what makes a service hard to scale out? State in memory or on disk, and work that must happen once: a nightly job on two servers runs twice.
- See [lessons 9](#9-a-bigger-machine-or-more-machines) and [10](#10-servers-that-remember-nothing).

**Why percentiles, not averages?**

- An average mixes fast and slow and may match no request. p99 shows what the slow users get, and pages with many calls hit it often.
- See [lessons 4](#4-the-average-hides-the-slow) and [7](#7-one-page-many-calls).

### Questions to practise

**1. Estimate the storage for photos.** *1 million uploads a day, 2 MB each, kept for 3 years.* *They look for method, and not exactness.*

- 2 TB a day, about 700 TB a year, about 2 PB in three years, times the number of copies.
- Follow-up: what reduces it? Smaller versions, compression, cheaper storage for old files, deleting.
- See [lesson 3](#3-rough-estimates).

**2. A request takes 300 ms and the server gets 1,000 per second. How many are in progress?** *They test Little's law.*

- About 300. Size pools and memory for more at the peak.
- Follow-up: the database slows to 3 s. About 3,000. What breaks? Connection limits, memory, and then retries add load.
- See [lesson 6](#6-how-many-at-once).

**3. Your service needs five others. Each has 99.9%. What can you promise?** *They test combining failures.*

- About 99.5%, before your own failures.
- Follow-up: how do you promise more? Fewer required dependencies, a fallback, a cached answer, or doing work later.
- See [lesson 8](#8-how-often-is-it-down).

**4. Where do you keep the session?** *They test statelessness and its price.*

- Not in one server's memory. A shared store, or a signed token in the client.
- Follow-up: what is the price of a token? It can't be revoked easily before it expires.
- See [lesson 10](#10-servers-that-remember-nothing).

**5. The system must handle ten times the load next year. What do you do?** *They look for measuring before building.*

- Calculate the new peak. Then check app servers, database writes and reads, connections and traffic, and load-test.
- Name what you would not do yet, and what number would change your mind.
- Follow-up: writes on the one database are the limit. Remove or batch writes, then a bigger machine, then splitting the data.
- See [lessons 9](#9-a-bigger-machine-or-more-machines) and [12](#12-leading-the-conversation).

### Scenarios

**1. The flash sale.** *Senior.* A sale starts at noon. For ten minutes, traffic is 50 times the average.

- Estimate: about 2,300 page views and 6 orders per second, and 9 Gbit/s if nothing is cached. Cache pages and serve files from a CDN. Add servers **before** noon: adding them automatically may react too late.
- Say what must stay correct: stock and payment, with the conditional update and the idempotency key. Descriptions may be old.
- Writes are still few. Protect the database from the reads, the connections and everyone buying the same stock row: a limit that says "please wait", or a queue for orders.
- Follow-up: the queue grows faster than it's handled. A queue only carries a passing peak. Give it a limit, refuse work beyond it, and show an honest state.
- See [lessons 3](#3-rough-estimates) and [12](#12-leading-the-conversation).

**2. Two regions.** *Architect.* The business asks to run in two regions "for safety".

- Ask what they fear, what an outage costs, and how much data loss is acceptable.
- Compare a second region that waits, with both serving. Writing in two places is a hard consistency problem. Name the cost, the testing needed and the people to run it.
- Weigh it: the outage minutes saved, times what a minute costs, against a second region and the people to run it.
- A good decision can be "not yet": backups in another region and a tested restore.
- See [lesson 8](#8-how-often-is-it-down).

**3. Split it into services?** *Staff.* The shop's one application has grown, and two teams step on each other.

- Ask what hurts: releases, code borders, or load of one part. Modules inside one application solve the first two more cheaply.
- Split where a part has its own data, owner and pace. Name the price: network calls, partial failures, and lower availability in a row.
- See [lessons 7](#7-one-page-many-calls) and [8](#8-how-often-is-it-down).

### From your own work

- Tell of a system you built: its numbers, its weakest point, what you left out.
- Tell of an outage, or of a design too big or too small for its problem. What did you change?

## 15. Answers

Each answer first gives the result, and then the reason.

### Answers to lesson 1

1. What it costs when it's down or loses data, per hour, and for which parts. "Always" and "never" aren't targets. Each extra nine has a price, so ask for a number.

### Answers to lesson 2

2. It goes from about 60 ms to about 1.2 seconds (30 × 40 ms), plus the query time. Fetch the data with fewer queries, or move the app next to the database.

### Answers to lesson 3

3. About 2,000 per second on average, and 10,000 at the peak. 10 million × 20 = 200 million a day, divided by about 100,000 seconds.

### Answers to lesson 4

4. Many requests became faster, and a smaller group much slower. The average went down while the slow group, which complains, got worse. Look at p99 and p999.

### Answers to lesson 5

5. It drops by much more. With the same number of requests, the server is now busy 76% instead of 95% (0.95 × 8/10), and waiting falls steeply in that range.

### Answers to lesson 6

6. About 500, instead of 5. Without a time limit and a cap, they use up your connections and threads.

### Answers to lesson 7

7. 600 ms one after another, about 300 ms together. If the second needs the first, those two add up to 300 ms, and with the third in parallel, the page still takes about 300 ms.

### Answers to lesson 8

8. About 99.5% (0.999 to the power of 5), so about 3.6 hours down a month.

### Answers to lesson 9

9. Each server opens its own pool, so the database got twice as many connections. It has a limit, and new ones are refused. Size the pools from the database's side.

### Answers to lesson 10

10. A file is on one machine, and the other server can't find it. A restart or a new machine loses it. Put uploads in object storage.

### Answers to lesson 11

11. How old may the data be, and what happens when the cache is empty or down? The first decides the expiry. The second decides whether the database survives.

### Answers to lesson 12

12. Ask which numbers grew, and recalculate. Then say which part of the current design breaks first, and change that one.

## 16. Brush up

Everything on a few pages. Each point leads to its lesson.

### The conversation

- **Ask first.** **Functional** requirements: what it does. **Non-functional**: how well: load, latency, availability, what must never be lost, how old data may be, cost and team. Say what is out of scope. ([Lesson 1](#1-start-with-questions))
- **Order:** requirements, estimates, API and data, a simple design, a deep dive with failures, summary. ([Lesson 12](#12-leading-the-conversation))
- **A decision:** choice, reason, price, and what would change it. ([Lesson 12](#say-the-decision-not-only-the-drawing))

### Numbers

- A day is about 100,000 seconds. A peak is several times the average: an assumption to state. In the shop, writes are tiny and picture traffic is large. ([Lesson 3](#3-rough-estimates))
- On our PC, a memory lookup was far faster than a same-machine message, which was far faster than a forced disk write. Frankfurt to New York and back takes at least 60 ms over fibre. ([Lesson 2](#2-distances-inside-a-computer))
- 99.9% is 43 minutes down in 30 days, 99.99% is 4 minutes. ([Lesson 8](#8-how-often-is-it-down))
- **Machines:** peak rate divided by what one server does at about 70%, plus one spare. ([Lesson 9](#how-many-machines))

### Core ideas

- **Latency** is how long one request takes; **throughput** is how many per second. ([Lesson 5](#5-a-busy-server-gets-slow))
- **Percentile:** p99 = 99 of 100 requests took this long or less. Averages hide the slow group. A **service level objective** is a goal such as "99% under 1 s". ([Lesson 4](#4-the-average-hides-the-slow))
- **Waiting grows sharply** near full load. One worker, 10 ms of work: on average 20 ms at 50% busy, about 180 ms at 95%. ([Lesson 5](#5-a-busy-server-gets-slow))
- **Little's law:** average in progress = arrival rate × average time: 200/s × 0.15 s = 30. Slower calls fill pools. ([Lesson 6](#6-how-many-at-once))
- **Fan-out:** the page is slow if any needed call is slow. 100 calls, each slow 1 in 100, independently: 63% of pages. ([Lesson 7](#7-one-page-many-calls))
- **Availability** is the share of time or requests that work. In a row, multiply. Copies help only against independent failures. A part with no copy that all need is a **single point of failure**. ([Lesson 8](#8-how-often-is-it-down))
- **Recovery:** RPO = data you may lose; RTO = time to work again. Synchronous standby: nothing confirmed is lost while it is required, but writes are slower and can stop. A standby is not a backup. ([Lesson 8](#when-the-database-dies))
- **Scale up:** a bigger machine; simple, has a ceiling, one failure stops it. **Scale out:** more machines; survives a failure, needs a load balancer and stateless servers. First find the **bottleneck**, the part that can handle the fewest requests per second. ([Lesson 9](#9-a-bigger-machine-or-more-machines))
- **Stateless:** servers keep nothing of a user between requests; state goes to a shared store or a signed token. ([Lesson 10](#10-servers-that-remember-nothing))
- **Idempotency key:** a unique ID the client sends again on a retry, so that the work happens once. ([Lesson 12](#a-worked-example-the-shops-checkout))

### The parts

Add one only when a number or a requirement forces you. ([Lesson 11](#11-the-building-blocks))

- **Load balancer:** spreads requests; must not be a single point of failure.
- **CDN:** files close to users; old copies.
- **Cache:** saves repeated work; stale data, and load when it empties.
- **Read replica:** more reads; a little behind.
- **Sharding:** more data and writes; hard queries across shards.
- **Queue:** takes the peak; answers come later, messages can come twice.
- **Object storage:** large files; not a database.

### Easy to mix up

| These two | The difference |
| --- | --- |
| Latency, throughput | Time for one, against how many per second ([lesson 5](#5-a-busy-server-gets-slow)) |
| Average, p99 | A mix of everyone, against what the slow ones get ([lesson 4](#4-the-average-hides-the-slow)) |
| Two copies, independent copies | A shared cause takes both at once ([lesson 8](#8-how-often-is-it-down)) |
| Standby, backup | Takes over, against brings old data back ([lesson 8](#when-the-database-dies)) |
| Sticky sessions, stateless | State stays in one server, against in none ([lesson 10](#10-servers-that-remember-nothing)) |
| Unknown, failed | It may have happened, against it did not ([lesson 12](#a-worked-example-the-shops-checkout)) |

### What happens if ...

- **... a dependency gets ten times slower?** At the same request rate, ten times as many calls are open. Limits and pools fill. ([Lesson 6](#6-how-many-at-once))
- **... you add app servers and the database is the limit?** Nothing, or worse, through more connections. ([Lesson 9](#9-a-bigger-machine-or-more-machines))
- **... the same request arrives twice at once?** A unique constraint on the key lets one through. ([Lesson 12](#a-worked-example-the-shops-checkout))
- **... a payment call gets no answer?** Treat it as unknown, and ask the provider. ([Lesson 12](#a-worked-example-the-shops-checkout))
- **... copies fail together?** Look for what they share: release, configuration, database, region. ([Lesson 8](#8-how-often-is-it-down))

## 17. Sources

- Google SRE book: [service level objectives](https://sre.google/sre-book/service-level-objectives/), [availability table](https://sre.google/sre-book/availability-table/)
- Dean and Barroso, [The Tail at Scale](https://research.google/pubs/the-tail-at-scale/)
- [Little's law](https://en.wikipedia.org/wiki/Little%27s_law)
- PostgreSQL: [synchronous replication](https://www.postgresql.org/docs/current/warm-standby.html#SYNCHRONOUS-REPLICATION)
- Peter Norvig, [approximate timings](https://norvig.com/21-days.html)
- Prometheus: [histograms](https://prometheus.io/docs/practices/histograms/)
- [The twelve-factor app: processes](https://12factor.net/processes)

**How the examples were run.** Each program is one C# file, run with `dotnet run file.cs` on the .NET 10 SDK on Windows. The simulations use fixed random seeds, so they print the same numbers again on the same .NET version. The measurement of distances in lesson 2 is different: it ran once on one computer, and will differ on yours.

**What wasn't run.** The simulations are models, not systems. They leave out networks, garbage collection, coordination and failures that spread. The distance over the Atlantic is calculated, not measured.

**What is opinion.** The time plan, the order of the worked example, the interview priorities and everything marked as a recommendation. This guide was written with the help of Claude, an AI assistant.
