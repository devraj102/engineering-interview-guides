# System design: grow a shop from one server to millions of visitors

*One story: something breaks, we add one part, and that part brings the next problem*

Last updated: 25 December 2026

You open a small online shop, on one server. It works. Then more people come, and something breaks. You repair it with one new part, more people come, and something else breaks. At the end of this guide, the shop has ten million visitors a day, and you know why every box in its picture is there.

That is system design: not a list of boxes, but **a reason for each one**. It's also what an interviewer wants to hear.

You should know what a web server, a database and an HTTP request are. Each chapter starts where the last one ended, so read them in order the first time.

**What is real here?** The shop is invented, and so are its assumptions, such as 25 ms of processor time per page. Small C# programs calculate or simulate everything that follows from them, and you can [open and run them](examples/load.cs). A link beside a sentence leads to its source. **Recommendation** means engineering judgment, and good engineers may disagree.

Before a result, you are asked to predict it. Take a moment to do it. Coming back before an interview? Go to [Brush up](#27-brush-up). It takes about 15 minutes.

<!-- toc -->

- [1. One server: run the whole shop on one machine](#1-one-server-run-the-whole-shop-on-one-machine)
- [2. Latency and percentiles: why pages get slow](#2-latency-and-percentiles-why-pages-get-slow)
- [3. Vertical scaling: a bigger server, and its limits](#3-vertical-scaling-a-bigger-server-and-its-limits)
- [4. Availability: the single point of failure](#4-availability-the-single-point-of-failure)
- [5. Bottleneck: find the part that is full](#5-bottleneck-find-the-part-that-is-full)
- [6. Horizontal scaling: several stateless servers](#6-horizontal-scaling-several-stateless-servers)
- [7. Load balancer: one address for several servers](#7-load-balancer-one-address-for-several-servers)
- [8. Load balancing algorithms: which server gets the next request](#8-load-balancing-algorithms-which-server-gets-the-next-request)
- [9. Health checks: no more requests for a dead server](#9-health-checks-no-more-requests-for-a-dead-server)
- [10. Load balancer failover: protect the entrance too](#10-load-balancer-failover-protect-the-entrance-too)
- [11. Database replication: a standby that takes over](#11-database-replication-a-standby-that-takes-over)
- [12. Read replicas: more reads, and sometimes old data](#12-read-replicas-more-reads-and-sometimes-old-data)
- [13. Consistency: strong, eventual, and what lies between](#13-consistency-strong-eventual-and-what-lies-between)
- [14. Cache: answer without asking the database](#14-cache-answer-without-asking-the-database)
- [15. Cache problems: old prices, and everyone asking at once](#15-cache-problems-old-prices-and-everyone-asking-at-once)
  - [Problem one: the old price](#problem-one-the-old-price)
  - [Problem two: everyone at once](#problem-two-everyone-at-once)
  - [Problem three: the cache is gone](#problem-three-the-cache-is-gone)
- [16. CDN: deliver pictures from near the customer](#16-cdn-deliver-pictures-from-near-the-customer)
- [17. Message queue: do slow work after the answer](#17-message-queue-do-slow-work-after-the-answer)
- [18. Race conditions: two customers buy the last item](#18-race-conditions-two-customers-buy-the-last-item)
- [19. Timeouts, retries and idempotency: survive a slow partner](#19-timeouts-retries-and-idempotency-survive-a-slow-partner)
- [20. Sharding, SQL and NoSQL: split data that outgrows one database](#20-sharding-sql-and-nosql-split-data-that-outgrows-one-database)
- [21. Rate limiting, API gateway and services: protect the entrance](#21-rate-limiting-api-gateway-and-services-protect-the-entrance)
- [22. Several regions: survive the loss of a whole location](#22-several-regions-survive-the-loss-of-a-whole-location)
- [23. The finished design: what every box is for, and how to present it](#23-the-finished-design-what-every-box-is-for-and-how-to-present-it)
  - [In the interview: 45 minutes](#in-the-interview-45-minutes)
- [24. Problems from production: find the cause from the symptom](#24-problems-from-production-find-the-cause-from-the-symptom)
  - [Problem 1: more servers, and the shop is slower](#problem-1-more-servers-and-the-shop-is-slower)
  - [Problem 2: everything answers 503, and only the database is slow](#problem-2-everything-answers-503-and-only-the-database-is-slow)
  - [Problem 3: customers say that their changes disappear](#problem-3-customers-say-that-their-changes-disappear)
  - [Problem 4: every hour, the database jumps to 100%](#problem-4-every-hour-the-database-jumps-to-100)
  - [Problem 5: some customers paid twice](#problem-5-some-customers-paid-twice)
  - [From the sign to the cause](#from-the-sign-to-the-cause)
- [25. Preparing for the interview](#25-preparing-for-the-interview)
  - [What separates the levels](#what-separates-the-levels)
  - [Say it in one minute](#say-it-in-one-minute)
  - [Questions to practise](#questions-to-practise)
  - [Scenarios](#scenarios)
- [26. Answers](#26-answers)
- [27. Brush up](#27-brush-up)
  - [The story in one minute](#the-story-in-one-minute)
  - [Definitions: load and failure](#definitions-load-and-failure)
  - [Definitions: the entrance](#definitions-the-entrance)
  - [Definitions: data](#definitions-data)
  - [Definitions: work between systems](#definitions-work-between-systems)
  - [Easy to mix up](#easy-to-mix-up)
  - [What happens if ...](#what-happens-if-)
- [28. Sources](#28-sources)

<!-- /toc -->

## 1. One server: run the whole shop on one machine

It's the first day. You have a few hundred products, and no idea if anyone will come. You rent one small server with 4 processor cores, and put everything on it: the program that builds the pages, the database and the product pictures.

```mermaid
flowchart LR
  U["customers"] --> S
  subgraph S["one server, 4 cores"]
    direction LR
    A["shop program"] --> D[("database")]
    A --> F["pictures"]
  end
```

*Everything on one machine.*

Is this a beginner's mistake? No. It's cheap, one person can run it, and there is no network between the parts. If something is wrong, there is one place to look. Every part that we add later costs money and brings new ways to fail. So the first rule of system design is: **start simple, and add a part only when something forces you.**

### How much can it take?

Suppose 2,000 people visit per day, and each opens 20 pages. That is 40,000 pages a day. A day has 86,400 seconds, so it's one page every two seconds.

But nobody shops at 4 in the morning. We assume that the busiest hours, the **peak**, have 5 times the average. That gives about 2 pages per second.

Our program needs 20 ms of processor time for a page, and the database 5 ms. So one core can make 40 pages per second, and four cores make **160**. We need 2. The server is almost asleep.

A small [program](examples/load.cs) does the same calculation for the years to come:

```text
visitors/day  pages/s  at peak  busy cores: app    db
       2,000      0.5        2              0.0   0.0
     100,000     23.1      116              2.3   0.6
     400,000     92.6      463              9.3   2.3
   2,000,000    463.0    2,315             46.3  11.6
  10,000,000  2,314.8   11,574            231.5  57.9
```

Keep this table in mind. It's the plan for the whole story. The last two columns say how many cores are busy at the peak, and a row breaks something in almost every part of the shop.

You will do such estimates in every interview. Round hard: a day is **about 100,000 seconds**. Nobody wants to hear 463.0. They want to hear "about 500 per second at the peak, if the peak is five times the average".

So the shop opens. For now, one server is plenty. A year later, it isn't.

### Check your understanding

**Check yourself 1.** A chat service has 10 million users who send 20 messages a day each. About how many messages per second is that, on average and at a peak of 5 times? [Answer](#answers-to-chapter-1)

## 2. Latency and percentiles: why pages get slow

**The shop now:** 100,000 visitors a day, 116 pages per second at the peak, 4 cores.

A newspaper wrote about you. The four cores can make 160 pages per second, and you get 116. Still, some customers write that the shop is slow. The average time of a page is 36 ms, which looks fine. Who is right? This [program](examples/waiting.cs) lets visitors arrive at random moments, as they do in real life. A page needs 25 ms of work on average, and waits if all four cores are busy.

**Predict.** At 135,000 visitors, the server is 98% busy, but not overloaded. How long does a page take on average: 25 ms, 50 ms or 250 ms?

```text
visitors/day   busy   average     p50     p99
      20,000   14 %     25 ms    17 ms   115 ms
      60,000   43 %     26 ms    19 ms   117 ms
     100,000   72 %     36 ms    27 ms   142 ms
     120,000   87 %     59 ms    45 ms   234 ms
     135,000   98 %    258 ms   178 ms  1187 ms
```

Look at the first and the last row. The work is the same, 25 ms. But the page now takes 258 ms, because it **waits** for a free core. Visitors come in bunches. An idle server catches up between two bunches. A busy one hardly ever does, so the line grows.

The time that one request takes is its **latency**. The number of requests that finish per second is the **throughput**. When throughput comes close to the maximum, latency explodes.

**Recommendation:** keep every part below about 70% at the peak. The rest isn't waste. It keeps the line short.

### Read the last column, not the first

Now to the customers who complain. At 100,000 visitors, the average is 36 ms, but look at **p99**: 142 ms. It means that 99 of 100 pages took 142 ms or less, and 1 of 100 took longer. Such a number is called a **percentile**. `p50` is the middle: half of the pages were faster.

An average hides the slow ones, and they aren't rare people. Someone who opens 20 pages has a chance of about 18% to get at least one of the slowest 1 in 100.

So teams write their goal with a percentile: "99% of pages in under 300 ms". This is a **service level objective**, or [SLO](https://sre.google/sre-book/service-level-objectives/). With this goal, 120,000 visitors are fine, and 135,000 are not. And 135,000 are coming next month.

### Check your understanding

**Check yourself 2.** After a release, the average latency is better, and support gets more complaints about a slow shop. How can both be true? [Answer](#answers-to-chapter-2)

## 3. Vertical scaling: a bigger server, and its limits

**The shop now:** 135,000 visitors a day, 156 pages per second, one server that is 98% busy.

The shop needs more power, soon. What is the smallest change that helps? A bigger machine. More cores, more memory, the same program. This is **vertical scaling**, or **scaling up**.

You move everything to a [larger machine](examples/vertical.cs) during a quiet night.

**Predict.** The machine becomes twice as big. Does a page become twice as fast?

```text
 4 cores: 98 % busy, average 258 ms, p99 1187 ms
 8 cores: 49 % busy, average  25 ms, p99  116 ms
16 cores: 24 % busy, average  25 ms, p99  115 ms
32 cores: 12 % busy, average  25 ms, p99  115 ms
```

With 8 cores, the average falls from 258 ms to 25 ms, ten times better, because nobody waits any more. With 16 or 32 cores, nothing more happens. **A bigger machine takes away the waiting, not the work.** To get below 25 ms, you must make the program itself faster.

You take 16 cores, so that there is room to grow.

### Why this is the right first step

- You change nothing in the program.
- One machine is still easy to run and to understand.
- It goes a long way. In 2016, Stack Overflow served [209 million HTTP requests a day](https://nickcraver.com/blog/2016/02/17/stack-overflow-the-architecture-2016-edition/) with nine main web servers and a few large database servers.

### Where it ends

- **There is a largest machine.** Today it's very large: one cloud machine can have [1,920 virtual processors](https://aws.amazon.com/ec2/instance-types/u7i/). You will probably meet the next limits first.
- **Price.** You pay for the peak all day, also at 4 in the morning.
- **The program may not use it.** If all requests wait for one lock, more cores change nothing.
- **It is still one machine.** To change it, you stop the shop. And when it breaks, the shop is gone.

The last point sounds like bad luck. It's only a question of time.

### Check your understanding

**Check yourself 3.** A page needs one database query of 400 ms. The server is 20% busy. Your colleague wants a machine with twice the cores. What do you say? [Answer](#answers-to-chapter-3)

## 4. Availability: the single point of failure

**The shop now:** the same visitors, one server with 16 cores.

It's Saturday evening. The power supply of the server dies. No shop, no orders, no error page. A new machine is ready after four hours.

One part whose failure stops everything is a **single point of failure**. Our whole shop is one.

The share of time in which a system works is its **availability**. People speak of ["nines"](https://sre.google/sre-book/availability-table/):

| Availability | Down in 30 days |
| --- | --- |
| 99% | 7 hours |
| 99.9% | 43 minutes |
| 99.99% | 4 minutes |

**Predict.** One server works 99% of the time. We put a second one beside it, and one is enough. Do you get 99.5% or 99.99%?

This [program](examples/availability.cs) also adds a database that works 99.9% of the time:

```text
one server                     99.00 %  down  432 minutes a month
two servers, one is enough     99.99 %  down    4 minutes a month
server, then database          98.90 %  down  475 minutes a month
two servers, then database     99.89 %  down   48 minutes a month
two servers, bad release 0.2%  99.79 %  down   91 minutes a month
```

**Side by side**, both must fail at the same time: 1% of 1% is 0.01%. So the pair is down 4 minutes a month and not 7 hours. That is a huge gain from one cheap machine.

**In a row** works the other way. A page needs the server *and* the database, so either can stop it. The result, 98.9%, is worse than each of them alone.

Now the last line. The calculation is only true if the two servers fail **independently**. A bad release goes to both at once. A tiny chance of 0.2% for that turns 4 minutes into 91. So ask of every pair: **what do they share?** The release, the power, the network, the database.

So we want a second server. No bigger machine could give us this: **vertical scaling adds power, and never a second chance.** But a second copy of what, exactly?

### Check your understanding

**Check yourself 4.** A page needs five services, one after another. Each works 99.9% of the time. What is the availability of the page? [Answer](#answers-to-chapter-4)

## 5. Bottleneck: find the part that is full

**The shop now:** 400,000 visitors a day, 463 pages per second, one server with 16 cores, 72% busy.

The shop grew again, and we need a second machine anyway. But the server holds three things: the program, the database and the pictures. Which of them needs help?

Don't guess. **Measure each part.** We look at which program uses the processor at the peak:

| Part | Busy cores |
| --- | --- |
| Shop program | 9.3 |
| Database | 2.3 |

The shop program uses four times as much as the database. The database is fine. It would be a waste to double both, and a second database is much harder than a second copy of a program, because two databases must agree on the data.

So first we **separate** them. The database keeps the 16-core machine for itself, and is now 14% busy. The program moves to a new server with 8 cores. That isn't enough for its 9.3, but we will buy several of these.

```mermaid
flowchart LR
  U["customers"] --> A["app server, 8 cores"]
  A --> D[("database, 16 cores")]
  class A new
  classDef new fill:#1f4e79,color:#ffffff
```

*Now each part can grow alone. The new part is dark in every picture.*

This has a price: the program now asks the database over a network. How bad is that? [Measured](examples/measure.cs) on a Windows PC:

```text
look up a value in memory                    0.045 us
write 4 KB to disk                        2133.363 us
message there and back, same computer       48.654 us
```

A message through the network software of the *same* computer and back takes about a thousand times longer than a look into memory. A real network adds more. If one trip takes half a millisecond, one query doesn't hurt. But a page that asks 100 small questions one after another waits 50 ms only for the way. So a page should ask **few, well-chosen** questions.

### The slowest part decides

The part that can handle the fewest requests is the **bottleneck**. One app server with 8 cores makes 400 pages per second. The database is good for 3,200.

**Predict.** How many pages per second do 12 app servers [give](examples/bottleneck.cs)?

```text
 1 app servers:   400 pages/s, limited by the app servers
 2 app servers:   800 pages/s, limited by the app servers
 3 app servers: 1,200 pages/s, limited by the app servers
 8 app servers: 3,200 pages/s, limited by the database
12 app servers: 3,200 pages/s, limited by the database
```

At eight servers, the limit moves to the database. From there on, more app servers bring nothing. This happens in every system: **you repair one bottleneck, and the next one appears.** The rest of this story is exactly that.

Today the bottleneck is clear. We need 463 pages per second, and our one app server can do 400. A second one is not a wish any more.

### Check your understanding

**Check yourself 5.** A team doubles its app servers. The number of requests per second stays the same, and database errors appear: "too many connections". What happened? [Answer](#answers-to-chapter-5)

## 6. Horizontal scaling: several stateless servers

**The shop now:** 463 pages per second. One app server can do 400, and the database is fine.

We add a second app server next to the first one. More machines instead of a bigger one: this is **horizontal scaling**, or **scaling out**. Together they can make 800 pages per second, so each is 58% busy. And if we need more, we add another.

For a first test, requests go to server A and server B in turn. Ten minutes later, the first customer calls: "I put a helmet and a lock into my cart. Now one of them is gone."

The shop kept the carts in the memory of the program. That was fine with one server. This [program](examples/carts.cs) shows what happens with two:

```text
-- each server keeps its own carts
A: added Helmet
B: added Lock
A: cart is [Helmet]
B: cart is [Lock]
-- both servers use one shared store
A: added Helmet
B: added Lock
A: cart is [Helmet, Lock]
B: cart is [Helmet, Lock]
```

Each server knows only the requests that it got itself. When both use **one shared store**, it doesn't matter who answers.

A server that keeps nothing about a customer between two requests is **stateless**. You can add one, stop one or replace one at any time, and no customer notices. This is what makes horizontal scaling work, and [the twelve-factor app](https://12factor.net/processes) asks for the same.

The state didn't disappear. It moved. So we look for everything that lived on the one server:

| What | Where it goes now |
| --- | --- |
| Carts and logins | A shared store: the database, or a fast store such as Redis |
| Uploaded pictures | **Object storage**: a service that keeps files, such as Amazon S3 |
| The nightly invoice job | Must run once, and not once per server |

For a login, there is another way: a **signed token** that the browser sends with each request. The server checks the signature and stores nothing. The price is that a token is hard to take back before it expires.

### Up or out?

| | Vertical | Horizontal |
| --- | --- | --- |
| Change to the program | None | Must be stateless |
| One machine dies | Everything stops | The others go on |
| Upper limit | The largest machine | Far away, until a shared part is full |
| New problem | Stops while you change it | Someone must share the requests |

**Recommendation:** go up while it's cheap and a short outage is acceptable. Go out when you need to survive a failure, or when one machine isn't enough. Many shops do both: app servers out, and the database up.

And here is the new problem. Server A and server B have two different addresses. Our customers know only one. Who sends them to the right server?

### Check your understanding

**Check yourself 6.** The shop sends a "your order has shipped" mail with a timer inside the program, every night at 2. What changes with the second server? [Answer](#answers-to-chapter-6)


## 7. Load balancer: one address for several servers

**The shop now:** two app servers, and customers who know only one address.

We put something in front of the two servers. Customers talk to it, and it passes each request on to A or B. This is a **load balancer**.

```mermaid
flowchart LR
  U["customers"] --> L["load balancer"]
  L --> A["app server A"]
  L --> B["app server B"]
  A --> D[("database")]
  B --> D
  class L,B new
  classDef new fill:#1f4e79,color:#ffffff
```

*Customers know one address. Behind it, servers can come and go.*

What happens to one request?

1. The customer's browser connects to the load balancer and agrees on encryption with it.
2. The balancer reads the request, chooses a server, and sends the request over a second connection.
3. The server answers the balancer, and the balancer answers the customer.

So there are **two connections**. A program that receives requests for other servers like this is a **reverse proxy**. A load balancer is a reverse proxy with one special job: to share the work between copies. nginx, HAProxy, Envoy and the balancers of the cloud providers can do it.

### Per connection, or per request

There are two kinds. They are named after the layers of the network:

- A **layer 4** balancer sees only connections. It chooses a server **once per connection** and copies the bytes. It's fast, and works for any protocol on top of TCP.
- A **layer 7** balancer understands HTTP. It chooses **for each request**, and can also decide by path: `/images` here, `/checkout` there. For that, it must open the encryption.

**Predict.** One client keeps its connection open and sends six requests. Who answers?

We ran [both kinds](examples/layers.cs) in front of two real servers:

```text
layer 4, one client:   A A A A A A
layer 7, one client:   B A B A B A
layer 4, new client:   B B B B B B
```

With layer 4, one client stays with one server for as long as its connection lives. This surprises teams that use gRPC, where few clients send very many requests over one connection: one server sweats, and the others are idle. For a web shop, we take **layer 7**.

### What the servers see now

Every request now comes from the load balancer. So the app sees **its** address as the customer's address, and often plain HTTP, although the customer used HTTPS. The balancer writes the truth into headers such as `X-Forwarded-For`.

But anyone can send such a header. Read it only if the request came from your own balancer, and take the entry that **your balancer** added. Often that's the last one, because [some balancers append](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/x-forwarded-headers.html) to a list that the client may have started.

The customers have one address again. But we said "it chooses a server" as if that were easy. How does it choose?

### Check your understanding

**Check yourself 7.** The shop blocks an address after too many wrong passwords. One day after the load balancer went live, nobody can log in. Why? [Answer](#answers-to-chapter-7)

## 8. Load balancing algorithms: which server gets the next request

**The shop now:** a load balancer in front of the app servers.

The simplest rule is to take turns: A, B, A, B. This is **round robin**. Every server gets the same number of requests. Fair, isn't it?

Not every request is the same. A product page takes 10 ms, and a search or a report takes 200 ms. A server that just got three slow ones still gets its turn.

So there are rules that look at the servers first. **Least connections** gives the request to the server with the fewest open requests. **Best of two random** picks two servers by chance and takes the less busy one.

This [simulation](examples/algorithms.cs) uses three servers. 5 of 100 requests are slow, and a server works on one at a time, to make the difference easy to see.

**Predict.** How much does a smarter rule gain, if the servers and the requests stay the same?

```text
random               average  145 ms   p99  789 ms
round robin          average  128 ms   p99  692 ms
least connections    average   53 ms   p99  383 ms
best of two random   average   63 ms   p99  410 ms
```

The average falls from 128 ms to 53 ms, without a new machine. Round robin shares the **number** of requests. Least connections shares the **work**.

| Rule | Good for | Watch out |
| --- | --- | --- |
| Round robin | Requests that all take about the same time | Slow requests pile up |
| Weighted round robin | Servers of different size | You must keep the weights right |
| Least connections | Requests of very different length | A new, empty server gets everything at once |
| Best of two random | Many balancers side by side, each with its own view | Slightly worse than the best |
| Hash of the customer | The same customer should reach the same server | Uneven, and see below |

**Recommendation:** least connections, or best of two, for a shop like ours.

### Hashing: always the same server

Sometimes you *want* the same customer on the same server, because it already has this customer's data in memory. Then the balancer calculates a **hash**, a number that is always the same for the same customer, and takes `hash % 3` for three servers.

It works well, until you add a server. Now it's `hash % 4`.

**Predict.** A fourth server joins the three. How many of 100,000 customers [move](examples/hashing.cs) to another server?

```text
hash % servers: 75 % move
   A: 24,954   B: 25,100   C: 24,907   D: 25,039
consistent hashing: 24 % move
   A: 22,293   B: 29,208   C: 24,207   D: 24,292
```

With the simple rule, **three quarters** of all customers move, and lose what their old server had kept for them. The remainder of a division changes for almost everyone.

**Consistent hashing** solves this. Imagine a clock face. Every server gets places on it, and so does every customer. A customer belongs to the next server clockwise. When D joins, it takes only the customers just before its own places. All others stay.

```mermaid
flowchart LR
  A["A at 1 o'clock"] --> B["B at 5 o'clock"]
  B --> D["new: D at 7 o'clock"]
  D --> C["C at 9 o'clock"]
  C --> A
  class D new
  classDef new fill:#1f4e79,color:#ffffff
```

*D takes the customers between 5 and 7 o'clock, who belonged to C. Nobody else moves.*

With one place each, D would only relieve C. So each server gets many places, 200 in our program, and D takes a little from everyone. On average, about [one key in four](https://en.wikipedia.org/wiki/Consistent_hashing) moves when the fourth server joins. The shares aren't perfectly equal, as B shows. nginx offers this rule as [`hash ... consistent`](https://nginx.org/en/docs/http/ngx_http_upstream_module.html).

Our app servers are stateless, so the shop doesn't need this today. Remember it: it returns in chapter 20, where moving means copying terabytes.

The traffic is shared well now. On Monday at noon, server B crashes. Does the load balancer notice?

### Check your understanding

**Check yourself 8.** The balancer uses least connections. A new server starts and is still loading its data. What happens in its first seconds, and what helps? [Answer](#answers-to-chapter-8)

## 9. Health checks: no more requests for a dead server

**The shop now:** two app servers behind a balancer. Server B has just died.

Let's watch it. Two [real servers](examples/health.cs) stand behind a real balancer, and we stop B. 502 is the error "I couldn't reach the server behind me".

**Predict.** Nobody told the balancer about the crash. What do customers see?

```text
-- no checks
both up:           B A B A B A
B has just died:   502 A 502 A 502 A
4 seconds later:   502 A 502 A 502 A
```

Half of the requests fail, and it doesn't get better. The balancer is loyal to a dead server. It must **ask**. In a **health check**, it calls an address such as `/health` on every server, again and again. After some failures in a row, it stops sending requests there. When the checks succeed again, the server comes back.

```text
-- health check every second
both up:           A B A B A B
B has just died:   A 502 A 502 A A
4 seconds later:   A A A A A A
```

A few requests still fail, until the balancer has seen enough failed checks. This takes about **interval × number of failures**. With a check every 5 seconds and 2 failures, that is about 10 seconds. A check every 100 ms would be faster, but it would also throw out a server for one short hiccup.

The balancer may send a failed request to another server. That's safe for reading a page. For paying, it isn't, as chapter 19 shows.

### Can one server carry it all?

B is out, and A gets everything: 463 pages per second, with a capacity of 400. It is **116% busy**, and falls over too. Two servers were enough for the load, but not for a failure.

So count like this: how many servers does the peak need, **plus one**. We add a third server. If one dies, two are left, and each is 58% busy.

Cloud platforms can also add and remove servers by themselves, for example when the processors are more than 60% busy. This is **autoscaling**. It saves money at night. But a new server needs minutes to start, so it's too slow for a sudden rush, and for a failure.

### What should the check test?

It's tempting to test everything the server needs, also the database. Then the database is slow for a minute, **all** servers fail the check at once, and the balancer has nobody left. We [tried it](examples/deep.cs) with a shop where products don't need the database, but orders do. 200 means "OK":

| Health check | Product pages | Orders |
| --- | --- | --- |
| Tests the database too | 503 | 503 |
| Tests only the server itself | 200 | 500 |

The careful check made a small problem big. (Many balancers have a safety net and [use all servers when none is healthy](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/target-group-health-checks.html). We switched it off here, to show what it saves you from.) A health check should answer one question: **would another copy do better?** If the database is down, no other copy would.

### Updating without a break

The same mechanism lets us release at noon and not at night. Take one server out, let its running requests finish, update it, wait until it's healthy, and put it back. Then the next one. Letting the running requests finish is called **draining**.

For some minutes, old and new versions answer side by side, on the same database. So never rename a column in one step. **Add** the new one, let the program fill both, and **remove** the old one some releases later.

And if the new version is bad? Give it to one server first, and compare its errors and its p99 with the others. This is a **canary release**. If it looks bad, go back at once, and search for the reason later.

The app servers can die now, and nobody notices. And what if the load balancer dies?

### Check your understanding

**Check yourself 9.** The balancer checks every 10 seconds and needs 3 failures. How long can a dead server still get requests? [Answer](#answers-to-chapter-9)

## 10. Load balancer failover: protect the entrance too

**The shop now:** three app servers, one load balancer.

We removed one single point of failure and built a new one. If the balancer is gone, three healthy servers wait for requests that never come.

You know the answer already: a second one. But the old question comes back. Who sends customers to the right **balancer**? We can't put a balancer in front of the balancers forever.

The trick is that two balancers share **one address**:

```mermaid
flowchart LR
  U["customers"] --> V(("one address"))
  V --> L1["balancer 1: active"]
  V -.-> L2["balancer 2: waits"]
  L1 --> S["app servers"]
  L2 -.-> S
  class L2,V new
  classDef new fill:#1f4e79,color:#ffffff
```

*The waiting balancer takes over the address when the active one stops answering.*

- **Active and passive:** one works, and the other listens for its sign of life. When it stops, the second takes the address. This takeover is a **failover**. It's simple, but half of what you pay for is waiting.
- **Active and active:** both work, and share the customers. Nothing waits, but each must be able to carry **everything** alone. Two balancers at 70% each are not safe: when one dies, the other gets 140%.

How do customers find two active balancers? Through **DNS**, the system that turns `shop.example` into an address. It can answer with several addresses. But DNS is slow to change its mind: answers are remembered on the way, for a time called **TTL**. A customer may try a dead address for minutes. So DNS is good for the first step to a balancer, and too slow to replace one.

**Recommendation:** if you are in a cloud, use its managed load balancer. It is many machines behind one name, in several data centres, and its failover is somebody else's night shift. Building your own pair makes sense in your own data centre.

Now look at the picture of the shop again, and put your finger on each box. "What if this one dies?" Balancer: fine. App server: fine. Database ...

### Check your understanding

**Check yourself 10.** You move the shop to a new balancer and change the address in DNS. An hour later, some customers still arrive at the old one. Why, and how do you plan such a move? [Answer](#answers-to-chapter-10)

## 11. Database replication: a standby that takes over

**The shop now:** two balancers, three app servers, and one database that holds everything we own.

A dead app server costs us a few requests. A dead database costs us the shop, and perhaps the orders. We need a second copy.

But this is harder than with app servers. They are stateless, so any copy is as good as the other. A database is **all state**. The second copy is worth something only if it has the same data, and the data changes all the time.

So the copy is kept up to date. All writes go to one database, the **primary**. It sends every change to a **standby**. This is **replication**. If the primary dies, the standby becomes the new primary.

```mermaid
flowchart LR
  A["app servers"] --> P[("primary")]
  P -->|"every change"| S[("standby")]
  class S new
  classDef new fill:#1f4e79,color:#ffffff
```

*The standby only follows, until it's needed.*

### Does the primary wait for the standby?

Anna orders a helmet. The primary saves the order. When does it tell her "thank you"?

- **Asynchronous:** at once. The change goes to the standby a moment later. Fast, but if the primary dies in that moment, Anna has a confirmation, and nobody has her order.
- **Synchronous:** only after the standby has the order too. Nothing confirmed is lost while this holds, but every write is slower. And if the standby is away, either [writes wait](https://www.postgresql.org/docs/current/warm-standby.html#SYNCHRONOUS-REPLICATION), or the primary goes on alone, without that protection. It depends on the product and its settings.

Neither is better. Ask the business how much it may lose. Two numbers hold the answer:

- **RPO**, the recovery point objective: how much recent data may we lose? "None" means synchronous.
- **RTO**, the recovery time objective: how long may it take until we work again?

For orders, we choose synchronous, with **two** standbys. One confirmation is enough, so either of them may be away.

### Two dangers

**Two primaries.** The network between the databases breaks. The standby thinks the primary is dead, and takes over. But the primary is alive, and both accept orders. This is **split brain**, and merging the two later is misery. So the decision needs a **majority**: with three voters, only one side can have two of them. Of the two standbys, the one with the **newest** data takes over, or a confirmed order is missing. And before it starts, the old primary must be stopped from accepting writes.

The app servers don't need to know any of this. They connect to **one name**, and the failover points it to the new primary. Their open connections break, so they must connect again.

**A standby is not a backup.** Someone deletes all orders by mistake. The standby copies the mistake at once. You also need **backups** from earlier, and you need to have tried to restore one.

The shop can now lose any single machine. That took ten chapters of growth, and it's a real milestone. There is only one thing that bothers the accountant: the standbys cost more than the primary, and do nothing all day.

### Check your understanding

**Check yourself 11.** Replication is asynchronous, and usually 1 second behind. The primary burns down. One order per second was coming in. What is lost, and what do customers think? [Answer](#answers-to-chapter-11)

## 12. Read replicas: more reads, and sometimes old data

**The shop now:** 2,000,000 visitors a day, 2,315 pages per second. We run ten app servers, and that was easy. The database is 72% busy.

The bottleneck has moved, as chapter 5 promised. The database needs 11.6 of its 16 cores at the peak.

First, the cheap repairs. Is there a query without an index? Does a page ask the same thing five times? One such fix can halve the work, and costs nothing. We did all that.

Now look at **what** the database does. A visitor opens 20 pages, and 1 visitor in 20 buys something. That's 400 page views for one order. The shop is **read-heavy**: almost all of the work is reading.

The standbys have given us the idea: a copy has all the data, and could answer. A copy that answers reads is a **read replica**. The standbys stay free, because on the day one takes over, it needs all its power. So we add two more copies:

```mermaid
flowchart LR
  A["app servers"] -->|"writes"| P[("primary")]
  A -->|"reads"| R1[("replica 1")]
  A -->|"reads"| R2[("replica 2")]
  P --> R1
  P --> R2
  class R1,R2 new
  classDef new fill:#1f4e79,color:#ffffff
```

*One place to write, several to read. The standbys are still there, but not drawn.*

Two replicas share the reading, about 6 busy cores each. If one fails, the other can carry both halves. Need more? Add a third.

Notice what replicas do **not** help with: every write still goes to the primary, and is then repeated on every copy. Reads scale, and writes don't.

### The address that jumped back

A week later, Anna changes her address. She clicks Save, the page loads again, and shows the **old** address. She types it again. And again.

Her change went to the primary. The page after it was read from a replica, which hadn't received the change yet. This delay is the **replication lag**. It's usually short: [PostgreSQL says "typically under one second"](https://www.postgresql.org/docs/current/warm-standby.html), if the standby can keep up. Under heavy load, it can become many seconds.

How bad is it, and what helps? In this [simulation](examples/replicalag.cs), the replica is 20 ms behind, and 1 time in 20 it is 1 to 10 seconds behind. Each customer reads twice: right after saving, and 6 seconds later.

**Predict.** Rule two sends customers to the primary for 5 seconds after they saved something. Is the problem gone?

```text
always the replica            old address 3.6 %   reads on primary  0 %
own writes: primary for 5 s   old address 1.1 %   reads on primary 50 %
check the position            old address 0.0 %   reads on primary  4 %
```

- **Always the replica:** 3.6% of the reads show an old address.
- **Own writes from the primary for 5 seconds:** better, but not gone. When the lag is longer than 5 seconds, the old address is back. A time limit is a bet.
- **Check the position:** each change has a number. The app remembers the number of Anna's last change, and asks a replica only if it has got that far. Never wrong, and the primary gets only 4% of these reads. It costs more work to build.

The second rule is a common start. Send reads that must be right, such as stock at checkout, always to the primary.

"May this data be a little old?" We have just asked the most important question about data in large systems. It deserves a closer look.

### Check your understanding

**Check yourself 12.** The shop has twelve times more writes after a change, and the primary is full. A colleague suggests two more read replicas. What do you say? [Answer](#answers-to-chapter-12)

## 13. Consistency: strong, eventual, and what lies between

**The shop now:** one primary, two read replicas, and customers who sometimes see the past.

With one database, there was one truth. With copies, there is a new question: **after a change, who sees it, and when?** The answer is called the **consistency** of the system. There isn't only "right" or "wrong", but several promises that you can choose from:

| Promise | What the customer can rely on | In our shop |
| --- | --- | --- |
| **Strong** | After a change is confirmed, everyone sees it, as if there were one copy | The last helmet in stock |
| **Read your own writes** | You see your own changes. Others may see them later | Anna's address |
| **Monotonic reads** | Time doesn't run backwards: after the new price, you never see the old one again | Order status |
| **Eventual** | If nobody changes it any more, all copies become equal at some time | Number of reviews |

The middle two were [described by Werner Vogels](https://www.allthingsdistributed.com/2008/12/eventually_consistent.html), and they cover a lot of real life. People forgive that a review appears a minute later. They don't forgive that their own click was ignored.

The strict technical name for the first row is [linearizability](https://jepsen.io/consistency/models/linearizable).

How does time run backwards? Anna reloads a page. The first answer comes from replica 1, the second from replica 2, which is further behind. Her order was "shipped", and now it's "packed" again. The usual fix: one customer always reads from the same replica, as long as it lives.

### Why not strong everywhere?

Because it costs waiting, and sometimes it costs the answer. Imagine that the cable between two copies is cut. A customer asks the copy that is cut off. It has two choices:

- **Refuse:** "I can't be sure, try again later." It stays **consistent**, and isn't available.
- **Answer:** "This is what I know." It stays **available**, and may be wrong.

There is no third choice. This is the **CAP theorem**: when the network between copies is **partitioned** (P), you must choose between **consistency** (C) and **availability** (A). It's often sold as "pick two of three", which its author, Eric Brewer, calls [misleading](https://www.infoq.com/articles/cap-twelve-years-later-how-the-rules-have-changed/). You don't pick P. Cables break anyway. And while they work, you can have both C and A.

Even without a broken cable, there is a price: a copy that must ask the others first answers later. **Consistency costs latency.**

Decide it **for each kind of data**, and not for the whole system. Say it like this in an interview: "Stock at checkout is strong, because selling one helmet twice costs money. Product pages are eventual, because a price that is ten seconds old costs nothing, as long as checkout checks it again."

### Voting

Some databases have no primary. A write goes to several copies, and a read asks several. With 3 copies, write to 2 and read from 2. Then every read meets at least one copy that has the newest write. This is a **quorum**: `write + read > copies`. The price is that each request waits for two machines. And it's not automatically strong: two writes at the same moment, or one that stopped halfway, need extra rules.

The primary can breathe again, and we know what we promise. But the marketing team has news: next year, ten million visitors a day.

<!-- pending cross-reference: consensus and distributed locks, Consistency in distributed systems -->

### Check your understanding

**Check yourself 13.** Choose a promise for each: a bank balance before a withdrawal, the number of likes, and a draft that you type on your phone and continue on your phone. [Answer](#answers-to-chapter-13)


## 14. Cache: answer without asking the database

**The shop now:** 10,000,000 visitors a day, 11,574 pages per second. The app servers are no problem, we run 43 of them. The databases are far too small.

The table from chapter 1 says that the database work now needs 58 cores. A primary and two replicas have 48 together. We could buy five more replicas. But look at what they do all day:

> What is the name and price of the helmet? *49 euros.* What is the name and price of the helmet? *49 euros.* What is the name ...

The answer changes once a week, and we ask for it thousands of times per minute. Why not write it down?

A **cache** keeps answers that were expensive to get in a place that is fast to read, usually memory. All app servers share one, for example Redis.

```mermaid
flowchart LR
  A["app servers"] -->|"1. ask"| C["cache"]
  A -->|"2. only if it's missing"| D[("databases")]
  A -.->|"3. store the answer"| C
  class C new
  classDef new fill:#1f4e79,color:#ffffff
```

*The app asks the cache first. This way of working is called **cache-aside**.*

If the answer is in the cache, it's a **hit**. If not, it's a **miss**: the app asks the database, and stores the answer for the next customer.

We now sell 1,000,000 products. They don't all fit into the memory that we want to pay for. So how much must fit?

This [simulation](examples/cache.cs) assumes that a few products are very popular: number 1 is viewed ten times as often as number 10, and a hundred times as often as number 100. When the cache is full, the product that wasn't used for the longest time has to leave. That rule is called **LRU**, least recently used.

**Predict.** The cache holds 10,000 products, which is 1 in 100. How many of the views can it answer?

```text
products in cache   answered by cache   db cores at peak
                0                 0 %                 58
            1,000                40 %                 35
           10,000                58 %                 24
          100,000                78 %                 13
```

**1% of the products answer 58% of the views.** With 100,000 products, the databases need 13 cores and not 58, if all their work is such product pages. In real life, writes and changes take a part of the gain. That is the power of a cache: people all want the same things. How strong the effect is depends on *your* customers, so measure the **hit rate**, the share of hits.

Ask two questions before you cache something. **How often is it read for each change?** A cart changes with every click, so caching brings little. And **how old may it be?** This second question is where the trouble starts.

### Check your understanding

**Check yourself 14.** The hit rate goes from 90% to 80%. That sounds harmless. What does it mean for the database? [Answer](#answers-to-chapter-14)

## 15. Cache problems: old prices, and everyone asking at once

**The shop now:** a cache in front of the databases, and calm graphs.

### Problem one: the old price

You change the price of the helmet from 49 to 39 euros. The database knows. The cache doesn't, and customers still see 49. The copy is **stale**.

- **Let it expire.** Each entry gets a time to live (**TTL**), for example 60 seconds. Then it disappears, and the next customer brings the new price. Simple, and wrong for at most about 60 seconds.
- **Delete it when it changes.** The program that saves the price also deletes the cache entry. Nearly always fresh. But the program can crash between the two steps. Or a customer reads the old price from a replica just then, and stores it again.

**Recommendation:** do both. Delete on change, and let the TTL repair what goes wrong. And never charge a price from the cache. Checkout asks the primary.

### Problem two: everyone at once

The helmet is on the front page. Its entry expires at 12:00:00. In the 50 ms until the new answer is there, 500 requests arrive.

**Predict.** How many of them ask the database?

This [program](examples/stampede.cs) really runs 500 requests at once:

```text
everybody asks: database queries = 500
one asks, the others wait: database queries = 1
```

All of them. Each finds the cache empty, and each does the same work. This is a **cache stampede**, and it hits exactly the most popular products.

The second line is the cure: the first request asks the database, and the others wait for **its** answer. This is the heart of it:

```csharp
async Task<string> Shared(string key)
{
    if (cache.TryGetValue(key, out var value)) return value;
    var query = running.GetOrAdd(key, _ => new(AskDatabase));
    try { return cache[key] = await query.Value; }
    finally { running.TryRemove(key, out _); }
}
```

`GetOrAdd` gives everybody the same running query. In .NET, [`HybridCache`](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid) does this for you. It works inside one server, so with 43 servers, 43 queries can still arrive. The database survives that.

Entries can also expire together: after a restart, everything was stored in the same minute, so everything expires in the same minute. Add a little randomness to each TTL, for example 60 seconds plus 0 to 10.

### Problem three: the cache is gone

The cache crashes. Suddenly all 58 cores of work arrive at databases with 48. Our cache was meant as a help, and we made it a **part that must not fail**.

So plan for it: the cache gets a second copy too, and the app limits how many queries may run at once. Some customers then see "please try again". That is better than a database that lies on the floor for everyone.

There is an old joke that only two things are hard in computing: naming things, and knowing when to delete from a cache. Now you know why.

The databases are calm again. Then the bill from the network provider arrives.

### Check your understanding

**Check yourself 15.** After a deletion of the whole cache at noon, the database is overloaded, the pages fail, and the cache doesn't fill up again. Why doesn't it recover by itself? [Answer](#answers-to-chapter-15)

## 16. CDN: deliver pictures from near the customer

**The shop now:** 11,574 pages per second, each with about 500 KB of pictures and scripts.

Multiply it: 11,574 × 500 KB is almost 6 GB per second, or **46 Gbit/s**. Text is small, but pictures are heavy. And there is a second complaint. A customer in Sydney writes that the shop is slow, while our servers in Frankfurt are fast.

Light in a glass fibre travels about 200,000 km per second. Sydney is about 16,500 km away, so there and back takes at least **165 ms**. You can't buy a faster light. You can only be closer.

A **content delivery network** (CDN) has servers in many cities. Each keeps copies of our files. The customer in Sydney gets the picture from Sydney. Only the first request for a file at each place, and one after the copy expires, goes to our storage, the **origin**.

```mermaid
flowchart LR
  U["customer in Sydney"] -->|"pictures"| C["CDN in Sydney"]
  C -.->|"only if missing"| O["object storage, Frankfurt"]
  U -->|"cart, checkout"| L["load balancer, Frankfurt"]
  class C new
  classDef new fill:#1f4e79,color:#ffffff
```

*A CDN is a cache again, but near the customer.*

So it has the problems of chapter 15 too. You control it with a header, [`Cache-Control`](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Caching), which says how long a copy may be kept:

| Content | In the CDN? |
| --- | --- |
| Pictures and scripts | Yes, for a year. A change gets a **new file name**, such as `helmet-v2.jpg`, so nothing old is ever shown |
| Product pages, the same for everyone | Yes, for some seconds or minutes |
| Cart, orders, account | **Never.** Mark them `no-store` |

The last row is serious. If the CDN stores Anna's order page, the next visitor sees Anna's address. On Christmas Day 2015, [this happened to Steam](https://store.steampowered.com/oldnews/19852), the games shop. Under an attack, its caching partner changed a setting in a hurry, and customers saw the account pages of other people.

The reads are solved now, at every level: browser, CDN, cache, replicas. Then comes the big sale, and for the first time, the trouble is in the checkout.

### Check your understanding

**Check yourself 16.** You replace `logo.png` with a new picture under the same name. Half of the customers see the old logo for days. Why, and what do you do next time? [Answer](#answers-to-chapter-16)

## 17. Message queue: do slow work after the answer

**The shop now:** half a million orders on a normal day, about 29 per second at the peak.

What happens when Anna clicks "Buy"? The program saves the order, takes the money, sends a mail, creates an invoice and tells the warehouse. Then it says "thank you".

Today the mail server is slow and needs 8 seconds. So Anna waits 8 seconds. Then it breaks, and Anna sees an error, although her order was fine.

Why must Anna wait for a mail? She needs to know that her order is **saved**. The rest can happen a moment later.

So checkout writes a short message, "order 7 was placed", into a **queue**, and answers. Another program, a **worker**, takes messages from the queue and does the slow work.

```mermaid
flowchart LR
  A["checkout"] -->|"order 7 placed"| Q["queue"]
  Q --> W1["mail worker 1"]
  Q --> W2["mail worker 2"]
  class Q,W1,W2 new
  classDef new fill:#1f4e79,color:#ffffff
```

*Checkout doesn't wait for the workers, and doesn't notice when they are down.*

The invoice and the warehouse must hear about the order too. In a queue, each message goes to **one** worker. So checkout **publishes** "order 7 was placed" once, and each interested system gets a copy in a **queue of its own**. This is **publish and subscribe**. A new system can listen tomorrow, and checkout doesn't change.

A queue does two things. It **separates**: if the mail server is broken for an hour, the messages wait, as long as the queue is set to keep and retry them that long. And it **smooths**: a rush becomes a longer line, and not a crash.

Here is the sale. 100 orders per second for ten minutes, then 5 per second. The workers can send 40 mails per second:

```text
minute  5: 18,000 mails waiting, a new one is sent after  7.5 minutes
minute 10: 36,000 mails waiting, a new one is sent after 15.0 minutes
minute 15: 25,500 mails waiting, a new one is sent after 10.6 minutes
minute 20: 15,000 mails waiting, a new one is sent after  6.2 minutes
minute 25:  4,500 mails waiting, a new one is sent after  1.9 minutes
minute 30:      0 mails waiting, a new one is sent after  0.0 minutes
```

*[The program](examples/backlog.cs) behind it.*

Nobody got an error. But someone who bought at minute 10 gets the mail 15 minutes later. **A queue doesn't make work faster. It makes work wait.** If more arrives than you can handle all day long, the line grows forever. So watch the age of the oldest message, and add workers when it grows.

### The mail that came twice

A worker takes a message, sends the mail, and crashes before it can say "done". The queue doesn't know that the mail is out. It gives the message to another worker, and Anna gets two mails.

This can always happen. Many queues promise **at-least-once** delivery: they rather [send a message twice](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/standard-queues-at-least-once-delivery.html) than lose it. So a worker must be able to do the same message twice without harm. This property is **idempotency**. The worker remembers the numbers of finished messages, and skips what it knows. That catches most repeats, but not this one: the worker crashed before it could remember. If a second time does real harm, the **other side** must recognise it. The next two chapters show how.

A message that fails again and again must not block the others. After some attempts, it moves to a **dead-letter queue**, where a person looks at it.

One gap is left. Checkout saves the order in the database, then sends the message. If it crashes between the two, the order exists, and nobody hears of it. The usual cure is to save the message **in the same database transaction** as the order, and let a small program send it from there. This is the **transactional outbox**.

<!-- pending cross-reference: transactional outbox, System Design -->

The mail can wait. But some things can't: before we say "thank you", we must know that there is a helmet for Anna.

### Check your understanding

**Check yourself 17.** A colleague wants to put the stock check for the last helmet into the queue too, "because queues are fast". What will customers experience? [Answer](#answers-to-chapter-17)

## 18. Race conditions: two customers buy the last item

**The shop now:** the sale goes on. Orders are saved, and mails follow later.

One helmet is left. At 12:03, twenty customers click "Buy" in the same moment. This is what our checkout does:

1. Look at the stock. Is it at least 1?
2. Do some other work.
3. Take one away.

**Predict.** We ran it with 20 buyers on a [real SQL Server](examples/lastitem.cs). How many helmets did we sell?

```text
first look, then take: sold 19, stock is now -18
```

One helmet, 19 sales. Between the look and the taking, others looked too. 19 of them saw "1", and only one came too late. This is a **race condition**: the result depends on who is faster. On a quiet day you never see it, and in a sale you see it all day.

The look and the taking must be **one step** that nobody can come between. The database can do that:

```sql
UPDATE stock SET amount = amount - 1
WHERE product = 7 AND amount > 0
```

The database lets only one of them change the row at a time. The others wait, and then their `WHERE` is checked again. The answer says how many rows changed. **One** means it's yours. **Zero** means sold out.

```text
take only if one is left: sold 1, stock is now 0
```

Notice who decides: **the database, and not our program**. We have many app servers, and none of them knows what the others are doing. This also works only because all stock changes go to one primary. A read replica or a cache may show the number on the page, but it can never sell.

### The helmet that waits for a payment

Now Anna has the helmet, but she hasn't paid yet. If the payment fails, nobody else could buy it.

So taking an item is a **reservation**, with a time: "this helmet is Anna's until 12:13". Payment accepted: the reservation becomes an order. Payment refused, or time over: a job puts the helmet back. It must do so **only if** the reservation is still open, in the same kind of single step, or it puts one back twice. And if the answer of the bank is still missing, it asks the bank first, or cancels the payment. Money that arrives too late is paid back.

One thing remains slow: that single row. Every buyer of this helmet waits in line for it. For a normal shop, this is no problem. For a concert with 100,000 fans, it's *the* problem, and people build waiting rooms in front of it.

The helmet is safe. Next, we need the money. And the card is checked by a service that belongs to somebody else.

### Check your understanding

**Check yourself 18.** A colleague solves the race with a lock in the C# program: only one checkout at a time may run the three steps. It works on their laptop. Does it work in our shop? [Answer](#answers-to-chapter-18)

## 19. Timeouts, retries and idempotency: survive a slow partner

**The shop now:** 29 orders per second, and each calls the payment service of a bank partner. It normally answers in 0.3 seconds.

On Friday it needs 10 seconds. It doesn't fail. It's only slow. Soon, customers can't log in, change a cart or see their orders. None of these pages needs a payment. What do they have in common?

Count the open calls. There is a simple rule, [Little's law](https://en.wikipedia.org/wiki/Little%27s_law): *open requests = requests per second × seconds that each one takes*.

- Normally: 29 × 0.3 = about **9** open calls.
- On Friday: 29 × 10 = **290** open calls.

Our checkout made one mistake: it kept its connection to the primary database open while it waited. The primary accepts only so many, [typically 100 by default in PostgreSQL](https://www.postgresql.org/docs/current/runtime-config-connection.html). Now checkouts that do nothing but wait hold all of them, and everyone else who needs the primary stands in line. **A slow neighbour is more dangerous than a dead one**: a dead one often refuses at once.

### Give up in time

The first repair: finish the work in the database *before* you call somebody else, and open a new connection afterwards. The second: every call to another system gets a **timeout**: "if there is no answer in 1 second, I stop waiting", from the first attempt to connect. Then we try again. Perhaps it was only a hiccup.

**Predict.** The payment takes 1.5 seconds today, we stop after 1 second, and try three times. What happens to Anna's card? This is a [real service and a real client](examples/payment.cs):

```text
  attempt 1: no answer in 1 second
  attempt 2: no answer in 1 second
  attempt 3: no answer in 1 second
/pay: charged: 3
```

Three times! We stopped **waiting**. The other side didn't stop **working**. A timeout doesn't mean "it failed". It means "**I don't know**".

This is the cure:

```text
  attempt 1: no answer in 1 second
  attempt 2: payment 1
/pay-with-key: charged: 1
```

The shop creates a unique number for this payment and sends the **same** number with every attempt. This is an **idempotency key**. The payment service remembers it. Our second attempt found the first one still running, waited for it, and got its answer. Other services say "still busy" instead: [Stripe](https://docs.stripe.com/error-low-level) answers 409. Then wait, and ask again with the **same** number. Take a new number only for a new payment, for example with another card after a clear "refused".

Our own checkout needs one too, because Anna also clicks "Buy" twice. The number is created when the checkout page is *shown*, so both clicks send the same one. It is stored with the order, and a **unique constraint** in the database lets only one of the two through. And if we never get an answer? The order stays "pending", and a job asks the bank partner later.

### Don't make it worse

Retries are dangerous for a system that is already struggling: three attempts can mean three times the load. So:

- Retry only what is safe to repeat, and only a few times.
- Wait longer before each new attempt, and add some randomness, so that not everyone returns in the same second. This is **exponential backoff with jitter**.
- Retry in **one** place. When five layers each try three times, [the last one gets 243 times the load](https://builder.aws.com/content/3EumjoZascWd1oZiEgL8ORlv3qE/timeouts-retries-and-backoff-with-jitter).
- Stop asking for a while when almost everything fails. This is a **circuit breaker**: like a fuse, it opens, and later lets one call through to test.
- Limit the open calls to each partner, for example 50. Then a slow payment service can't take everything from the rest of the shop. This is a **bulkhead**, like the walls in a ship.

And what does Anna see? Decide it: "We received your order, and we'll confirm the payment by mail." Doing less, instead of nothing, is **graceful degradation**.

The checkout survives bad days now. In the meantime, the quietest part of the system has been growing.

<!-- pending cross-reference: circuit breakers and overload, Resilience -->

### Check your understanding

**Check yourself 19.** The browser waits 5 seconds, our app waits 10 seconds for the payment. What is wrong with these two numbers? [Answer](#answers-to-chapter-19)

## 20. Sharding, SQL and NoSQL: split data that outgrows one database

**The shop now:** ten million visitors a day, and a new feature: "You looked at these products recently".

For this feature, we save every page view. Orders are few, 29 per second. Page views are not: **11,574 writes per second** at the peak, 200 million rows a day. With 200 bytes for each, that's 40 GB a day, and **almost 15 TB a year**.

Let's see what we have. A cache? It helps reads. Read replicas? Reads as well, and every one of them must do all the writes too. A bigger machine? For a while. This is the first problem in our story that copies can't solve. We are **write-heavy and data-heavy** now, and we must split the data.

### First, split inside one database

Keep each month in its own part of the table. This is **partitioning**. A query for this week reads one part and not the whole history, and deleting an old month takes a moment. It's still one machine. **Recommendation:** do this first, and ask whether you need last year's page views at all.

### Then, over several databases

If one machine isn't enough, give each of four databases **a part of the rows**. This is **sharding**, and each database is a **shard**. The column that decides who gets a row is the **shard key**, and everything depends on it.

**Predict.** Three ideas for the key: the month, the country, or the customer. Which one spreads one day of writes evenly over four shards?

```text
by month:                         100 %   0 %   0 %   0 %
by country:                        66 %  17 %   9 %   9 %
by customer:                       21 %  21 %  36 %  21 %
by customer, without the program:  25 %  25 %  25 %  25 %
```

*Share of the writes that each shard gets, from this [simulation](examples/sharding.cs).*

- **By month:** all writes of today go to one shard, and three are idle. Good for deleting, terrible for writing.
- **By country:** Germany is bigger than the others, and always will be. Its 66% also include the program from the next line.
- **By customer:** nearly even, but the third shard gets 36%. In our data, one "customer" is a program that reads prices all day, and causes 15% of all views. The last line, without it, is perfect.

One value that gets far too much traffic is a **hot key**. No hash can split it, because it's one key. You handle it separately: limit it, cache it, or spread it over several keys, such as `10-a` and `10-b`, and collect them when you read.

A good shard key has many different values, spreads the load, and **is known in almost every query**. "What did Anna look at?" has the customer in it, so it asks one shard. We choose the customer.

### What we pay

- **Questions without the key ask everyone.** "The ten most viewed products today" needs all four shards. We count that separately, with messages from a queue.
- **No simple transaction or join** over two shards.
- **More machines, more failures.** Each shard needs its own standby and backups.
- **Moving data.** When a fifth shard joins, some rows must move, while the shop is running. With `hash % 4`, most of them would. So here is **consistent hashing** again, from chapter 8. Another common way: divide the data into many small pieces from the start, for example 1,024, and keep a list of which piece lives where. To grow, you move some pieces.

**Recommendation:** shard late, and only the data that needs it. Our orders stay together in one SQL database, where stock and payments are easy to keep correct. Only the page views move out.

### SQL or NoSQL?

This is the moment for the famous question. A relational (**SQL**) database is good at relations, transactions and new questions. Many **NoSQL** databases give up a part of that, and in return split the data by a key for you. So don't ask what is modern. Ask what you will ask the data:

| | Orders | Page views |
| --- | --- | --- |
| Questions | Many kinds | One: the latest of one customer |
| Rows that change together | Yes: with the stock | No |
| Writes | 29 per second | 11,574 per second |
| Losing one row | Unacceptable | Nobody notices |
| **Choice** | **SQL** | **NoSQL**, such as DynamoDB or Cassandra |

Both in one shop is normal. And that program that reads prices all day? It's next.

### Check your understanding

**Check yourself 20.** A company sells its software to 500 firms and shards by firm. One firm is as large as 200 others together. What happens, and what can they do? [Answer](#answers-to-chapter-20)

## 21. Rate limiting, API gateway and services: protect the entrance

**The shop now:** every part can grow. But one program causes 15% of all page views.

It belongs to a price comparison site, and it isn't evil. But it pays nothing, and it takes the place of customers. Another day, it will be a mistake in our own mobile app, or an attacker who tries passwords.

A **rate limit** says: each client may send only so many requests in a certain time. Who asks for more gets the status **429, too many requests**, and best also a hint when to come back.

"10 per second" sounds simple. Count the requests in each second, and start again at zero in the next. This is a **fixed window**. The program sends 10 requests at 0.9 seconds, 10 more at 1.1, and 10 more at 1.2.

**Predict.** How many get through in these 0.3 seconds?

```text
fixed window: at 0.9 s 10 pass, at 1.1 s 10 pass, at 1.2 s 0 pass
token bucket: at 0.9 s 10 pass, at 1.1 s 2 pass, at 1.2 s 1 pass
```

The fixed window lets 20 pass within 0.2 seconds, because a new second has begun. The **token bucket** works differently. Imagine a bucket with 10 coins. Each request takes one. Ten new coins per second fall in, until it's full. An empty bucket means no. So a short burst is fine, and in the long run nobody gets more than 10 per second. This is the [whole rule](examples/ratelimit.cs):

```csharp
public bool Allow(int now)
{
    int refilled = (now - _last) / msPerToken;
    _tokens = Math.Min(Size, _tokens + refilled);
    _last += refilled * msPerToken;
    if (_tokens == 0) return false;              // the bucket is empty
    _tokens--;                                   // take one token
    return true;
}
```

### One limit, 43 servers

Each app server that counts alone sees only its share. So a client could get up to 43 times the limit. The counters must be **shared**, for example in Redis, or the limit must stand where all requests pass.

**Who** is counted? A whole office shares one IP address, and an attacker has thousands. Count by account or API key if you can, and by address only for visitors you don't know.

### API gateway

About this time, the team has grown to forty people, and they are in each other's way. Two parts of the shop can live alone, with a team and data of their own: the **search**, which needs a special index over a million products, and the **recently viewed** products from chapter 20. We make them separate programs, called **services**.

Now every service needs the same things: check the login, limit the rate, write logs. And the mobile app would need to know three addresses.

An **API gateway** is one entrance for all of them. It's a reverse proxy again, with a new job:

```mermaid
flowchart LR
  U["app, browser, partners"] --> G["API gateway: login, limits, routes"]
  G --> P["shop: products, orders, payments"]
  G --> O["search"]
  G --> Y["recently viewed"]
  class G new
  classDef new fill:#1f4e79,color:#ffffff
```

*Shared rules in one place. Load balancers still stand in front of the copies of each service.*

Keep it thin. It checks **who** you are. Only the shop itself can know whether order 7 is **yours**. As soon as prices or discounts move into the gateway, every team waits for the team that owns it.

**Don't split too early, or in the wrong place.** Orders, stock and our payment records stay in one program, because they change together, in one transaction. You have seen the other way with the bank: it is outside, so we needed a reservation, and a step that takes it back. Work in steps with an undo for each is a **saga**. With three services, *every* change would need one. Services solve a problem of *people*, and they cost: calls over the network, failures in a row (chapter 4), and slow pages. If a page needs 20 services and each is slow 1 time in 100, about 18% of the pages are slow. For a small team, one well-organised program is better.

One question from the insurance company is left: "What happens if your data centre burns down?"

<!-- pending cross-reference: splitting a system into services, Microservices -->

### Check your understanding

**Check yourself 21.** The limit is 100 requests per minute for each address. A university calls: nobody there can shop. What happened, and what do you change? [Answer](#answers-to-chapter-21)

## 22. Several regions: survive the loss of a whole location

**The shop now:** two of everything, but all of it near Frankfurt.

Remember chapter 4: ask what the copies **share**. Cloud providers build several data centres close together, called **availability zones**. Put your servers and the standby in different zones, and a fire in one is just a failover. That is cheap, and every serious system does it.

Losing a whole **region** is much rarer. Protection against it is much more expensive. There are three levels:

| Level | What waits in the second region | Back after | Price |
| --- | --- | --- | --- |
| **Backup** | Only a copy of the data | Hours or days | Small |
| **Active and passive** | A replica of the database and some servers | Minutes | Medium |
| **Active and active** | A complete shop that also serves customers | Seconds, for most | High, and the program must change |

*The times are rough, and depend on your practice.*

The servers are easy. The **data** is hard. Frankfurt to Sydney and back takes 165 ms, so waiting for a confirmation from there makes every order slow. Between regions, replication is therefore usually asynchronous, and the last seconds can be lost: the RPO isn't zero.

With active and active, two customers can buy the last helmet at the same moment, on two continents. Either one region decides about each helmet, or you accept the conflict and write one of them a friendly mail.

**Recommendation:** several zones from the start, backups in a second region, and a tested plan. Two active regions only if the business can say what an hour of outage costs, and it's more than this. A failover that nobody has ever practised doesn't work.

We chose active and passive. And with that, look at what became of our little server.

### Check your understanding

**Check yourself 22.** The manager asks for "no downtime and no lost data, even if a region is lost". Which two questions do you ask? [Answer](#answers-to-chapter-22)


## 23. The finished design: what every box is for, and how to present it

**The shop now:** ten million visitors a day. This is what grew out of one server:

```mermaid
flowchart LR
  U["customers"] --> C["CDN"]
  U --> L["load balancers, gateway"]
  L --> A["shop: app servers"]
  L --> S["search"]
  L --> V["recently viewed"]
  V --> H[("page views, 4 shards")]
  A --> K["cache"]
  A --> P[("primary, standbys")]
  A --> R[("read replicas")]
  A --> Q["queue"]
  Q --> W["workers"]
```

*Every box answers a problem that we really had. A passive copy waits in a second region.*

You can now tell the reason for each one:

| What we saw | What we added | What it cost | Chapter |
| --- | --- | --- | --- |
| Pages wait at 98% busy | A bigger server | Has a limit, still one machine | [3](#3-vertical-scaling-a-bigger-server-and-its-limits) |
| Program full, database fine | More app servers | Must be stateless | [6](#6-horizontal-scaling-several-stateless-servers) |
| Two addresses | Load balancer | Must not fail itself | [7](#7-load-balancer-one-address-for-several-servers) |
| Requests to a dead server | Health checks, one spare | A wrong check stops everything | [9](#9-health-checks-no-more-requests-for-a-dead-server) |
| Database is a single point of failure | Standby, backups | Slower writes, or lost seconds | [11](#11-database-replication-a-standby-that-takes-over) |
| Too many reads | Read replicas | Old data | [12](#12-read-replicas-more-reads-and-sometimes-old-data) |
| The same questions all day | Cache | Old data, stampedes | [14](#14-cache-answer-without-asking-the-database) |
| Heavy pictures, far customers | CDN | Old files | [16](#16-cdn-deliver-pictures-from-near-the-customer) |
| Customers wait for a mail | Queue and workers | Later, and sometimes twice | [17](#17-message-queue-do-slow-work-after-the-answer) |
| Twenty buyers, one helmet | One step in the database, reservations | All wait for one row | [18](#18-race-conditions-two-customers-buy-the-last-item) |
| A slow partner | Timeout, retry with a key | "Unknown" as a result | [19](#19-timeouts-retries-and-idempotency-survive-a-slow-partner) |
| Too many writes and rows | Sharding | Hard questions across shards | [20](#20-sharding-sql-and-nosql-split-data-that-outgrows-one-database) |
| One client takes too much | Rate limit | Shared counters | [21](#21-rate-limiting-api-gateway-and-services-protect-the-entrance) |
| Forty people in one program | Two services, API gateway | More calls that can fail | [21](#21-rate-limiting-api-gateway-and-services-protect-the-entrance) |
| A whole region can fail | Second region that waits | Money, and practice | [22](#22-several-regions-survive-the-loss-of-a-whole-location) |

One thing is not in the picture, and it was in every chapter: we **measured** first. For each box, watch four things: how many requests, how long they take (p99), how many fail, and how full it is. Such numbers are **metrics**. **Logs** tell what happened to one order, and a **trace** follows one request through all the boxes. Wake somebody at night only when customers feel it, that is, when the SLO is in danger.

### In the interview: 45 minutes

You have practised the story in the right order. In an interview you tell it faster, and you start with questions, because the interviewer has the numbers.

| Time | Step | For our shop |
| --- | --- | --- |
| 5 min | **Requirements** | What must it do? Browse, buy. How well? Visitors, speed, outage, what may never be lost, what may be old |
| 5 min | **Estimate** | 2,300 pages per second on average, 11,600 at the peak, 29 orders |
| 5 min | **API and data** | `GET /products/7`, `POST /orders` with an idempotency key; tables for orders, stock, payments |
| 10 min | **Simple design** | Load balancer, app servers, one database with a standby. Follow one request through it |
| 15 min | **Go deeper** | Find what breaks first, repair it, say the price. Then the next |
| 5 min | **Summary** | The weakest point, and what you would do at ten times the load |

What the system does is called the **functional requirements**. How well it does it is called the **non-functional requirements**, and those decide the design. Say also what you leave out: "no recommendations today".

For "API and data", two requests and a few tables are enough:

```text
POST /orders   Idempotency-Key: 8f3a   { "items": [{ "product": 7, "amount": 1 }] }
  201 { "order": 1042, "status": "pending" }      the same key gives the same answer
GET /orders/1042
  200 { "order": 1042, "status": "paid" }

products (id, name, price)          stock  (product, amount)
orders   (id, customer, key, status)   key is unique
payments (id, order, status)       order_items (order, product, amount, price)
```

Don't draw the finished picture in the first minute. It shows that you know the boxes. The way there shows that you know **why**.

### Say a decision in four parts

> "I would add **read replicas**, *because* there are 400 page views for each order, and the database is 72% busy with reading. *The price* is that a page can be a little old, so checkout reads from the primary. *I would change my mind* if writes were the problem, because replicas don't help there."

Choice, reason, price, and what would change it. This works for every box in the table, and it's what separates a senior answer from a list.

### Check your understanding

**Check yourself 23.** Halfway through, the interviewer says: "Now it's 100 times bigger." What do you do first? [Answer](#answers-to-chapter-23)

## 24. Problems from production: find the cause from the symptom

Five nights on call. Try to name the cause before you read on.

### Problem 1: more servers, and the shop is slower

**What you see.** The team doubled the app servers before a sale. Now there are database errors.

**What happens.** The bottleneck was the database. More servers opened more connections ([chapter 5](#5-bottleneck-find-the-part-that-is-full)).

**How to confirm it.** The app servers are idle and wait. The database is at its limit of processors or connections.

**The fix.** Fewer app servers now. Then take work off the database: an index, a cache, replicas, and a limit on connections that is calculated from the database's side.

**The trade-off.** A cache and replicas bring old data.

### Problem 2: everything answers 503, and only the database is slow

**What you see.** All app servers run, and the load balancer says that none is healthy.

**What happens.** The health check also tests the database, so all servers fail it together, and this balancer has no safety net ([chapter 9](#9-health-checks-no-more-requests-for-a-dead-server)).

**How to confirm it.** `/health` waits for a query.

**The fix.** Test only the server itself. Watch the database separately.

**The trade-off.** A server that alone lost its connection to the database now stays in. Compare the errors per server to find it.

### Problem 3: customers say that their changes disappear

**What you see.** "I saved it, and it's gone." A minute later, it's there again.

**What happens.** The page after saving reads from a replica that is behind ([chapter 12](#12-read-replicas-more-reads-and-sometimes-old-data)), or from an old cache entry ([chapter 15](#15-cache-problems-old-prices-and-everyone-asking-at-once)).

**How to confirm it.** Compare the primary, the replica and the cache at that moment. Look at the graph of the replication lag.

**The fix.** Read your own writes from the primary, and delete the cache entry on change.

**The trade-off.** A little more work for the primary.

### Problem 4: every hour, the database jumps to 100%

**What you see.** Short peaks, always at the same minute.

**What happens.** Many cache entries were stored together, and expire together ([chapter 15](#15-cache-problems-old-prices-and-everyone-asking-at-once)).

**How to confirm it.** The hit rate falls in the same seconds. The same few queries run hundreds of times at once.

**The fix.** A random part in each TTL, and one query at a time per product.

**The trade-off.** The other requests wait for that one query. If it hangs, they all do, so give it a timeout.

### Problem 5: some customers paid twice

**What you see.** Timeouts in the log, and two payments for one order.

**What happens.** The first call worked, but the answer came too late, and somebody retried ([chapter 19](#19-timeouts-retries-and-idempotency-survive-a-slow-partner)).

**How to confirm it.** Find two payments with the same order number, a few seconds apart, next to a timeout.

**The fix.** One idempotency key per payment, sent with every attempt, and retries in one place only.

**The trade-off.** Keys must be stored, for as long as somebody might retry.

### From the sign to the cause

| What you see | Look here first |
| --- | --- |
| Slow at high load, fine at night | Waiting: how busy is each part? ([2](#2-latency-and-percentiles-why-pages-get-slow)) |
| Good average, angry customers | p99 ([2](#2-latency-and-percentiles-why-pages-get-slow)) |
| Lost carts | State in a server's memory ([6](#6-horizontal-scaling-several-stateless-servers)) |
| One server busy, the others idle | Layer 4 with long connections ([7](#7-load-balancer-one-address-for-several-servers)) |
| One shard busy, the others idle | Shard key or hot key ([20](#20-sharding-sql-and-nosql-split-data-that-outgrows-one-database)) |
| One slow partner stops everything | No timeout, shared connections ([19](#19-timeouts-retries-and-idempotency-survive-a-slow-partner)) |
| Mails arrive hours late | Queue grows faster than it's emptied ([17](#17-message-queue-do-slow-work-after-the-answer)) |

## 25. Preparing for the interview

Answer aloud first, then compare. System design is asked mostly at senior level and above.

### What separates the levels

The question: **"Design an online shop."**

- **A basic answer** draws all boxes at once: load balancer, cache, queue, shards.
- **A senior answer** asks for numbers, starts simple, finds what breaks first, and knows how each part fails.
- **A staff answer** adds how it's run: what is measured, how a change is released and taken back, which team owns what, and what happens at 3 in the morning.
- **A principal or architect answer** compares options over years: build or buy, one region or two, what it costs in money and people, and what the company should **not** build yet.

### Say it in one minute

**Vertical or horizontal scaling?**

"Vertical means a bigger machine. Nothing changes in the program, so I start there. But it stays one machine: if it fails, everything stops, and to change it I need a break. Horizontal means more machines. It survives a failure and grows further. The price is a load balancer, and servers that keep no state. I decide with a measurement: first I look which part is full. App servers I scale out early. The database I scale up for as long as I can, because splitting data is hard."

- Follow-up: what makes a service hard to scale out? State in memory or on its disk, and jobs that must run once.
- See [chapters 3](#3-vertical-scaling-a-bigger-server-and-its-limits) and [6](#6-horizontal-scaling-several-stateless-servers).

**What does a load balancer do, and what if it fails?**

- One address, shares requests between copies, stops sending to dead ones with health checks, lets you release without a break.
- Layer 4 chooses per connection, layer 7 per request. Least connections when requests differ in length.
- It needs a partner with a shared address, or a managed one.
- Follow-up: what should the health check test? Only what another copy would do better.
- See [chapters 7](#7-load-balancer-one-address-for-several-servers) to [10](#10-load-balancer-failover-protect-the-entrance-too).

**The database is too slow. What do you do?**

- Measure. Fix queries and indexes. Then ask: reads or writes?
- Reads: cache the popular answers, add replicas. Price: old data.
- Writes or size: bigger machine, partitions, move data that doesn't belong there, and shard last.
- Follow-up: why shard last? Queries over shards, no simple transactions, moving data while running.
- See [chapters 12](#12-read-replicas-more-reads-and-sometimes-old-data), [14](#14-cache-answer-without-asking-the-database) and [20](#20-sharding-sql-and-nosql-split-data-that-outgrows-one-database).

**What is eventual consistency? When is it fine?**

- Copies may differ for a while. If changes stop, they become equal.
- Fine where old data costs nothing: reviews, product pages. Not for the last item in stock or a balance.
- There are useful steps between: read your own writes, monotonic reads.
- Follow-up: what does CAP say? When the network between copies is cut, refuse or risk an old answer. It says nothing about normal days.
- See [chapter 13](#13-consistency-strong-eventual-and-what-lies-between).

### Questions to practise

**1. How do you keep a cache correct?** *They look for honesty: you can't, completely.*

- TTL limits how long it's wrong. Deleting on change makes it fresh nearly always. Both together.
- Follow-up: what if deleting fails? The TTL repairs it. What must never come from the cache? The price that is charged.
- See [chapter 15](#15-cache-problems-old-prices-and-everyone-asking-at-once).

**2. The primary database dies at the peak. What happens?** *They test failover from start to end.*

- A majority decides that it's dead, the old one is locked out, the standby takes over, and the apps connect again. Some seconds or minutes without writes, while reads go on.
- Follow-up: what is lost? Nothing confirmed with synchronous replication, the last moments with asynchronous.
- Follow-up: how do you know that it works? You practise it.
- See [chapter 11](#11-database-replication-a-standby-that-takes-over).

**3. How do you choose a shard key?** *They test whether you think of hot keys and queries.*

- Many values, even load, known in almost every query. Test it with real data.
- Follow-up: one customer is huge. Give that customer its own shard, or split its key.
- See [chapter 20](#20-sharding-sql-and-nosql-split-data-that-outgrows-one-database).

**4. When would you use a queue, and when not?** *They want both sides.*

- For work that may happen later, for rushes, and to be independent of a slow system.
- Not when the user needs the result now. And it hides overload: the line grows silently.
- Follow-up: a message arrives twice. The worker must recognise it.
- See [chapter 17](#17-message-queue-do-slow-work-after-the-answer).

**5. A call to a partner timed out. What do you know?** *They test the word "unknown".*

- Nothing. It may have worked. Retry with the same idempotency key, or ask for the state.
- Follow-up: everyone retries at once. Backoff, jitter, few attempts, one layer, circuit breaker.
- See [chapter 19](#19-timeouts-retries-and-idempotency-survive-a-slow-partner).

**6. How would you limit requests over many servers?** *They test shared state.*

- Token bucket, counters in a shared fast store, key by account. Status 429.
- Follow-up: the counter store is down. Let requests through or refuse them? For browsing, let them through. For password attempts, be strict.
- See [chapter 21](#21-rate-limiting-api-gateway-and-services-protect-the-entrance).

**7. Estimate the storage for photos.** *1 million uploads a day, 2 MB each, kept 3 years.* *They look for the method.*

- 2 TB a day, about 730 TB a year, about 2.2 PB in three years, for one copy.
- Follow-up: what makes it cheaper? Smaller versions, cheaper storage for old files, deleting.
- See [chapters 1](#1-one-server-run-the-whole-shop-on-one-machine) and [20](#20-sharding-sql-and-nosql-split-data-that-outgrows-one-database).

### Scenarios

**1. The flash sale.** *Senior.* At noon, 500 bicycles are sold at half price. You expect 50 times the normal traffic for ten minutes.

- Reads: pages from the CDN and the cache. Start the servers **before** noon, because autoscaling is too slow.
- The real problem is one row: the stock of that bicycle. The database decides with "take one only if one is left", and a reservation ends when the payment doesn't come.
- Protect it: a waiting room or a limit in front, and an honest "sold out" as early as possible.
- See [chapters 9](#9-health-checks-no-more-requests-for-a-dead-server), [18](#18-race-conditions-two-customers-buy-the-last-item), [14](#14-cache-answer-without-asking-the-database) and [21](#21-rate-limiting-api-gateway-and-services-protect-the-entrance).

**2. Three teams, one database.** *Staff.* Products, orders and marketing use the same database. A marketing report stops the checkout every Monday.

- Today: send the report to a replica, with a limit on its time.
- Then: decide who owns which tables. Marketing gets its data by messages, and not by reading foreign tables.
- Ask what hurts before you split into services. Clear borders inside one program may be enough.
- See [chapters 12](#12-read-replicas-more-reads-and-sometimes-old-data), [17](#17-message-queue-do-slow-work-after-the-answer) and [21](#21-rate-limiting-api-gateway-and-services-protect-the-entrance).

**3. "We need two active regions."** *Architect.* The board has read about an outage of a large cloud region.

- Ask: what does one hour cost us? How much data may we lose? Which laws say where data must stay?
- Compare the three levels with their yearly cost, including people and practice.
- A good answer can be "no": several zones, a passive second region, and a test every quarter.
- See [chapter 22](#22-several-regions-survive-the-loss-of-a-whole-location).

### From your own work

- Tell your own system as this story: how did it start, what broke first, what did you add, and what did that cost?
- Which part would you remove today, because nothing needs it?

## 26. Answers

Each answer first gives the result, and then the reason.

### Answers to chapter 1

1. About 2,000 per second on average, and 10,000 at the peak. 10 million × 20 = 200 million a day, divided by about 100,000 seconds.

### Answers to chapter 2

2. Most requests became a little faster, and a small group much slower. The average fell, and the p99 rose. The small group writes to support.

### Answers to chapter 3

3. It won't help. At 20% busy, nobody waits for a core. A bigger machine takes away waiting, not work. Make the query faster, for example with an index.

### Answers to chapter 4

4. About 99.5%, because you multiply: 0.999 five times. That is about 3.6 hours a month, although each service alone is down only 43 minutes.

### Answers to chapter 5

5. The database was the bottleneck. Each app server opens its own connections, so the database got twice as many, and refuses some. The extra servers made it worse.

### Answers to chapter 6

6. Both servers have the timer, so every customer gets two mails. Let one machine do it, or let the servers agree through the shared database: who writes "I do it tonight" first, does it.

### Answers to chapter 7

7. All requests now come from the balancer's address. After a few wrong passwords from different people, the shop blocks that one address, and so everyone. It must read the customer's address from the header that its own balancer wrote.

### Answers to chapter 8

8. It has no open requests, so it gets every new one at once, while it's still slow. Let it report "healthy" only when it's ready, or raise its share slowly (**slow start**), if your balancer can.

### Answers to chapter 9

9. About 30 seconds, plus the time that the last check waits for an answer.

### Answers to chapter 10

10. The old answer is remembered on the way until its TTL ends, and some programs keep it even longer, or keep their connection open. Lower the TTL some days before, let both balancers run, and switch the old one off when it's quiet.

### Answers to chapter 11

11. The orders of the last second: about one. Its customer has a confirmation, and we don't know the order. That is what "asynchronous" means. If this isn't acceptable, orders need synchronous replication.

### Answers to chapter 12

12. It won't help. Every write runs on the primary and on every replica. For writes: fewer or combined writes, a bigger primary, or splitting the data.

### Answers to chapter 13

13. The balance: strong, or money is spent twice. Likes: eventual. The draft: read your own writes, because only you look at it.

### Answers to chapter 14

14. The misses double from 10% to 20%, and so does the work of the database. A high hit rate is fragile: always look at the misses.

### Answers to chapter 15

15. Every page now needs the database, which is too slow, so the requests time out before they can store an answer. The cache stays empty, and the customers press "reload". Let in fewer requests, fill the cache with the popular products first, and then open slowly.

### Answers to chapter 16

16. Browsers and the CDN keep the old file for as long as the header allowed. You can delete it from the CDN, but not from the browsers. Next time, use a new name for each version.

### Answers to chapter 17

17. They get "thank you", and some minutes later "sorry, sold out". The answer is needed **before** we promise something, so it can't wait in a queue. (With a flash sale, you may do it on purpose, but then say "we'll tell you soon".)

### Answers to chapter 18

18. No. The lock lives in the memory of one server, and there are many. Two checkouts on two servers don't see each other's lock. The decision must be made where all of them meet: in the database.

### Answers to chapter 19

19. The browser gives up first. The customer sees an error and clicks again, while the app still waits and the payment may succeed. Outer layers should wait **longer** than inner ones, so that the inner one can still give a clear answer.

### Answers to chapter 20

20. The shard with that firm is overloaded, and the others are fine: a hot key. Give this firm a shard of its own, or add a second value to its key, such as its department.

### Answers to chapter 21

21. The whole university shares one address, and so one limit. Count by account for people who are logged in. Give unknown addresses a higher limit, and a strict one only for sensitive pages such as login.

### Answers to chapter 22

22. "What does one hour of outage cost?" and "Are you ready to make every order slower?" No lost data means waiting for the other region with every write. The money and the delay usually change the wish.

### Answers to chapter 23

23. Ask **what** is 100 times bigger: visitors, orders or data? Calculate again. Then find the first part that breaks, and repair only that one.

## 27. Brush up

### The story in one minute

One server holds everything. It gets slow when it's nearly full, so we take a **bigger one**. It dies, and everything stops. So we separate program and database, and run **several stateless app servers** behind a **load balancer** with **health checks**, and give the balancer a partner. The database gets a **standby**. Reads grow: **read replicas**, and with them old data. The same questions repeat: a **cache**. Pictures are heavy: a **CDN**. Slow work moves behind a **queue**. The last item is taken in **one step** in the database. Slow partners get a **timeout** and an **idempotency key**. Writes outgrow one machine: **sharding**. One client takes too much: a **rate limit**.

### Numbers

- A day is about 100,000 seconds. Peak = average × a factor that you state. ([1](#1-one-server-run-the-whole-shop-on-one-machine))
- Capacity: cores ÷ processor time per request. 4 cores ÷ 25 ms = 160 per second. ([1](#1-one-server-run-the-whole-shop-on-one-machine))
- Servers: peak ÷ what one does at about 70%, plus one spare. ([2](#2-latency-and-percentiles-why-pages-get-slow), [9](#9-health-checks-no-more-requests-for-a-dead-server))
- 99.9% = 43 minutes down in 30 days, 99.99% = 4 minutes. In a row, multiply. ([4](#4-availability-the-single-point-of-failure))
- Storage: rows a day × bytes × days. Traffic: requests per second × bytes × 8 = bits per second. ([16](#16-cdn-deliver-pictures-from-near-the-customer), [20](#20-sharding-sql-and-nosql-split-data-that-outgrows-one-database))
- **Little's law:** open requests = requests per second × seconds each. ([19](#19-timeouts-retries-and-idempotency-survive-a-slow-partner))

### Definitions: load and failure

- **Latency:** time for one request. **Throughput:** finished requests per second. ([2](#2-latency-and-percentiles-why-pages-get-slow))
- **p99:** 99 of 100 requests took this long or less. **SLO:** a goal such as "99% under 300 ms". ([2](#2-latency-and-percentiles-why-pages-get-slow))
- **Vertical scaling:** a bigger machine. Removes waiting, not work. Still one machine. ([3](#3-vertical-scaling-a-bigger-server-and-its-limits))
- **Horizontal scaling:** more machines. Needs stateless servers and someone who shares the requests. ([6](#6-horizontal-scaling-several-stateless-servers))
- **Single point of failure:** a part without a copy that everything needs. Copies help only if they don't fail for the same reason. ([4](#4-availability-the-single-point-of-failure))
- **Bottleneck:** the part that can handle the fewest requests per second. ([5](#5-bottleneck-find-the-part-that-is-full))
- **Stateless:** keeps nothing about a customer between requests. ([6](#6-horizontal-scaling-several-stateless-servers))

### Definitions: the entrance

- **Reverse proxy:** receives requests for servers behind it. **Load balancer:** shares them between copies. **API gateway:** one entrance, with shared rules, for several services. ([7](#7-load-balancer-one-address-for-several-servers), [21](#21-rate-limiting-api-gateway-and-services-protect-the-entrance))
- **Layer 4:** chooses per connection. **Layer 7:** per request. ([7](#7-load-balancer-one-address-for-several-servers))
- **Round robin** shares the number, **least connections** the work, **a hash** keeps a customer on one server. ([8](#8-load-balancing-algorithms-which-server-gets-the-next-request))
- **Consistent hashing:** a new server takes only its share of the keys (about 1 in 4 for the fourth server). `hash % n` moves most of them (3 in 4). ([8](#8-load-balancing-algorithms-which-server-gets-the-next-request))
- **Health check:** would another copy do better? Found after interval × failures. **Draining:** finish running requests before stopping. **Autoscaling** is too slow for a sudden rush. ([9](#9-health-checks-no-more-requests-for-a-dead-server))
- **Failover:** the second takes over. Active and passive, or active and active, where each must carry everything. ([10](#10-load-balancer-failover-protect-the-entrance-too))
- **Token bucket:** short bursts yes, more than the refill in the long run no. The counters must be shared between servers. Status 429. ([21](#21-rate-limiting-api-gateway-and-services-protect-the-entrance))

### Definitions: data

- **Synchronous replication:** confirm after the standby has it: slower, and nothing confirmed is lost while this holds. **Asynchronous:** confirm at once: the last moments can be lost. ([11](#11-database-replication-a-standby-that-takes-over))
- **RPO:** data we may lose. **RTO:** time until we work again. A **standby** copies mistakes too, so keep **backups**. ([11](#11-database-replication-a-standby-that-takes-over))
- **Split brain:** two primaries at once. A majority decides, and the old one is locked out. ([11](#11-database-replication-a-standby-that-takes-over))
- **Read replica:** more reads, not more writes. **Replication lag:** how far it's behind. ([12](#12-read-replicas-more-reads-and-sometimes-old-data))
- **Strong consistency:** after a confirmed change, everyone sees it. **Eventual:** copies become equal when changes stop. Between them: **read your own writes**, **monotonic reads**. ([13](#13-consistency-strong-eventual-and-what-lies-between))
- **CAP:** when the network between copies is cut, refuse (C) or risk an old answer (A). ([13](#13-consistency-strong-eventual-and-what-lies-between))
- **Quorum:** write + read > copies, so every read meets the newest write. Not strong by itself. ([13](#13-consistency-strong-eventual-and-what-lies-between))
- **Race condition:** the result depends on who is faster. Look and take in one step: `... WHERE amount > 0`. ([18](#18-race-conditions-two-customers-buy-the-last-item))
- **Cache-aside:** ask the cache, then the database, then store. **TTL:** how long an entry lives. **LRU:** the longest unused leaves first. ([14](#14-cache-answer-without-asking-the-database))
- **Stampede:** an entry expires, and everybody asks the database. Let one ask. ([15](#15-cache-problems-old-prices-and-everyone-asking-at-once))
- **CDN:** a cache near the customer. A new file name per version, never personal data. ([16](#16-cdn-deliver-pictures-from-near-the-customer))
- **Partitioning:** split a table, here inside one database. **Sharding:** split rows over databases by a **shard key**: many values, even load, known in the queries. **Hot key:** one value with too much traffic. ([20](#20-sharding-sql-and-nosql-split-data-that-outgrows-one-database))
- **SQL:** many kinds of questions, and rows that change together. **NoSQL, key-value:** one known question, by key, with very many writes. ([20](#sql-or-nosql))

### Definitions: work between systems

- **Queue:** work happens later. It smooths a rush, and doesn't make work faster. **At-least-once:** a message can come twice. **Dead-letter queue:** where messages go that always fail. ([17](#17-message-queue-do-slow-work-after-the-answer))
- **Publish and subscribe:** each interested system gets its own copy. **Outbox:** save the message in the same transaction as the order. ([17](#17-message-queue-do-slow-work-after-the-answer))
- **Idempotency:** doing it twice has the effect of doing it once. **Idempotency key:** the same number with every attempt. ([19](#19-timeouts-retries-and-idempotency-survive-a-slow-partner))
- **Timeout:** we stop waiting, the other side may go on. The result is unknown. ([19](#19-timeouts-retries-and-idempotency-survive-a-slow-partner))
- **Backoff with jitter:** wait longer each time, plus randomness. **Circuit breaker:** stop calling when almost everything fails. **Bulkhead:** a limit on open calls per partner. ([19](#19-timeouts-retries-and-idempotency-survive-a-slow-partner))

### Regions and the interview

- **Zones:** data centres close together, always use several. **Second region:** backup only (hours), passive (minutes), or active (seconds, expensive, two places that write). ([22](#22-several-regions-survive-the-loss-of-a-whole-location))
- **45 minutes:** requirements, estimate, API, simple design, go deeper, summary. ([23](#in-the-interview-45-minutes))

### Easy to mix up

| These two | The difference |
| --- | --- |
| Standby and read replica | Waits to take over, or answers reads ([12](#12-read-replicas-more-reads-and-sometimes-old-data)) |
| Standby and backup | The newest state, or an older one before the mistake ([11](#11-database-replication-a-standby-that-takes-over)) |
| Replication and sharding | Every copy has all rows, or each has a part ([20](#20-sharding-sql-and-nosql-split-data-that-outgrows-one-database)) |
| Cache and replica | Some answers, for a while, or all data, a little behind ([14](#14-cache-answer-without-asking-the-database)) |
| Failed and unknown | It didn't happen, or nobody knows ([19](#19-timeouts-retries-and-idempotency-survive-a-slow-partner)) |

### What happens if ...

- **... an app server dies?** Some requests fail until the health check notices. The others must be able to carry the peak. ([9](#9-health-checks-no-more-requests-for-a-dead-server))
- **... the primary dies?** The standby takes over. With asynchronous replication, the last moments are missing. ([11](#11-database-replication-a-standby-that-takes-over))
- **... the cache dies?** The database gets all the work at once. Limit the queries, and give the cache a copy. ([15](#15-cache-problems-old-prices-and-everyone-asking-at-once))
- **... a worker crashes after its work?** The message comes again. It must do no harm. ([17](#17-message-queue-do-slow-work-after-the-answer))
- **... a partner gets slow?** Open calls pile up. Timeout, limit, and don't hold a database connection while you wait. ([19](#19-timeouts-retries-and-idempotency-survive-a-slow-partner))
- **... the interviewer asks "why?"** Choice, reason, price, and what would change it. ([23](#say-a-decision-in-four-parts))

## 28. Sources

- Load and failure: Google SRE book, [service level objectives](https://sre.google/sre-book/service-level-objectives/) and [availability table](https://sre.google/sre-book/availability-table/); [Little's law](https://en.wikipedia.org/wiki/Little%27s_law); [Stack Overflow's servers in 2016](https://nickcraver.com/blog/2016/02/17/stack-overflow-the-architecture-2016-edition/); [Amazon EC2 U7i](https://aws.amazon.com/ec2/instance-types/u7i/); [the twelve-factor app: processes](https://12factor.net/processes)
- The entrance: [nginx upstream module](https://nginx.org/en/docs/http/ngx_http_upstream_module.html); [consistent hashing](https://en.wikipedia.org/wiki/Consistent_hashing); AWS load balancers: [health checks](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/target-group-health-checks.html) and [forwarding headers](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/x-forwarded-headers.html); YARP: [health checks](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/dests-health-checks); ASP.NET Core: [rate limiting](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit)
- Data: PostgreSQL [standby servers](https://www.postgresql.org/docs/current/warm-standby.html) and [connections](https://www.postgresql.org/docs/current/runtime-config-connection.html); Werner Vogels, [Eventually Consistent](https://www.allthingsdistributed.com/2008/12/eventually_consistent.html); [Jepsen: linearizability](https://jepsen.io/consistency/models/linearizable); Eric Brewer, [CAP twelve years later](https://www.infoq.com/articles/cap-twelve-years-later-how-the-rules-have-changed/); [HybridCache](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid); [Redis eviction](https://redis.io/docs/latest/develop/reference/eviction/); [HTTP caching](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Caching); [Steam's caching incident](https://store.steampowered.com/oldnews/19852); Azure: [sharding pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/sharding)
- Work between systems: Amazon SQS, [at-least-once delivery](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/standard-queues-at-least-once-delivery.html); Stripe, [idempotent requests](https://docs.stripe.com/api/idempotent_requests) and [low-level errors](https://docs.stripe.com/error-low-level); Amazon, [timeouts, retries and backoff with jitter](https://builder.aws.com/content/3EumjoZascWd1oZiEgL8ORlv3qE/timeouts-retries-and-backoff-with-jitter)

**How the examples were run.** Each program is one C# file in the folder `examples`, run with `dotnet run file.cs` on the .NET 10 SDK on Windows. The race for the last helmet ran on SQL Server LocalDB, and the number of wrong sales can differ from run to run. The layer 4 and 7 comparison, the health checks and the payment used real servers on one computer, with [YARP](https://github.com/dotnet/yarp) 2.3.0 as the balancer. The others are calculations and simulations with fixed random seeds. The three times in chapter 5 are measurements of one PC, and yours will differ.

**What wasn't run.** No cloud, no real database replication, no Redis, CDN or message queue. The replica, the shards and the backlog are models. They show the effect, and leave out much of the mess of real systems.

**What is opinion.** The assumptions of the shop, the order of its growth, the 45-minute plan and everything marked as a recommendation. This guide was written with the help of Claude, an AI assistant.
