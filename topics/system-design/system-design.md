# System design: grow a shop from one server to millions of visitors

*Traffic grows, something is full, we change one thing, and we check if it helped*

Last updated: 25 December 2026

This guide follows one online shop. It starts on a cheap server, and when more people come, it gets slow. We find out what is full, change one thing, and look again. By the end, the shop has ten million visitors a day.

At every step we ask the same three questions, and these are what you should take into an interview: **What is full? What is the smallest change? Did it help?**

The first five chapters explain the basics in one place. After that, the shop starts to grow. You should know what a web server and a database are.

**What is real here?** The shop is invented, and so are its numbers, such as 25 ms of work for a page. Every result in a box comes from a real program that you can [open and run](examples/story.cs). A link beside a sentence leads to its source. **Recommendation** means our judgment, and good engineers may disagree.

Before many results, the guide asks you to predict them. Take a moment to do it, because a wrong guess is easy to remember. If you come back before an interview, [Brush up](#40-brush-up) takes about 15 minutes.

<!-- toc -->

- [1. System design: add only what you need](#1-system-design-add-only-what-you-need)
- [2. Capacity: what can one server do?](#2-capacity-what-can-one-server-do)
- [3. Traffic: from visitors to requests](#3-traffic-from-visitors-to-requests)
- [4. Latency: why a busy server is slow](#4-latency-why-a-busy-server-is-slow)
- [5. Diagnosis: is it a scaling problem?](#5-diagnosis-is-it-a-scaling-problem)
- [6. Shared hosting: the first cheap start](#6-shared-hosting-the-first-cheap-start)
- [7. Vertical scaling: a bigger server](#7-vertical-scaling-a-bigger-server)
- [8. Separate database: one job per machine](#8-separate-database-one-job-per-machine)
- [9. Cache server: survive a restart](#9-cache-server-survive-a-restart)
- [10. Availability: when one machine dies](#10-availability-when-one-machine-dies)
- [11. Horizontal scaling: more app servers](#11-horizontal-scaling-more-app-servers)
- [12. Reverse proxy: a helper for the servers](#12-reverse-proxy-a-helper-for-the-servers)
- [13. Load balancer: share the requests](#13-load-balancer-share-the-requests)
- [14. Balancing algorithms: who gets the next?](#14-balancing-algorithms-who-gets-the-next)
- [15. Health checks: avoid dead servers](#15-health-checks-avoid-dead-servers)
- [16. Failover: two load balancers](#16-failover-two-load-balancers)
- [17. Forward proxy: for outgoing calls](#17-forward-proxy-for-outgoing-calls)
- [18. Autoscaling: servers come and go](#18-autoscaling-servers-come-and-go)
- [19. Database standby: a second copy](#19-database-standby-a-second-copy)
- [20. CDN: when the internet line is full](#20-cdn-when-the-internet-line-is-full)
- [21. Bottleneck: when more servers don't help](#21-bottleneck-when-more-servers-dont-help)
- [22. Database full: four ways to help it](#22-database-full-four-ways-to-help-it)
- [23. Read replicas: copies that answer reads](#23-read-replicas-copies-that-answer-reads)
- [24. Consistency: who sees a change, and when?](#24-consistency-who-sees-a-change-and-when)
- [25. Product cache: don't ask twice](#25-product-cache-dont-ask-twice)
- [26. Cache problems: old data and a rush](#26-cache-problems-old-data-and-a-rush)
- [27. Hashing: find a server without a list](#27-hashing-find-a-server-without-a-list)
- [28. Consistent hashing: move only a few keys](#28-consistent-hashing-move-only-a-few-keys)
- [29. Message queue: do slow work later](#29-message-queue-do-slow-work-later)
- [30. Sharding: split the data](#30-sharding-split-the-data)
- [31. SQL or NoSQL: choose by the questions](#31-sql-or-nosql-choose-by-the-questions)
- [32. Rate limiting: stop unwanted traffic](#32-rate-limiting-stop-unwanted-traffic)
- [33. API gateway: one entrance, many services](#33-api-gateway-one-entrance-many-services)
- [34. Several regions: lose a whole location](#34-several-regions-lose-a-whole-location)
- [35. Finished design: the reason for each part](#35-finished-design-the-reason-for-each-part)
- [36. Practice: scaling problem or not?](#36-practice-scaling-problem-or-not)
  - [Case 1: slow every evening](#case-1-slow-every-evening)
  - [Case 2: slow since Tuesday](#case-2-slow-since-tuesday)
  - [Case 3: more servers, and more errors](#case-3-more-servers-and-more-errors)
  - [Case 4: nobody can log in, and all CPUs are idle](#case-4-nobody-can-log-in-and-all-cpus-are-idle)
  - [Case 5: slow every hour](#case-5-slow-every-hour)
  - [Case 6: one server is busy, three do nothing](#case-6-one-server-is-busy-three-do-nothing)
  - [Case 7: the memory grows until it crashes](#case-7-the-memory-grows-until-it-crashes)
  - [Case 8: no server is healthy, but all are running](#case-8-no-server-is-healthy-but-all-are-running)
  - [From the sign to the cause](#from-the-sign-to-the-cause)
- [37. Design interview: the 45 minutes](#37-design-interview-the-45-minutes)
- [38. Preparing for the interview](#38-preparing-for-the-interview)
  - [What separates the levels](#what-separates-the-levels)
  - [Say it in one minute](#say-it-in-one-minute)
  - [Questions to practise](#questions-to-practise)
  - [Scenarios](#scenarios)
- [39. Answers](#39-answers)
- [40. Brush up](#40-brush-up)
  - [The way of thinking](#the-way-of-thinking)
  - [The story in one minute](#the-story-in-one-minute)
  - [Numbers](#numbers)
  - [Definitions: load and failure](#definitions-load-and-failure)
  - [Definitions: the entrance](#definitions-the-entrance)
  - [Definitions: data](#definitions-data)
  - [Each part: when, and what it costs](#each-part-when-and-what-it-costs)
  - [Easy to mix up](#easy-to-mix-up)
  - [What happens if ...](#what-happens-if-)
- [41. Sources](#41-sources)

<!-- /toc -->

## 1. System design: add only what you need

Many people learn system design as a list: load balancer, cache, queue, shards. Then, in an interview, they draw all of them at once. When the interviewer asks "Why do you need the cache?", they have no good answer.

Real systems don't begin with ten machines. They begin with one, and the second one comes when the first can't do the work any more.

### The loop

At every step, we do the same four things:

```mermaid
flowchart LR
  B["What<br/>is full?"]
  B -->|"something"| C["Change<br/>one thing"]
  B -->|"nothing"| N["What do the<br/>pages wait for?"]
  N --> C
  C --> D["Solved?"]
  D -->|"no"| B
  class B,D new
  classDef new fill:#1f4e79,color:#ffffff
```

*Two questions matter most: what is full, and did the change help?*

1. **Traffic grows, or customers complain.** We write down the numbers: how many requests, and how long they take.
2. **We look for the part that is full.** Is it the processor, the memory, the disk, the network or the database? If **nothing** is full and the shop is still slow, it isn't a scaling problem. Then a bigger server won't help, and we must find out what the pages are waiting for.
3. **We change one thing.** If we change three things together, we never learn which one helped.
4. **We measure again.** If it's solved, we stop. If not, we looked at the wrong part, and we go back to step 2.

### Why not build everything at once?

Every part that you add costs money, needs updates and can fail. A shop with ten machines has more ways to break than a shop with one, so each part needs a reason.

### Remember

- Start simple. Add a part only when you can say what is full without it.
- After every change, check if it helped.
- If nothing is full, more machines don't help.

## 2. Capacity: what can one server do?

How many requests can this machine handle? You can calculate it. We do it slowly here, and every later chapter uses the result.

### What is in a server

| Part | What it does | It's full when |
| --- | --- | --- |
| **Processor** (CPU) | Calculates. It has several **cores**, and each core does one thing at a time | All cores are busy |
| **Memory** (RAM) | Keeps data for running programs. Very fast, and empty after a restart | No free space is left |
| **Disk** | Keeps files and databases. Slower, and it survives a restart | It can't read or write faster, or it has no space |
| **Network** | Sends data to other machines | The line can't carry more bytes per second |

### One core

Our shop must calculate for 25 ms to make one page. While a core makes this page, it can't make another one.

A second has 1,000 ms, so one core can make 1,000 ÷ 25 = **40 pages per second**.

Four cores work side by side. Together they make 4 × 40 = **160 pages per second**.

The number of requests that a system can finish per second is its **capacity**. The number that it really finishes is its **throughput**.

(Cloud companies sell **vCPUs**. Two vCPUs are [often only one real core](https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/instance-optimize-cpu.html). So 8 vCPUs may do the work of about 4 cores.)

### Does it work in reality?

We started a [real web server](examples/capacity.cs) that needs 25 ms of calculation for a page. We allowed it to use one, two and four cores. First one customer asked for pages, and then 64 customers at the same time.

```text
            one customer      64 customers
/calculate
  1 core(s)     25 ms a page     41 pages/s
  2 core(s)     24 ms a page     72 pages/s
  4 core(s)     26 ms a page    123 pages/s
```

- **One core made 41 pages per second.** We expected 40.
- **Two and four cores made 72 and 123**, where the calculation says 80 and 160. The program that plays the customers runs on the same computer, and real cores share memory and power. That's why we get a little less.
- **One customer waits about 25 ms in every row.** More cores make more pages at the same time, but each page takes as long as before.

### Working and waiting are different

Now we change the page. It still needs 25 ms of calculation, and then it also waits 200 ms for an answer from another system.

**Predict.** The page now takes about nine times as long. How many pages per second does one core make: 40, 20 or 4?

```text
/calculate-and-wait
  1 core(s)    237 ms a page     42 pages/s
```

Still about 40. The page takes 237 ms, but the core works for only 25 ms of them. While the page waits, the core is free and makes pages for other customers.

That's why we need two different numbers:

- **Latency** is the time that one customer waits: 237 ms, when nobody else is there.
- **Throughput** is the number of finished pages per second: 42, with 64 customers at the same time.

A page can be slow although the processor has almost nothing to do. We need this in [chapter 5](#5-diagnosis-is-it-a-scaling-problem).

### One formula for everything

Cores aren't the only thing that a request needs. It may also need a connection to the database. Suppose the program may open 10 connections, and each query holds one for 0.4 seconds. Then at most 10 ÷ 0.4 = 25 queries can finish per second. It's the same calculation:

**Capacity = number of places ÷ time that one request holds a place**

| Place | Number | Time for each request | Capacity |
| --- | --- | --- | --- |
| Cores | 4 | 0.025 s | 160 per second |
| Database connections | 10 | 0.4 s | 25 per second |
| Seats in a café | 20 | 1,800 s (half an hour) | 40 guests per hour |

This gives you **two ways** to get more capacity: more places, or less time for each request. People often buy more places when they could make each request shorter.

### Remember

- Capacity of the processor: cores ÷ processor time for one request. 4 ÷ 0.025 s = 160 per second.
- More cores give more pages at the same time. They don't make one page faster.
- Waiting makes a page slow, but it doesn't use the processor.

### Check your understanding

**Check yourself 1.** A server has 8 cores. A request needs 10 ms of processor time and waits 90 ms for the database. How many requests per second can the processor handle? [Answer](#answers-to-chapters-2-to-5)

## 3. Traffic: from visitors to requests

The boss of the shop says: "We have 100,000 visitors a day." Is that a lot? We can't say yet, because the capacity of a server is counted in requests per second. We have to convert the number first.

### Step by step

1. **Pages per day.** Each visitor opens about 20 pages. 100,000 × 20 = 2,000,000 pages a day.
2. **Pages per second.** A day has 86,400 seconds. 2,000,000 ÷ 86,400 = about 23 pages per second.
3. **At the busy time.** Almost nobody visits the shop at 4 in the morning, and most people come in the evening. The busiest time is called the **peak**. We assume that it has 5 times the average: 23.15 × 5 = about **116 pages per second**.

We always plan for the peak. Our server with 4 cores can make 160 pages per second, so it can handle 116.

### The table for our story

A small [program](examples/load.cs) does this for the whole story. In our shop, the program needs 20 ms for a page and the database needs 5 ms. Together, that's the 25 ms from the last chapter.

```text
visitors/day  pages/s  at peak  busy cores: app    db
       2,000      0.5        2              0.0   0.0
     100,000     23.1      116              2.3   0.6
     400,000     92.6      463              9.3   2.3
   2,000,000    463.0    2,315             46.3  11.6
  10,000,000  2,314.8   11,574            231.5  57.9
```

The last two columns say how many cores are busy at the peak. In the last row, ten million visitors need 231 cores for the program and 58 for the database, which is far more than our server with 4 cores has. The rest of this guide goes from the first row to the last one.

### In an interview

Round the numbers. A day has **about 100,000 seconds**. Then 2,000,000 pages are 20 per second, and at the peak 100. This is close enough to choose a design. Always say your assumptions aloud: "I assume 20 pages for each visitor, and a peak of 5 times the average."

### Check your understanding

**Check yourself 2.** A chat service has 10 million users who send 20 messages a day each. About how many messages per second is that on average, and at a peak of 5 times the average? [Answer](#answers-to-chapters-2-to-5)

## 4. Latency: why a busy server is slow

Our server can make 160 pages per second. You might expect that everything is fine up to 160. In fact, the shop gets slow **before** that.

### The problem

Think of a supermarket with four cash desks. If only a few people come, you go straight to a free desk. If the desks are busy almost all the time, you stand in a line, although the staff can handle everybody.

The reason is that people don't come evenly. Sometimes ten come together. When the desks are often free, this line disappears quickly. When the desks are nearly always busy, it doesn't disappear before the next ten come.

Cores work the same way. If all four are busy, the next request waits.

### How much slower?

This [program](examples/waiting.cs) lets visitors arrive at random moments. The server has 4 cores, and a page needs 25 ms of work on average.

**Predict.** At 135,000 visitors, the server is 98% busy, but not overloaded. How long does a page take on average: 25 ms, 50 ms or 250 ms?

```text
visitors/day   busy   average     p50     p99
      20,000   14 %     25 ms    17 ms   115 ms
      60,000   43 %     26 ms    19 ms   117 ms
     100,000   72 %     36 ms    27 ms   142 ms
     120,000   87 %     59 ms    45 ms   234 ms
     135,000   98 %    258 ms   178 ms  1187 ms
```

The work is the same in every row: 25 ms on average. Most pages need less, and about 2 of 100 need more than 100 ms.

The column **p50** shows the page in the middle: half of all pages were faster. Now compare the numbers in the column "average". At 72% busy, a page takes 36 ms. At 98%, it takes **258 ms**, and 233 of them are waiting.

Latency stays almost flat for a long time, and then it jumps.

**Recommendation:** plan for about **70%** at the peak. The free 30% keep the line short.

### Why we look at p99

In the row with 100,000 visitors, the average is 36 ms. That sounds good, but some customers still complain.

The last column, **p99**, shows why. It says 142 ms. This means that 99 of 100 pages took 142 ms or less, and one of 100 took longer.

One of 100 sounds rare. But a visitor opens 20 pages, and the chance that at least one of them is such a slow page is about 18%. Almost every fifth visitor meets one.

The average hides these people, so teams write their goal with p99, for example: "99% of all pages in less than 300 ms." Such a goal is called a **service level objective**, or [SLO](https://sre.google/sre-book/service-level-objectives/). With this goal, we can say exactly when the shop is too slow: 120,000 visitors are fine, and 135,000 aren't.

### Remember

- A server gets slow before it's full, because requests wait in a line.
- Plan for about 70% at the peak.
- Look at p99 too, because the average hides slow pages.

### Check your understanding

**Check yourself 3.** After a release, the average latency is better. But more customers complain that the shop is slow. How can both be true? [Answer](#answers-to-chapters-2-to-5)

## 5. Diagnosis: is it a scaling problem?

When a shop is slow, the first idea is often: "We need a bigger server." Sometimes that's right. Sometimes you pay twice as much, and nothing changes.

**Before you add anything, find out if something is full.**

### Two slow pages

We measured two pages on a [real web server](examples/diagnose.cs), with 40 customers at the same time:

- **Page A** calculates for some milliseconds.
- **Page B** asks the database. The query needs 400 ms. (In the test, it's only a waiting time of 400 ms.) The program may use 10 connections at the same time.

Both pages are too slow. We give the server twice as many cores.

**Predict.** Which page gets faster: A, B or both?

```text
                                 pages/s   time    CPU
page A: calculates, 2 cores           69     583 ms  95 %
page A: calculates, 4 cores          122     327 ms  96 %
page B: slow query, 2 cores           24    1637 ms   4 %
page B: slow query, 4 cores           24    1634 ms   2 %
```

Start with the last column, the CPU.

**Page A is a scaling problem.** With 2 cores, the CPU is 95% busy, so it's full. With 4 cores, the shop makes almost twice as many pages, and each takes about half the time.

**Page B isn't.** The CPU is only 4% busy. With 4 cores, we get the same 24 pages per second and the same 1.6 seconds. We would pay for a bigger server, and **nothing would change**.

### What was wrong with page B?

Use the formula from chapter 2: 10 connections ÷ 0.4 seconds = 25 pages per second. We measured 24. All 10 connections were in use, while the processor had almost nothing to do. The 40 customers waited for a free connection, and then for the query.

The real problem is the slow query. In our test, we made it ten times faster, 40 ms instead of 400 ms:

```text
page B: fast query, 2 cores          202     198 ms   8 %
```

The **small** server now makes eight times as many pages. How to make a query fast, for example with an index, is a topic of its own. Here it's enough to know when to look there: **the processor is idle, and the pages are slow.**

### The rule

| What you see | What it means | What to do |
| --- | --- | --- |
| CPU is full | The program has too much to calculate | More cores, more servers, or less work for each page |
| Memory is full | The machine keeps too much, or something is never cleaned up | More memory, move something away, or find what the program never cleans up |
| The network is full | Too many bytes | Smaller answers, or send files from somewhere else |
| The disk is full or slow | Too much is read or written | More memory for the database, or a faster disk |
| **Nothing is full, and pages are slow** | The pages **wait** for something | **Don't scale.** Find out what they wait for |

### Where does the time go?

If nothing is full, take one slow page and write down where its time goes. It can look like this:

```text
page "my orders": 1,640 ms
     5 ms   our program calculates
 1,230 ms   waits for a free database connection
   400 ms   waits for the query
     5 ms   sends the answer
```

*An invented example, with the numbers of page B.*

Now the reason is easy to see. Typical reasons for waiting are:

- **A slow query** in the database.
- **Too few connections,** as here.
- **Another system** that is slow, such as the payment company.
- **A lock:** many requests want to change the same thing, and only one may do it at a time.
- **Many small questions:** a page asks the database 100 times instead of once.

### More traffic, or the same traffic?

Also ask: **did the traffic grow?**

- If the shop got slow while the traffic grew, it's often a scaling problem.
- If it got slow yesterday at 3 o'clock, with the same traffic as always, something else changed. It can be a new release, a new query, more rows in a table or a slow partner. Look for this change first, because scaling only hides it.

### Remember

- First find out what is full. Then decide.
- CPU full: scaling helps. CPU idle and slow pages: find the waiting.
- If the traffic is normal, look for what changed.

### Check your understanding

**Check yourself 4.** A page needs 900 ms. The CPU of the app server is 6% busy, and the CPU of the database is 97% busy. A colleague wants two more app servers. What do you say? [Answer](#answers-to-chapters-2-to-5)

## 6. Shared hosting: the first cheap start

Now the shop opens. From here on, each chapter begins with a short box that shows the traffic, the machines and what we see.

> **Traffic:** 2,000 visitors a day, about 2 pages per second at the peak.\
> **Machines:** none of our own yet.\
> **What we see:** nobody knows if the shop will work.

### The first choice

We want to spend as little as possible, so we rent **shared hosting**: one server of a hosting company, with the websites of many customers on it. We upload our program, and the company does the rest.

That's enough for 2 pages per second. It costs little, and we don't need to look after a server.

### Then it gets slow, at strange times

> **Traffic:** 20,000 visitors a day, 23 pages per second at the peak.\
> **What we see:** some pages need 3 seconds. But it isn't always at our busy time.

What is full? On shared hosting, we often can't even see it. The reason may not be our shop at all: another website on the same server has a busy day and uses the processor. This is called a **noisy neighbour**.

### What we change

We rent a server for ourselves, with 4 cores. Everything of the shop runs on it:

```mermaid
flowchart LR
  U["customers"] --> S
  subgraph S["our server, 4 cores"]
    direction LR
    A["shop program"] --> D[("database")]
    A --> F["pictures"]
  end
```

*One machine for everything.*

### Is it solved?

Yes. We need 23 pages per second, and this server can make 160, so it's 14% busy. No neighbour can disturb us, and we can see all the numbers of our machine.

In return, **we** must now update the server and make backups.

### Why everything on one machine?

It's simple. The program and the database talk without a network, and if something is wrong, there is only one place to look. One person can run it. For a small shop, this is the right design.

### Check your understanding

**Check yourself 5.** A friend starts a shop and wants a load balancer, three servers and a cache from the first day, "to be ready". What do you answer? [Answer](#answers-to-chapters-6-to-11)

## 7. Vertical scaling: a bigger server

> **Traffic:** 135,000 visitors a day, 156 pages per second at the peak.\
> **Machines:** 1 server with 4 cores.\
> **What we see:** in the evening, a page takes 258 ms on average, and p99 is 1.2 seconds.

A newspaper wrote about us, and the shop grew.

### What is full?

We look at the server in the evening. **The CPU is 98% busy.** Memory, disk and network are fine.

A calculation confirms it: 156 pages per second × 25 ms = 3.9 cores, and we have 4. The processor is full because of the traffic, so this is a scaling problem.

### What we change

We take the smallest change that helps: a bigger machine, with more cores and more memory, for the same program. This is called **vertical scaling**, or **scaling up**.

One night we move the shop to a machine with 16 cores.

### Is it solved?

**Predict.** The machine has four times as many cores. Does a page now need a quarter of the time?

This is our [calculation](examples/vertical.cs) for different machines, with the same traffic:

```text
 4 cores: 98 % busy, average 258 ms, p99 1187 ms
 8 cores: 49 % busy, average  25 ms, p99  116 ms
16 cores: 24 % busy, average  25 ms, p99  115 ms
32 cores: 12 % busy, average  25 ms, p99  115 ms
```

It's solved. The average fell from 258 ms to 25 ms, and p99 from 1,187 ms to 115 ms.

But the lines for 8, 16 and 32 cores are almost the same. With 8 cores, nobody waits any more, and only the work remains: 25 ms on average, and more than 100 ms for a few heavy pages. **A bigger machine takes away the waiting, but not the work.** To get below 25 ms, we must change the program.

8 cores would be enough today. We take 16, because we want to grow. The machine is now 24% busy.

### And if it isn't solved?

If the pages are as slow as before on the bigger machine, the processor wasn't the problem. Then an even bigger machine probably won't help either. Go back to [chapter 5](#5-diagnosis-is-it-a-scaling-problem) and find out what the pages wait for.

### How far can we go?

Quite far. One cloud machine can have [1,920 virtual processors](https://aws.amazon.com/ec2/instance-types/u7i/) today. In 2016, Stack Overflow answered [209 million requests a day](https://nickcraver.com/blog/2016/02/17/stack-overflow-the-architecture-2016-edition/) with only nine main web servers and four database servers. **Recommendation:** stay with one machine as long as you can accept that it may fail.

But there are limits:

- **The price.** Very large machines are expensive, and you pay for them at 4 in the morning too.
- **Changing it needs a break.** To move to a bigger machine, we stop the shop for some minutes.
- **It's still one machine.** If it breaks, the shop is gone. We will meet this problem in [chapter 10](#10-availability-when-one-machine-dies).

### Remember

- Vertical scaling means a bigger machine. The program doesn't change.
- It helps only when the machine is full.
- It removes the waiting, but not the work.

### Check your understanding

**Check yourself 6.** A page needs one database query of 400 ms. The server is 20% busy. Your colleague wants a machine with twice the cores. What do you say? [Answer](#answers-to-chapters-6-to-11)

## 8. Separate database: one job per machine

> **Traffic:** 200,000 visitors a day, 231 pages per second at the peak.\
> **Machines:** 1 server with 16 cores.\
> **What we see:** pages get slower every week. But the CPU is only 36% busy.

### What is full?

This time, the CPU has free time. We look at the other parts:

| Part | Busy |
| --- | --- |
| CPU | 36% |
| **Memory** | **97%** |
| **Disk** | **almost always reading** |
| Network | 20% |

*The numbers for memory, disk and network are invented for the story.*

Full memory alone isn't a problem. A database uses all the memory that it may use. The sign is both together: the memory is full, **and** the disk is always reading.

A database keeps the data that it uses often in memory, because the disk is much slower. The shop has more products and orders now, so the database needs more memory. Our program runs on the same machine and needs memory too. What the program takes, the database can't use, and it must read from the disk again and again.

This also explains why the CPU isn't busy: the pages **wait** for the disk.

### What we change

We could buy more memory. That's a good first step, and often enough. But the two would still disturb each other: when the program uses too much memory or CPU, the database gets slow too. We give each of them a machine:

```mermaid
flowchart LR
  U["customers"] --> A["app server, 8 cores"]
  A --> D[("database, 16 cores")]
  class A new
  classDef new fill:#1f4e79,color:#ffffff
```

*The new part is dark in every picture.*

The database keeps the big machine, with all the memory. The program moves to a new machine with 8 cores. A machine that runs our program is called an **app server**.

### Is it solved?

```text
     200,000      231   1 server with 16 cores              36 %
     200,000      231   1 app server (8), database (16)     app 58 %, database 7 %
```

*Visitors a day, pages per second, the machines, and how busy they are at the peak.*

Yes. The database has all the memory for itself and reads from the disk much less. The app server is 58% busy, and the database 7%.

There is another advantage: **we can see and change each part alone.** From now on, we can say if the app server is full, or the database.

### What it costs

The program now has to ask the database over a network. How much slower is that? We [measured](examples/measure.cs) it on a Windows computer:

```text
look up a value in memory                    0.045 us
write 4 KB to disk                        2133.363 us
message there and back, same computer       48.654 us
```

*One us is a millionth of a second.*

Even a message to the **same** computer takes about a thousand times longer than a look into memory. Between two machines, it's more, often about half a millisecond.

For one query, you don't notice it. But a page that asks 100 small questions, one after another, waits 100 × 0.5 = 50 ms only for the trips over the network. After this step, a page should ask **few** questions.

### Remember

- If the program and the database disturb each other on one machine, separate them.
- After that, you can find out which one is full, and scale only that one.
- Each question to the database now costs a trip over the network.

### Check your understanding

**Check yourself 7.** After the separation, one page became slower: from 60 ms to 180 ms. Both machines are almost idle. What do you look for? [Answer](#answers-to-chapters-6-to-11)

## 9. Cache server: survive a restart

> **Traffic:** still 200,000 visitors a day.\
> **Machines:** 1 app server with 8 cores, 1 database with 16 cores.\
> **What we see:** nothing is full. But after every new version of the shop, customers complain.

This problem has nothing to do with load. It's about **where we keep things**.

### The problem

The app server keeps two things in its memory:

- **Who is logged in, and what is in the cart.** This is called the **session** of a customer.
- **Answers that we need all the time,** such as the menu, so that we don't ask the database for them on every page. A place that keeps such answers is called a **cache**.

Memory is fast, so this was a good idea. But it's empty after a restart, and we restart the app server for every new version.

**Predict.** Anna is logged in. We restart the app server. What does she see on her next click?

We did it with a [real ASP.NET Core application](examples/restart.cs):

```text
-- sessions and cache in the memory of the app server
before the restart:   Anna, price from the cache
after the restart:    please log in, price from the database
```

Anna is logged out, and her cart is gone. The cache is empty too, so all pages ask the database at the same moment.

### What we change

We move both things out of the app server, to a **cache server**. This is a machine that keeps data in memory and answers very fast. A well-known program for it is Redis.

```mermaid
flowchart LR
  U["customers"] --> A["app server"]
  A --> C["cache server:<br/>sessions, menu"]
  A --> D[("database")]
  class C new
  classDef new fill:#1f4e79,color:#ffffff
```

*Three machines, and each has one job.*

### Is it solved?

```text
-- sessions and cache on a server of their own
before the restart:   Anna, price from the cache
after the restart:    Anna, price from the cache
```

*In this test, the cache server is a store that stays alive while the app restarts. It isn't a second machine.*

Yes. The app server restarts, and Anna doesn't notice it.

An app server that keeps nothing important about a customer is called **stateless**. "State" means everything that must be remembered. A stateless server can be stopped, replaced or copied at any time. We'll need this in [chapter 11](#11-horizontal-scaling-more-app-servers), when we add a second one.

### And if the cache server restarts?

The cache server also keeps things in memory, so it has the same problem. For each kind of data, ask: **can we get it back?**

- **The menu:** yes. The database has it. We lose only a little time.
- **Sessions and carts:** no, so they need more care. The cache server can save its memory to the disk from time to time, or have a second copy on another machine. Or we store carts in the database, because losing a cart loses money.

**A cache may lose its data at any time. Never keep the only copy of something important in it.**

### Remember

- What lives in the memory of the app server is gone after a restart.
- Move sessions and the cache to a place that all app servers can reach.
- A stateless server can be replaced at any time.

### Check your understanding

**Check yourself 8.** Customers upload a photo of their bicycle, and the app server saves it on its own disk. Why will this be a problem soon? [Answer](#answers-to-chapters-6-to-11)

## 10. Availability: when one machine dies

> **Traffic:** 300,000 visitors a day, 347 pages per second at the peak.\
> **Machines:** 1 app server, 1 cache server, 1 database.\
> **What we see:** on Saturday evening, nothing at all. The shop is gone.

The power supply of the app server is broken. A new machine is ready after four hours, and until then we sell nothing.

The load wasn't the reason. The server was 87% busy, but a power supply can also break at 5%.

### The name of the problem

A part that has no second copy, and without which nothing works, is a **single point of failure**. Our shop has three of them: the app server, the cache server and the database.

The share of time in which a system works is its **availability**. People often talk about ["nines"](https://sre.google/sre-book/availability-table/):

| Availability | Not working in 30 days |
| --- | --- |
| 99% (two nines) | 7 hours |
| 99.9% (three nines) | 43 minutes |
| 99.99% (four nines) | 4 minutes |

### A second machine

**Predict.** A server works 99% of the time. We put a second one beside it, and one of them is enough. Is the availability now 99.5% or 99.99%?

A small [program](examples/availability.cs) calculates it:

```text
one server                     99.00 %  down  432 minutes a month
two servers, one is enough     99.99 %  down    4 minutes a month
```

**99.99%.** The shop is down only if **both** are down at the same time. That's 1% of 1%, which is 0.01%. One more machine turns 7 hours a month into 4 minutes.

### Parts in a row

A page needs the app server **and** the database. If one of them fails, the page fails:

```text
server, then database          98.90 %  down  475 minutes a month
two servers, then database     99.89 %  down   48 minutes a month
```

With parts in a row, the result is **worse** than each part alone. The first line has 98.9%, although the server has 99% and the database 99.9%.

Every part that a page needs makes the shop a little less available. This is one more reason to add only what you need.

### What do the two copies share?

The calculation is only right if the two servers fail **independently**. In practice, they often share something. If we install a bad version on both, both fail together:

```text
two servers, bad release 0.2%  99.79 %  down   91 minutes a month
```

A bad version that stops the shop for only 0.2% of the time turns 4 minutes into 91. So for every pair, ask: **what do they share?** It can be the version of the program, the power, the building or the database.

### Remember

- A single point of failure is a part without a second copy.
- Two copies side by side: much better. Two parts in a row: worse than each alone.
- Two copies help only if they don't fail for the same reason.

### Check your understanding

**Check yourself 9.** A page needs five services, one after another. Each works 99.9% of the time. What is the availability of the page? [Answer](#answers-to-chapters-6-to-11)

## 11. Horizontal scaling: more app servers

> **Traffic:** 300,000 visitors a day, 347 pages per second at the peak.\
> **Machines:** 1 app server with 8 cores, 1 cache server, 1 database with 16 cores.\
> **What we see:** the app server is 87% busy, and it's a single point of failure.

We have two reasons to change something: the app server is nearly full, and we don't want to lose it again.

### Two options

- **Scale up:** a machine with 16 cores. This solves the load. It doesn't solve the failure, because it's still one machine.
- **Add a second app server** with 8 cores. This solves both.

More machines instead of a bigger one: this is **horizontal scaling**, or **scaling out**.

```mermaid
flowchart LR
  U["customers"] -.->|"which one?"| A["app server A"]
  U -.-> B["app server B"]
  A --> C["cache server"]
  B --> C
  A --> D[("database")]
  B --> D
  class B new
  classDef new fill:#1f4e79,color:#ffffff
```

*Both servers run the same program, and use the same cache server and the same database.*

### Is it solved?

```text
     300,000      347   1 app server (8), database (16)     app 87 %, database 11 %
     300,000      347   2 app servers (8), database (16)    app 43 %, database 11 %
```

The load is solved: each app server is 43% busy.

### Why this was so easy

In [chapter 9](#9-cache-server-survive-a-restart), we moved the sessions out of the memory of the app server. Now it doesn't matter which server answers. Anna's first click can go to A, and the second to B. Both ask the cache server, and both know her.

If the sessions were still inside, A would know her and B would not. She would be logged in and logged out from click to click. That's why the order is important: **first make the servers stateless, then copy them.**

Other things also work only with one server:

- **Files on the disk of the app server.** Put them into **object storage**, a service that keeps files, such as Amazon S3.
- **Jobs that run every night.** With two servers, they run twice, and every customer gets two mails.
- **The keys for cookies.** ASP.NET Core encrypts the cookie of a login. By default, every server [has its own keys](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/web-farm), so B can't read a cookie from A. All app servers must share the same keys.

### Up or out?

| | Up (bigger) | Out (more) |
| --- | --- | --- |
| Change in the program | None | It must be stateless |
| One machine dies | Everything stops | The others go on |
| Limit | The largest machine | Far away, until something behind it is full |
| New question | None | Who shares the requests? |

**Recommendation:** go up while it's cheap and a short break is acceptable. Go out when you can't accept a failure, or when one machine isn't enough.

The last line of the table is our next problem. A and B have different addresses, and the customers know only one.

### Remember

- Horizontal scaling means more machines with the same program.
- It needs stateless servers.
- It gives capacity **and** protection against a failure.

### Check your understanding

**Check yourself 10.** Every night at 2, a job inside the shop program sends the mail "your order was shipped". What happens after we add the second server, and what can we do? [Answer](#answers-to-chapters-6-to-11)

## 12. Reverse proxy: a helper for the servers

> **Traffic:** 300,000 visitors a day.\
> **Machines:** 2 app servers, 1 cache server, 1 database.\
> **What we see:** two app servers with two addresses. Customers connect to them directly.

Before we share the requests between A and B, we look at the work of one app server. A lot of it can be done by another machine.

### The problem

The app server should make pages, but it also has other work:

- **Encryption.** It must encrypt every answer.
- **Slow phones.** It makes a page in some milliseconds. A phone on a train needs 5 seconds to receive it. For these 5 seconds, the app server must keep the connection open and the rest of the page in memory.
- **Pictures.** It sends the same logo a hundred thousand times.
- **Attackers.** Everybody on the internet can connect directly to the machine that runs our program.

### The solution

We put a machine in front of the app servers. Customers connect to this machine, and never to an app server:

```mermaid
flowchart LR
  A["Anna"] --> P["reverse proxy"]
  B["Ben"] --> P
  subgraph O["our data centre"]
    P --> S["app servers"]
    P --> F["pictures"]
  end
  class P new
  classDef new fill:#1f4e79,color:#ffffff
```

*The proxy is the only machine that customers can reach.*

A **proxy** is somebody who acts for somebody else. This one receives the requests for the **servers**. It's called a **reverse proxy**, because there is also a proxy for the other direction, which acts for the users. We meet that one in [chapter 17](#17-forward-proxy-for-outgoing-calls).

### What happens, step by step

1. Anna opens `shop.example`. The browser asks **DNS**, the address book of the internet, for the address. It gets the address of the reverse proxy.
2. Her browser connects to the proxy, and the two agree on the encryption.
3. The proxy decrypts the request and reads it. Is it for a picture? Then the proxy answers by itself, and we are done.
4. Is it for a page? Then the proxy sends a request to an app server, over a **second connection**. It adds Anna's address, because the app server can't see it any more.
5. The app server makes the page and gives it to the proxy. This is quick, because both machines stand in the same data centre. The app server is now free.
6. The proxy sends the page to Anna, as slowly as her phone needs it.

In steps 5 and 6, the phone is still slow. But now the proxy waits for it, and the app server can already make the next page. nginx, a very common reverse proxy, [does this by default](https://nginx.org/en/docs/http/ngx_http_proxy_module.html#proxy_buffering). It's called **buffering**.

### Who does our server see?

We wrote a small reverse proxy. The app server answers with the name of the machine that connected to it.

**Predict.** Anna opens the shop through the reverse proxy. Who connects to our app server: Anna or the proxy?

```text
-- with a reverse proxy
Anna opens shop.example:   visitor is the reverse proxy, X-Forwarded-For says Anna
```

The app server sees only the proxy, and this can cause trouble. Suppose the shop blocks an address after ten wrong passwords. Now all customers seem to have the same address, and soon everybody is blocked.

The real address of Anna is in a header, a line of extra information that travels with the request. The proxy added it. Its usual name is `X-Forwarded-For`. But anybody can send a header with this name and write a false address into it. That's why our proxy must delete what the visitor wrote, and set the header itself. And the app server must accept requests only from the proxy.

### What a reverse proxy can do

| Job | How it helps |
| --- | --- |
| Encryption | The certificates are in one place. This is called **TLS termination** |
| Buffering | The proxy waits for slow phones |
| Pictures and other files | The app server isn't asked at all |
| Caching | A page that is the same for everybody is made once |
| Compression | Smaller answers, without work for the app server |
| Protection | The app servers have no public address |
| Several app servers | The proxy chooses one of them for each request |

The last job solves our problem with the two addresses. It has a name of its own, and the next chapter is about it.

### What it costs

Each request makes one more stop. Inside a data centre, that's usually about a millisecond or less. The proxy is also a new single point of failure, which we solve in [chapter 16](#16-failover-two-load-balancers).

### Remember

- A reverse proxy stands in front of servers. Clients see the proxy instead of the servers.
- It takes over work that every web server has, such as encryption.
- The app server sees the proxy's address. The real one is in a header.

### Check your understanding

**Check yourself 11.** The connection from the customer to the proxy is encrypted. The connection from the proxy to the app server isn't. Is that acceptable? [Answer](#answers-to-chapters-12-to-20)

## 13. Load balancer: share the requests

> **Traffic:** 300,000 visitors a day.\
> **Machines:** 1 reverse proxy, 2 app servers, 1 cache server, 1 database.\
> **What we see:** the customers know one address again. But who decides if a request goes to A or to B?

### The solution

A **load balancer** shares requests between several copies of a server. For web requests, it's a reverse proxy with this special job. The same programs can do it: nginx, HAProxy, Envoy, or the load balancer of a cloud company.

```mermaid
flowchart LR
  U["customers"] --> L["load balancer"]
  L --> A["app server A"]
  L --> B["app server B"]
  A --> D[("database")]
  B --> D
  class L new
  classDef new fill:#1f4e79,color:#ffffff
```

*Customers know one address. Behind it, servers can come and go. The cache server isn't drawn.*

Now we can add an app server C tomorrow. We tell the load balancer, and nobody else needs to know.

### Two kinds: layer 4 and layer 7

A browser opens a **connection**, and then sends many **requests** over it. So a load balancer can decide at two moments:

- **Once for each connection.** It doesn't look inside. It copies the bytes to the server that it chose. This is a **layer 4** load balancer.
- **For every request.** It reads the request and chooses a server each time. This is a **layer 7** load balancer.

The numbers come from a model that divides the network into layers. Layer 4 is about connections (TCP), and layer 7 is about the application (HTTP).

**Predict.** One client keeps its connection open and sends six requests. There are two servers. Who answers?

We ran [both kinds](examples/layers.cs) in front of two real servers:

```text
layer 4, one client:   A A A A A A
layer 7, one client:   B A B A B A
layer 4, new client:   B B B B B B
```

With layer 4, one client stays with one server for as long as its connection lives. With layer 7, the requests go to B and A in turn.

| | Layer 4 | Layer 7 |
| --- | --- | --- |
| Decides | For each connection | For each request |
| Can read the request | No | Yes: path, headers, cookies |
| Example | Any program that uses TCP, such as a database | `/images` to one group of servers, `/checkout` to another |
| Speed | Very fast, little work | More work, because it must read and decrypt |
| Trap | A few clients with long connections overload one server | It must have the certificate |

**Recommendation:** layer 7 for a web shop.

### Remember

- A load balancer gives many servers one address, and shares the requests.
- Layer 4 chooses for each connection, and layer 7 for each request.

### Check your understanding

**Check yourself 12.** Two services of our shop talk to each other over one connection that stays open all day. A layer 4 load balancer stands between them. There are four servers behind it, and only one is busy. Why? [Answer](#answers-to-chapters-12-to-20)

## 14. Balancing algorithms: who gets the next?

> **Traffic:** 300,000 visitors a day.\
> **Machines:** 1 load balancer, 2 app servers, 1 cache server, 1 database.\
> **What we see:** both servers get the same number of requests. But A is sometimes much slower than B.

### The problem

The simplest rule is to take turns: A, B, A, B. This is called **round robin**. Each server gets the same number of requests.

But some requests need much more time than others. A product page takes 10 ms, and a search takes 200 ms. Suppose A got three searches in a row. It's still busy with them, and round robin sends it the next request anyway, because it's A's turn.

### A better rule

The load balancer knows how many requests each server is still working on. So it can send the next one to the server with the **fewest open requests**. This rule is called **least connections**.

There is a third idea: choose two servers at random, and take the one with fewer open requests. It's called **power of two choices**, or best of two.

**Predict.** We have three servers, and 5 of 100 requests are slow. The servers and the requests stay the same. How much does a better rule help?

This is a [simulation](examples/algorithms.cs). To make the difference easy to see, a server works on one request at a time:

```text
random               average  145 ms   p99  789 ms
round robin          average  128 ms   p99  692 ms
least connections    average   53 ms   p99  383 ms
best of two random   average   63 ms   p99  410 ms
```

With least connections instead of round robin, the average falls from 128 ms to 53 ms, on the same servers. Round robin shares the **number** of requests, and least connections shares the **work**.

### Which rule, and when?

| Rule | Good for | Watch out |
| --- | --- | --- |
| **Round robin** | Requests that all take about the same time | Slow requests can meet on one server |
| **Weighted round robin** | Servers of different size: the big one gets more turns | Somebody must keep the weights correct |
| **Least connections** | Requests of very different length | A new server has no requests, so it gets all new ones at once |
| **Best of two** | Several load balancers side by side | A little worse than least connections |
| **Hash** | The same customer should always reach the same server | See [chapter 27](#27-hashing-find-a-server-without-a-list) |

**Recommendation:** least connections for a shop like ours.

### Sticky sessions

Some load balancers can send a customer always to the same server, for example with a cookie, a small text that the browser sends with every request. This is called a **sticky session**. Teams use it when the sessions are in the memory of the app server.

It works, but if the server dies, its customers are logged out. One server can also get many more customers than another. We moved the sessions out in chapter 9, so we don't need it.

### Remember

- Round robin shares the number of requests, and least connections shares the work.
- Sticky sessions hide the problem that the servers aren't stateless.

### Check your understanding

**Check yourself 13.** The load balancer uses least connections. A new server starts, and it's still loading its data. What happens in its first seconds? [Answer](#answers-to-chapters-12-to-20)

## 15. Health checks: avoid dead servers

> **Traffic:** 400,000 visitors a day, 463 pages per second at the peak.\
> **Machines:** 1 load balancer, 2 app servers, 1 cache server, 1 database.\
> **What we see:** app server B has just stopped. Half of all pages are errors.

We have a second server, so that one can fail. Then why do customers see errors? Because nobody told the load balancer. We tried it with two [real servers](examples/health.cs) and a real load balancer, and stopped B. The number 502 is the error "I couldn't reach the server behind me".

**Predict.** We wait four seconds. Has the load balancer learned that B is gone?

```text
-- no checks
both up:           B A B A B A
B has just died:   502 A 502 A 502 A
4 seconds later:   502 A 502 A 502 A
```

No. It still sends every second request to B, and this wouldn't stop by itself. (We switched all checks off in our load balancer. Some notice more by themselves: nginx [avoids a server for a while](https://nginx.org/en/docs/http/load_balancing.html) after a failed request.)

### The solution

The load balancer must **ask**. Every few seconds, it calls an address such as `/health` on every server. This is a **health check**. If a server fails several checks in a row, it gets no more requests. When it answers again, it comes back.

```text
-- health check every second
both up:           A B A B A B
B has just died:   A 502 A 502 A A
4 seconds later:   A A A A A A
```

A few requests still fail, until the load balancer has seen enough failed checks. This takes about **the time between two checks × the number of failures**. With a check every 5 seconds and 2 failures, that's about 10 seconds.

### Is it solved? Count again

B is out, and A gets all 463 pages per second. It can make only 400, because it has 8 cores and needs 20 ms for a page. At **116% busy**, it gets slower and slower, and then it fails too.

Two servers were enough for the **load**, but not for the load **and** a failure. The rule is:

**Servers = peak ÷ (capacity of one server × 0.7), rounded up, plus one.**

The 0.7 comes from [chapter 4](#4-latency-why-a-busy-server-is-slow): we plan for 70% busy. For us, that's 463 ÷ (400 × 0.7) = 1.7. So we need two, plus one is three. Now one may die, and the other two are 58% busy each.

### What should the health check test?

It seems good to test everything, also the database. But suppose the database is slow for one minute. Then **all** app servers fail the check at the same moment, and the load balancer has no server left. The whole shop is gone, also the pages that don't need the database.

We [tried it](examples/deep.cs). Here, the database is down. The number 200 means "OK", 500 means "the app server had an error", and 503 means "the load balancer has no server left":

| The health check | Product pages | Orders |
| --- | --- | --- |
| tests the database too | 503 | 503 |
| tests only the app server | 200 | 500 |

**Test only the server itself**, and leave out what all servers share, such as the database. (Many load balancers protect you a little: if no server is healthy, they [use all of them](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/target-group-health-checks.html). We switched this off for the test.)

### New versions without a break

With a load balancer, we can also install a new version at noon. We take one server out of the load balancer, let it finish its open requests, update it, and put it back when it's healthy. Then we do the next one. This is a **rolling update**, and letting the open requests finish is called **draining**.

### Remember

- A second server protects you only if the load balancer notices that the first one is gone.
- Plan for the peak plus one failed server.
- Test only the server itself. Leave out what all servers share.

### Check your understanding

**Check yourself 14.** The load balancer checks every 10 seconds and needs 3 failures. How long can a dead server still get requests? [Answer](#answers-to-chapters-12-to-20)

## 16. Failover: two load balancers

> **Traffic:** 400,000 visitors a day.\
> **Machines:** 1 load balancer, 3 app servers, 1 cache server, 1 database.\
> **What we see:** an app server can die now. But if the load balancer dies, three healthy servers wait for requests that never come.

We solved one single point of failure, and made a new one.

### The problem with a second one

We need a second load balancer. But who sends the customers to the right one? A third load balancer in front of the two would have the same problem again.

### The solution: one address for two machines

The two load balancers share **one address**. Only one of them uses it:

```mermaid
flowchart LR
  U["customers"] --> V(("one address"))
  V --> L1["load balancer 1: active"]
  V -.-> L2["load balancer 2: waits"]
  L1 --> S["app servers"]
  L2 -.-> S
  class L2,V new
  classDef new fill:#1f4e79,color:#ffffff
```

*Load balancer 2 takes the address when load balancer 1 stops.*

1. Load balancer 1 has the address, and does all the work.
2. Every second, it sends a short message to load balancer 2: "I'm alive." This is called a **heartbeat**.
3. Load balancer 1 dies. The messages stop.
4. After a few missing messages, load balancer 2 takes the address.
5. The customers don't change anything. They still use the same address.

The change from the broken one to the waiting one is called a **failover**.

### Active and passive, or active and active

- **Active and passive.** One works, and the other waits. This is simple. But you pay for a machine that does nothing.
- **Active and active.** Both work, and each gets a part of the customers. No machine is idle. But each one must be able to do **all** the work alone. If both are 70% busy and one dies, the other gets 140%.

### Can't DNS do it?

DNS turns `shop.example` into an address. It can give two addresses, so it can share customers between two active load balancers. But it's slow to react. Browsers and other machines remember an answer for some time. This time is called the **TTL**, time to live. If an address dies, some customers still use it for minutes. DNS is good for sharing, but too slow for a quick failover.

**Recommendation:** in a cloud, use the load balancer that the cloud company offers. It consists of many machines, and the company takes care of the failover.

### The cache server too

The cache server is a single point of failure too, and it holds the sessions and carts. It gets a second copy, which takes over in the same way.

### Remember

- Every part needs a second copy, also the load balancer and the cache server.
- Failover: the second machine takes over the address.
- With active and active, each one must be able to carry everything.

### Check your understanding

**Check yourself 15.** You move the shop to a new load balancer and change the address in DNS. An hour later, some customers still arrive at the old one. Why, and how do you plan such a move? [Answer](#answers-to-chapters-12-to-20)

## 17. Forward proxy: for outgoing calls

> **Traffic:** 400,000 visitors a day.\
> **Machines:** 2 load balancers, 3 app servers, 2 cache servers (one waits), 1 database.\
> **What we see:** since we added the third app server, one of three payments fails.

Our shop calls a payment company. For security, this company accepts calls only from addresses that it knows. It knows A and B, but not C.

We could tell them the address of C. But next month we add D, and then E, and each time we must ask the payment company and wait.

### The solution

All app servers send their outgoing calls through **one machine**. The payment company sees only this machine:

```mermaid
flowchart LR
  A["app server A"] --> P["forward proxy"]
  B["app server B"] --> P
  C["app server C"] --> P
  P --> X["payment company"]
  P -.->|"blocked"| Y["any other address"]
  class P new
  classDef new fill:#1f4e79,color:#ffffff
```

*Many servers inside, and one address outside.*

This machine acts for those who **ask**. It takes their requests and forwards them to the outside, so it's called a **forward proxy**.

The proxy can also have a list: our servers may call the payment company, the mail service and the parcel service, and nobody else. If an attacker breaks into an app server, it's much harder to send our customer data away.

Like every new part, this machine needs a second copy.

### You know it from the office

Companies use the same thing for people. Every office computer gets the setting "Don't connect to websites yourself. Ask this machine." Then the company can block dangerous sites in one place.

What happens when Anna reads the news in the office?

1. Her browser doesn't connect to `news.example`. It connects to the proxy and says: "Please get `news.example` for me."
2. The proxy looks at its rules. Is this site allowed? If not, it answers "403 Forbidden".
3. If yes, the proxy opens **its own** connection to the website and asks for the page.
4. The website answers the proxy, and the proxy answers Anna.

**Predict.** Anna and Ben both read the news through the proxy. Which visitors does the website see?

We [ran it](examples/proxies.cs) with a small forward proxy:

```text
-- without a proxy
Anna reads news.example:   visitor is Anna
-- with a forward proxy
Anna reads news.example:   visitor is the office proxy
Ben reads news.example:    visitor is the office proxy
Ben opens games.example:   403 Forbidden
```

It sees the office proxy both times, and can't know if Anna or Ben is behind it.

### What about HTTPS?

Today, almost every connection is encrypted. So the browser first sends a special request to the proxy: `CONNECT news.example:443`. The proxy opens a connection to that site. From then on, it only copies the encrypted bytes. This is called a [**tunnel**](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Proxy_servers_and_tunneling).

The proxy still knows **which site** is opened, and can block it. But it can't read the page.

### Forward or reverse?

People mix them up, because both stand in the middle and both make two connections. **Ask who set it up.**

| | Forward proxy | Reverse proxy |
| --- | --- | --- |
| Set up by | The side that asks | The side that answers |
| Acts for | Users, or our servers when they call out | Our servers |
| Hides | Who asks | Which server answers |
| Who knows about it | The one who asks must be told to use it | The one who asks doesn't notice it |
| Leads to | Any address that is allowed | Only our own servers |
| Typical use | One known address, blocking | Encryption, caching, load balancing |
| Software | Squid | nginx, HAProxy, Envoy |

One request can go through both. Anna opens our shop from her office. The forward proxy of her company sends the request out, and our reverse proxy receives it.

If you need only the one address, and no rules, a **NAT gateway** is enough. It replaces the address of the server with its own. It doesn't look at the name of the site, so it can't check it.

### Remember

- Forward: in front of those who ask. Reverse: in front of those who answer.
- A forward proxy gives many servers one address, and controls what they may call.

### Check your understanding

**Check yourself 16.** Five hundred people in one company use the same forward proxy. Our shop blocks an address after ten wrong passwords. What can go wrong? [Answer](#answers-to-chapters-12-to-20)

## 18. Autoscaling: servers come and go

> **Traffic:** 400,000 visitors a day. 463 pages per second in the evening, and about 20 at night.\
> **Machines:** 2 load balancers, 3 app servers, 2 cache servers (one waits), 1 database.\
> **What we see:** in the evening, the app servers are 39% busy. At night, they are 2% busy. We pay for all three all the time.

### The idea

At night, two servers are enough. In the evening, we need three. Before Christmas, we may need six. A program can start and stop servers for us. This is **autoscaling**:

1. We choose a number to watch, for example how busy the CPU is.
2. We write a rule: "Keep the servers about 40% busy." With only three servers, one can then fail. With ten servers, 60% is enough.
3. The program looks every minute. Too busy? It starts a server, and the load balancer adds it when it's healthy. Not busy? It takes one out, waits until its open requests are finished, and stops it.
4. We set limits: at least 2, at most 10. The upper limit protects us from a very big bill.

### When it doesn't help

**A sudden rush.** At 20:00, a television show talks about our helmets. Within seconds, there are ten times as many visitors. A new server needs some minutes, so it comes too late. If you know that a rush will come, start the servers **before** it.

**The wrong number.** Remember page B from [chapter 5](#5-diagnosis-is-it-a-scaling-problem): the CPU was 4% busy, and the pages were slow. A rule for the CPU does nothing here. It may even **remove** servers.

**The wrong part.** Suppose the database is full, and the app servers wait for it. More app servers open even more connections to the full database. Then autoscaling makes it worse, as we'll see in [chapter 21](#21-bottleneck-when-more-servers-dont-help).

### Remember

- Autoscaling follows traffic that changes slowly, such as day and night.
- It's too slow for a sudden rush, and it doesn't help if something else is full.

### Check your understanding

**Check yourself 17.** Your rule adds a server when the CPU is above 90%. Why is this too late? [Answer](#answers-to-chapters-12-to-20)

## 19. Database standby: a second copy

> **Traffic:** 400,000 visitors a day.\
> **Machines:** 2 load balancers, 3 app servers, 2 cache servers (one waits), 1 database.\
> **What we see:** every other part has a second copy now, but not the database.

If an app server dies, we lose a few requests. If the database dies, we lose the shop. If its disk is gone too, we lose all orders.

### Why this is harder

App servers are stateless, so every copy is as good as the other. The database holds the state. A second copy is useful only if it has the same data, and the data changes all the time.

### The solution

All changes go to one database, the **primary**. The primary sends every change to a second one, the **standby**. This is called **replication**. If the primary dies, the standby becomes the new primary.

```mermaid
flowchart LR
  A["app servers"] --> P[("primary")]
  P -->|"every change"| S[("standby")]
  class S new
  classDef new fill:#1f4e79,color:#ffffff
```

*The standby only follows, until we need it.*

### Does the primary wait for the standby?

Anna orders a helmet. The primary saves the order. When does it say "done"?

- **At once.** It sends the change to the standby a moment later. This is **asynchronous** replication. It's fast. But if the primary dies in this moment, Anna has a confirmation, and nobody has her order.
- **After the standby has it too.** This is **synchronous** replication. A confirmed order isn't lost. But every change is slower, and if the standby doesn't answer, [changes may have to wait](https://www.postgresql.org/docs/current/warm-standby.html#SYNCHRONOUS-REPLICATION).

To choose, ask the business two questions:

- **How much data may we lose?** This is the **RPO**, the recovery point objective. "Nothing" means synchronous.
- **How long may it take until we work again?** This is the **RTO**, the recovery time objective.

For orders, we choose synchronous. We take two standbys, and one confirmation is enough. Then one standby may fail, and we can still sell.

### Two dangers

**Two primaries.** Suppose the network between the two databases breaks. The standby thinks that the primary is dead, and takes over, although the primary still runs. Now both accept orders, and nobody knows which data is right. This is called **split brain**. To prevent it, a **majority** must decide: with three voters, only one side can have two votes. And the old primary must be stopped before the new one starts.

**A standby isn't a backup.** Somebody deletes all orders by mistake. The standby receives this change too, and deletes them as well. You also need **backups** from earlier days, and you must have tried to restore one.

### Is it solved?

Yes. Any single machine can fail now, and the shop goes on.

### Remember

- Replication keeps a second copy of the data up to date.
- Synchronous: slower, and nothing confirmed is lost. Asynchronous: fast, and the last moments can be lost.
- A standby copies mistakes too. Keep backups.

### Check your understanding

**Check yourself 18.** Replication is asynchronous, and usually 1 second behind. The primary burns down. One order per second was coming in. What is lost? [Answer](#answers-to-chapters-12-to-20)

## 20. CDN: when the internet line is full

> **Traffic:** 2,000,000 visitors a day, 2,315 pages per second at the peak.\
> **Machines:** 2 load balancers, 10 app servers, 2 cache servers (one waits), 1 database with 2 standbys.\
> **What we see:** in the evening, pages open quickly, but the pictures appear slowly.

We grew to five times the traffic. For the app servers, that was easy: we added seven.

### What is full?

```text
   2,000,000    2,315   10 app servers (8), database (16)   app 58 %, database 72 %
```

The app servers are 58% busy, and the database 72%, so these two aren't full. But each page comes with about 500 KB of pictures and scripts:

2,315 pages × 500 KB = about 1.16 GB per second. Lines are measured in bits, and a byte has 8 bits: **9.3 Gbit per second**.

Our internet line can carry 10, so it's **93% full**. This is a scaling problem that a bigger processor can't solve.

There is a second problem. A customer in Sydney says that the shop is always slow, also at night. Our servers are in Frankfurt. Light in a glass cable needs at least **165 ms** for the way to Sydney and back, about 33,000 km. Every question costs this time.

### The solution

The pictures are the same for everybody, so we let another company deliver them. A **content delivery network** (CDN) has servers in many cities, and each keeps copies of our files.

```mermaid
flowchart LR
  U["customer in Sydney"] -->|"pictures"| C["CDN server in Sydney"]
  C -.->|"only if it's missing"| O["our files, Frankfurt"]
  U -->|"cart, checkout"| L["our load balancer, Frankfurt"]
  class C new
  classDef new fill:#1f4e79,color:#ffffff
```

*The big files come from near the customer. Only the small pages make the long way.*

1. The first customer in Sydney asks for the picture of the helmet.
2. The CDN server there doesn't have it. It gets the picture from us once, and keeps a copy.
3. The next thousand customers in Sydney get the copy. Our line isn't used.

### Is it solved?

The first problem is solved. If the CDN answers 95 of 100 requests for files, we send only 5% of the bytes: about 0.5 Gbit per second instead of 9.3.

The second is only half solved. In Sydney, the pictures are fast now. But the page and the checkout still travel to Frankfurt, at least 165 ms for each question. The rest would need servers in Sydney, and that's expensive ([chapter 34](#34-several-regions-lose-a-whole-location)).

### The new problem: old copies

We change the picture of the helmet, and the CDN still has the old one. We can say how long a copy may be kept, in a header with the name [`Cache-Control`](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Caching):

| What | How long? |
| --- | --- |
| Pictures and scripts | A year. A new version gets a **new file name**, such as `helmet-v2.jpg`. So nobody sees an old one |
| Product pages, the same for everybody | Some seconds or minutes |
| Cart, orders, account | **Never** |

The last row protects your customers. If a CDN keeps Anna's account page, the next visitor sees Anna's address. On Christmas Day 2015, this [happened to the games shop Steam](https://store.steampowered.com/oldnews/19852).

### Remember

- A CDN keeps copies of our files near the customers.
- It helps when the internet line is full, and when customers are far away.
- New version, new file name. Never store personal pages.

### Check your understanding

**Check yourself 19.** You replace `logo.png` with a new picture under the same name. Half of the customers see the old logo for days. Why, and what do you do next time? [Answer](#answers-to-chapters-12-to-20)

## 21. Bottleneck: when more servers don't help

> **Traffic:** 2,500,000 visitors a day, 2,894 pages per second at the peak. For the big sale, we expect 5,000.\
> **Machines:** 2 load balancers, 12 app servers, 2 cache servers (one waits), 1 database with 2 standbys, a CDN.\
> **What we see:** so far, every time the app servers were full, we added some. It always worked.

One app server makes 400 pages per second. With the formula from [chapter 15](#15-health-checks-avoid-dead-servers), we need 5,000 ÷ (400 × 0.7) = 18, plus one. So we order some more, and we test the shop before the sale.

### The test

**Predict.** We go from 8 app servers to 16. Does the shop make twice as many pages?

This [calculation](examples/bottleneck.cs) shows what we find:

```text
app servers   pages/s   app servers busy   database busy
          1       400              100 %            12 %
          2       800              100 %            25 %
          4     1,600              100 %            50 %
          8     3,200              100 %           100 %
         10     3,200               80 %           100 %
         12     3,200               67 %           100 %
         16     3,200               50 %           100 %
```

Up to 8 app servers, twice the servers make twice the pages. After that, the throughput **stops growing**. With 16 app servers, the shop makes 3,200 pages, the same as with 8.

### What is full?

Read the last two columns from top to bottom.

- In the first rows, the **app servers** are 100% busy, and the database has time. More app servers help.
- In the last rows, the app servers are only half busy. The **database** is at 100%.

The 3,200 come from our formula. The database has 16 cores and needs 5 ms for each page: 16 ÷ 0.005 = **3,200 pages per second**. More app servers can't change that.

The part that limits the whole system is called the **bottleneck**. In a bottle, the narrow neck decides how fast the water comes out.

### Two signs that you see in real life

1. **You add servers, and the throughput stays the same.**
2. **The app servers get less busy, but the pages get slower.** The app servers are idle because they **wait** for the database.

It can be even worse than in this calculation. Each new app server opens more connections to the database. At some point, the database refuses them: "too many connections". Then more servers bring **more errors**.

### The bottleneck moves

In our story, it was a different part each time:

| Visitors a day | What was full | What we did |
| --- | --- | --- |
| 135,000 | The processor of the only server | A bigger server |
| 200,000 | Its memory | A machine for the database |
| 300,000 | The app server | A second one |
| 2,000,000 | The internet line | CDN |
| 2,500,000 | **The database** | The next chapters |

**When you remove one bottleneck, the next one appears.** This is normal in every growing system. After every change, ask again: what is full **now**?

### Remember

- The bottleneck decides the throughput of the whole system.
- More of the other parts don't help, and can make it worse.
- If the app servers are idle and the pages are slow, look at the part behind them.

### Check your understanding

**Check yourself 20.** An app server can make 500 requests per second. The database can handle 1,800. How many app servers make sense? [Answer](#answers-to-chapters-21-to-28)

## 22. Database full: four ways to help it

> **Traffic:** 2,500,000 visitors a day, 2,894 pages per second at the peak.\
> **Machines:** 12 app servers, 1 database with 16 cores.\
> **What we see:** the database is 90% busy at the peak. The sale is in two months.

App servers are easy to copy. The database isn't, because it holds the state. That's why we first ask two questions.

### First: is it really too much work?

One slow query that runs a thousand times per second can fill all cores. Databases such as PostgreSQL and SQL Server can show a list of the queries that use the most time, and often a few of them cause most of the work.

Making such a query faster is usually much cheaper than a new machine, so this always comes first. How to do it, with indexes and query plans, is a topic of its own. Here, we assume that it's done, and that the database is still 90% busy.

### Second: what kind of work is it?

There are only two kinds: **reading** and **writing**. One visitor opens 20 pages, and one of 20 visitors buys something. That makes 400 page views for each order, so our database does almost only reading.

The two kinds need different solutions:

```mermaid
flowchart LR
  B["Can one query<br/>be repaired?"] -->|"yes"| C["repair it,<br/>measure again"]
  B -->|"no"| D["Reading<br/>or writing?"]
  D -->|"reading"| E["cache, read replicas"]
  D -->|"writing"| F["bigger machine,<br/>queue, split the data"]
  class D new
  classDef new fill:#1f4e79,color:#ffffff
```

*First the slow queries, then reading or writing.*

### The four ways

| Way | Helps with reading | Helps with writing | Disadvantage |
| --- | --- | --- | --- |
| **A bigger machine** | Yes | Yes | Money, and there is a largest one |
| **Read replicas:** copies that answer reads | Yes | No | Copies can be a little old |
| **Cache:** don't ask the same question twice | Yes | No | Answers can be old |
| **Split the data** over several databases | Yes | Yes | Much more complicated |

The order in the table is also a good order to try them. For our sale, a machine with 32 cores would be enough: 32 ÷ 0.005 = 6,400 pages per second. We could do that in one night, and it's a good decision if the sale is all we plan for.

A queue can also help, if the writes come in a short rush. It doesn't help if there are too many all day.

But next year we expect ten million visitors a day, and then we'll need 58 cores only for this work. We use the next two months for the other ways.

### Remember

- First make the worst queries faster.
- Then ask: reading or writing?
- Reading: copies and caches. Writing: a bigger machine, a queue, or splitting.

### Check your understanding

**Check yourself 21.** A service stores the temperature of a million sensors every ten seconds. People look at it once a day. The database is full. Would read replicas or a cache help? [Answer](#answers-to-chapters-21-to-28)

## 23. Read replicas: copies that answer reads

> **Traffic:** 2,500,000 visitors a day.\
> **Machines:** 12 app servers, 1 database with 2 standbys.\
> **What we see:** the database is 90% busy, and almost all of its work is reading.

### The idea

We already have copies of the database: the standbys. They have all the data, and they do nothing. A copy can also answer questions. Then it's called a **read replica**.

We keep the standbys free, because they must be ready for a failure, and add two new copies:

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

*One place to write, and several to read. The standbys aren't drawn.*

### Is it solved?

The database needs 14.5 cores at the peak. Two replicas with 16 cores each now share the reading. Each is about 45% busy. If one fails, the other can do all of it, but it's then 90% busy. Before the sale, we add a third.

Replicas don't help with writing at all. The arrows in the picture show why: every change goes to the primary, and then to **every** copy.

### The new problem: Anna's old address

Anna moves to a new flat. She changes her address and clicks "Save". The page loads again, and it shows the **old** address.

1. Her change went to the primary. It was saved.
2. The primary sent the change to the replicas. This takes a moment.
3. The page loaded again, and read from replica 1. The change wasn't there yet.

This delay is called **replication lag**. It's usually short: PostgreSQL says [typically less than a second](https://www.postgresql.org/docs/current/warm-standby.html). When there is a lot to do, it can be many seconds.

### Three ways to read

In this [simulation](examples/replicalag.cs), customers save something and read it twice: after 100 ms, because the page must load again, and after 6 seconds. The replica is usually 20 ms behind. One time in 20, it's between 1 and 10 seconds behind.

**Predict.** With the second rule, customers read from the primary for 5 seconds after they saved something. Is the problem gone?

```text
always the replica            old address 3.6 %   reads on primary  0 %
own writes: primary for 5 s   old address 1.1 %   reads on primary 50 %
check the position            old address 0.0 %   reads on primary  4 %
```

- **Always the replica:** 3.6% of the reads show the old address.
- **Primary for 5 seconds:** much better, but not perfect. Sometimes the replica is more than 5 seconds behind.
- **Check the position:** every change has a number. The app remembers the number of Anna's last change. It asks the replica only if the replica has already received this number. This never shows the old address, but it's more work to build.

The 50% look high because in this test, every customer has just saved something. In the shop, most customers only look at products, so almost all reads still go to the replicas.

**Recommendation:** start with the second rule, and read from the primary whenever a wrong answer costs money, such as the stock at checkout.

### Remember

- Read replicas help with reading, but not with writing.
- They can be a little behind. After a change, read your own data from the primary.

### Check your understanding

**Check yourself 22.** After a change in the program, there are twelve times more writes, and the primary is full. A colleague suggests two more read replicas. What do you say? [Answer](#answers-to-chapters-21-to-28)

## 24. Consistency: who sees a change, and when?

> **Traffic:** 2,500,000 visitors a day.\
> **Machines:** 12 app servers, 1 primary, 2 standbys, 3 read replicas.\
> **What we see:** the load is fine. But different customers sometimes see different data.

### The question

With one database, everybody saw the same data. Now there are copies, and copies can differ for a moment. The word **consistency** describes this: **after a change, who sees it, and when?**

A system can make several promises here, and you choose one for each kind of data.

### The promises

| Promise | What it means | In our shop |
| --- | --- | --- |
| **Strong consistency** | After a change is confirmed, everybody sees it | The stock at checkout |
| **Read your own writes** | You see your own change at once. Others may see it later | Anna's address |
| **Monotonic reads** | You never go back in time: after the new state, you don't see the old one again | The status of an order |
| **Eventual consistency** | Copies can differ for a while. If nothing changes any more, they all become equal | The number of reviews |

How do we get strong consistency with three replicas? The checkout reads and changes the stock on the **primary**, and never on a replica or in the cache. This work can't be shared between copies, so we do it only where a wrong answer costs money.

Here is how somebody can go back in time. Anna opens her order. The answer comes from replica 1: "shipped". She loads the page again. This answer comes from replica 2, which is further behind: "packed". The usual repair is that one customer always reads from the same replica.

People accept that a new review appears one minute later. They don't accept that their own click was ignored. So "read your own writes" is often enough.

### Why not strong everywhere?

It takes time. If a copy must be sure that it has the newest data, it must first ask the others.

Sometimes it can't ask. Suppose the cable between two copies is broken. A customer asks the copy that is cut off. It has two choices:

- **It refuses:** "I can't be sure. Please try again later." The data stays correct, but the customer gets no answer. This is choosing **consistency**.
- **It answers:** "This is what I know." The customer gets an answer, but it may be old. This is choosing **availability**.

This is the **CAP theorem**: when the network between the copies is broken (P, for partition), you must choose between consistency (C) and availability (A). While the network works, you can have both.

### How to use it in an interview

Don't say "my system is eventually consistent". Decide it **for each kind of data**:

> "The stock at checkout is strongly consistent, because selling one helmet twice costs us money. The product page can be some seconds old, because checkout checks the price again."

<!-- pending cross-reference: quorums, consensus and distributed locks, Consistency in distributed systems -->

### Remember

- Consistency says who sees a change, and when.
- Strong is easy to use and costs time. Eventual is fast and can be old.
- Choose for each kind of data.

### Check your understanding

**Check yourself 23.** Choose a promise for each: a bank balance before money is paid out, the number of likes, and a draft that you write on your phone and continue on your laptop. [Answer](#answers-to-chapters-21-to-28)

## 25. Product cache: don't ask twice

> **Traffic:** 10,000,000 visitors a day, 11,574 pages per second at the peak.\
> **Machines:** 45 app servers, 1 primary, 2 standbys, 3 read replicas.\
> **What we see:** the databases need 58 cores for reading. The three replicas have 48.

### What is full?

The replicas are full. Before we add two more, we look at what they do all day:

```text
What is the name and price of the helmet?   Helmet, 49 euros
What is the name and price of the helmet?   Helmet, 49 euros
What is the name and price of the helmet?   Helmet, 49 euros
```

The answer changes perhaps once a week, and we ask for it thousands of times in a minute.

### The solution

We already have a cache server for the sessions. For the **products**, we take another one. When its memory is full, it may throw away a product. It must never throw away a session, so the two don't share one memory.

```mermaid
flowchart LR
  A["app servers"] -->|"1. ask"| C["cache server"]
  A -->|"2. only if it's missing"| D[("read replicas")]
  A -.->|"3. store the answer"| C
  class C new
  classDef new fill:#1f4e79,color:#ffffff
```

*First the cache, then the database. This way of working is called **cache-aside**.*

1. The app server asks the cache: "Do you have the helmet?"
2. **Yes:** this is a **hit**. The database isn't asked.
3. **No:** this is a **miss**. The app server asks the database, and stores the answer in the cache for the next customer.

### How big must it be?

We have a million products. They don't all fit into the memory that we want to pay for. But a few products are very popular, and most are almost never opened.

When the cache is full, something must leave. The usual rule is **LRU**, least recently used: the product that nobody has opened for the longest time leaves first.

**Predict.** The cache holds only 1 of 100 products. How many of the page views can it answer?

This [simulation](examples/cache.cs) assumes that product number 1 is opened ten times as often as number 10, and a hundred times as often as number 100:

```text
products in cache   answered by cache   db cores at peak
                0                 0 %                 58
            1,000                40 %                 35
           10,000                58 %                 24
          100,000                78 %                 13
```

**1% of the products answer 58% of the page views.** With 100,000 products in the cache, the database needs 13 cores instead of 58.

The share of answers that come from the cache is the **hit rate**. How high it gets depends on your customers, so measure it.

### Is it solved?

Yes. The three replicas are now about 27% busy, if all of their work is such product pages. In reality, it will be a little more.

### What should we cache?

Ask two questions:

1. **Is it read much more often than it changes?** Products: yes. A cart: no, it changes with almost every click.
2. **May it be a little old?** The picture of a product: yes. The stock at checkout: no.

### Remember

- A cache stores answers, so that the database isn't asked again.
- A small cache can answer many requests, because people want the same things.
- Watch the hit rate.

### Check your understanding

**Check yourself 24.** The hit rate falls from 90% to 80%. That sounds harmless. What does it mean for the database? [Answer](#answers-to-chapters-21-to-28)

## 26. Cache problems: old data and a rush

> **Traffic:** 10,000,000 visitors a day.\
> **Machines:** as before, with products in the cache.\
> **What we see:** the database has free time again. But there are three new problems.

### Problem 1: the old price

We change the price of the helmet from 49 to 39 euros. The database knows it. The cache still says 49. An old copy is called **stale**.

There are two repairs:

- **Let it expire.** Every entry gets a time to live (**TTL**), for example 60 seconds. After that, it's removed, and the next customer brings the new price from the database. So the price is wrong for about 60 seconds at most.
- **Delete it when it changes.** The program that saves the new price also deletes the helmet from the cache. This is almost always fresh. But the program can fail between the two steps.

The old price can also come back. We delete the helmet from the cache. The next customer asks a read replica, and it doesn't know the new price yet ([chapter 23](#23-read-replicas-copies-that-answer-reads)). Then the **old** price is stored in the cache again.

**Recommendation:** do both. Delete it on change, and use a TTL for the cases where that goes wrong. Then an old price disappears after about a minute. The price that Anna **pays** always comes from the primary.

### Problem 2: everybody asks at once

The helmet is on the front page. Its entry expires at 12:00:00. The database needs 50 ms to answer. In these 50 ms, 500 requests arrive.

**Predict.** How many of them ask the database?

This [program](examples/stampede.cs) really runs 500 requests at the same time:

```text
everybody asks: database queries = 500
```

All of them. Each one looks into the cache, finds nothing, and asks the database the same question. This is a **cache stampede**. It hits the most popular products, because only they get so many requests at once.

To prevent it, only the **first** request asks the database, and the others wait for its answer:

```text
one asks, the others wait: database queries = 1
```

In .NET, [`HybridCache`](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid) does this for you inside one server. With 45 servers, there can still be 45 questions. The database can handle that.

A similar problem: many entries were stored in the same minute, so they all expire in the same minute. So add some random seconds to each TTL, for example 60 plus 0 to 10. This is called **jitter**.

### Problem 3: the cache server is gone

The cache server stops. Now **all** page views go to the database: 58 cores of work for 48 cores. The database is overloaded, and the whole shop gets slow or fails.

We added the cache only to help the database, but now the shop **needs it to work**. We do two things:

- The cache server has a second copy. We test that it really takes over.
- The app servers limit how many queries run at the same time. Then some customers see "please try again", but the database survives.

### Remember

- Old data: delete on change, plus a TTL.
- Stampede: one asks, the others wait.
- Know what happens when the cache is gone, before it happens.

### Check your understanding

**Check yourself 25.** Somebody empties the whole cache at noon. The database is overloaded, pages fail, and the cache doesn't fill up again. Why doesn't it repair itself? [Answer](#answers-to-chapters-21-to-28)

## 27. Hashing: find a server without a list

> **Traffic:** 10,000,000 visitors a day.\
> **Machines:** 45 app servers, 1 cache server for products with a copy, 1 primary, 2 standbys, 3 read replicas.\
> **What we see:** the memory of this cache server is full, and the hit rate falls.

We could buy a bigger cache server, but the shop will have more and more products. We use three servers: A, B and C. Each one keeps about a third of the products.

(The sessions stay on their own servers. The database can give us a product again, but not a session.)

### The problem

A customer opens the page of the helmet. **Which cache server has it?**

- We could ask all three. Then every page causes three requests, and two of them are useless.
- We could keep a list: "helmet is on C, lock is on B". But this list has a million lines, all app servers need it, and it must always be correct.

### The solution: calculate it

The app server can calculate the right server from the name of the product, in two steps.

**Step 1: turn the name into a number.** A **hash function** does this. You give it a text, and it gives you a number:

- The same text always gives the same number.
- The number looks random. Even similar names usually get very different numbers.
- Different texts are spread evenly over all numbers.

In our small example, the numbers go from 0 to 99. The helmet gets 92. Real hash functions use billions of numbers.

**Step 2: turn the number into a server.** Divide it by the number of servers, and look at the remainder. The remainder of a division by 3 is always 0, 1 or 2. So 0 means A, 1 means B, and 2 means C.

For the helmet: 92 divided by 3 is 30, and 2 remains. So the helmet belongs to C. In code, this is `hash("helmet") % 3`.

Every app server calculates the same thing, and gets the same result. Nobody needs a list.

(In C#, don't use `GetHashCode()` for this. It [can give a different number](https://learn.microsoft.com/en-us/dotnet/api/system.string.gethashcode) each time the program starts. Our example uses `XxHash3`.)

### Then we add a server

We add a fourth cache server, D. Now we must divide by 4. For the helmet: 92 divided by 4 is 23, and 0 remains. So the app servers now look for the helmet on **A**. But it was stored on C.

**Predict.** Here are [eight products](examples/ring.cs). How many of them belong to a different server after D joins?

```text
-- with the remainder: number % servers
helmet number 92   3 servers: C   4 servers: A   moves
lock   number 67   3 servers: B   4 servers: D   moves
lamp   number 21   3 servers: A   4 servers: B   moves
bell   number 52   3 servers: B   4 servers: A   moves
pump   number 37   3 servers: B   4 servers: B
gloves number 99   3 servers: A   4 servers: D   moves
saddle number 81   3 servers: A   4 servers: B   moves
basket number  6   3 servers: A   4 servers: C   moves
```

**Seven of eight move.** Only the pump stays where it was. With very many products, it's about three of four.

### Why this is dangerous

No product is lost, because the database still has them all. But think about the first minute after D joins:

1. An app server asks A for the helmet. A doesn't have it.
2. So the app server asks the database.
3. The same happens for about three quarters of the products, all at the same time.

We added a cache server because we had **too much** work. Now the database suddenly gets most of the requests that the cache had answered before, and that can stop the whole shop.

The same happens in the other direction. If one of the four cache servers fails, we divide by 3 again, and most products move again.

### Remember

- A hash function turns a text into a number. The same text always gives the same number.
- `hash % number of servers` finds the server without a list.
- It works well only while the number of servers stays the same.

### Check your understanding

**Check yourself 26.** The lock has the number 67. Which server has it when there are three servers, and which when there are four? [Answer](#answers-to-chapters-21-to-28)

## 28. Consistent hashing: move only a few keys

> **Traffic:** 10,000,000 visitors a day.\
> **Machines:** 45 app servers, 3 cache servers for products, soon 4.\
> **What we see:** a fourth cache server would move most of the products. We want only a few to move.

### Why did everything move?

The **number of servers** is a part of the calculation `hash % 3`. When this number changes, the result changes for almost every product. We need a rule that doesn't use the number of servers.

### The idea: a ring

Imagine a round clock with 100 places instead of 12, from 0 to 99. After 99 comes 0 again. We call it the **ring**.

1. **Give each server a place on the ring.** We use the hash function with the name of the server. In our run, B gets place 28, C gets 53, and A gets 78.
2. **Give each product a place on the ring.** We use the same hash function with the name of the product. The helmet gets 92, as before.
3. **Find the server.** Start at the place of the product, and walk clockwise. **The first server that you meet has the product.**

The left ring shows this. We'll need the right one in a moment.

![Two rings, with three and with four servers](images/consistent-hashing.svg)

*Round dots are products, and squares are servers. A product has the colour of its server.*

Let's follow three products on the left ring:

| Product | Starts at | Walks clockwise | Belongs to |
| --- | --- | --- | --- |
| lamp | 21 | 22, 23 ... 28 | B |
| lock | 67 | 68, 69 ... 78 | A |
| helmet | 92 | 93 ... 99, then 0, 1 ... 28 | B |

For the helmet, there is no server between 92 and 99. It goes on past 0, and meets B at 28. That's why we use a ring: on a straight line, the helmet would find no server.

### A server joins

Now D joins. The hash function gives it place 91. Look at the right ring.

**Predict.** Which products move? Go through them one by one: does the walk of this product now meet D first?

```text
-- on the ring
servers: B at 28, C at 53, A at 78, D at 91
basket number  6   3 servers: B   4 servers: B
lamp   number 21   3 servers: B   4 servers: B
pump   number 37   3 servers: C   4 servers: C
bell   number 52   3 servers: C   4 servers: C
lock   number 67   3 servers: A   4 servers: A
saddle number 81   3 servers: B   4 servers: D   moves
helmet number 92   3 servers: B   4 servers: B
gloves number 99   3 servers: B   4 servers: B
```

Only the **saddle** moves. It starts at 81. Before, it walked past 99 and met B. Now it meets D at 91.

The helmet starts at 92, just **behind** D, so it doesn't meet D. It still belongs to B. For all the others, nothing has changed on their way.

A new server takes only the products between the server before it and its own place. Here, that's from 79 to 91. **All other products stay.** One of eight moved. With the remainder, it was seven of eight.

### A server fails

The other direction works the same way. If D fails, we take it off the ring. The saddle now walks past 91 and meets B again. Only the products of D get a new server.

### One place for each server isn't enough

Now we [try it](examples/ringplaces.cs) with 100,000 products. The percentages show how many products each server has:

```text
1 place(s) for each server
   3 servers:   A  16 %  B  47 %  C  37 %  D   0 %
   D joins:     A  16 %  B  30 %  C  37 %  D  17 %   17 % of the products move
   B is lost:   A  16 %  B   0 %  C  68 %  D  17 %   30 % of the products move
```

There are two problems:

- **The shares are unequal.** With three servers, A has 16% and B has 47%. The places are random, so some servers get a long part of the ring and others get a short one.
- **One neighbour gets everything.** In the last line, B fails. All products of B walk on to the next server, and for all of them that's C. So C jumps from 37% to **68%**. C now has almost twice the work, and it may fail too.

The solution is to **give every server many places.** Instead of one hash for A, we calculate the hash of "A 1", "A 2", "A 3" and so on. These places are called **virtual nodes**. A is still one machine, but it stands at 200 places on the ring.

```text
200 place(s) for each server
   3 servers:   A  32 %  B  33 %  C  35 %  D   0 %
   D joins:     A  24 %  B  23 %  C  26 %  D  27 %   27 % of the products move
   B is lost:   A  31 %  B   0 %  C  34 %  D  35 %   23 % of the products move
```

Now the shares are nearly equal. In the last line, B fails, and each of the three others takes a part of its products: A goes from 24% to 31%, C from 26% to 34%, and D from 27% to 35%. This works because the 200 places of B are spread over the whole ring, so its products walk on to different servers.

How many products move when the fourth server joins? [About one quarter](https://en.wikipedia.org/wiki/Consistent_hashing), because that is its share. A machine that is twice as strong can get twice as many places.

### How a program does it

A real program doesn't walk. It keeps all places in a sorted list, and searches for the first place that isn't smaller than the hash of the product:

```csharp
static char Owner(string product, Ring ring)
{
    int i = Array.BinarySearch(ring.Places, Hash(product));
    if (i < 0) i = ~i;                          // the next place clockwise
    return ring.Servers[i % ring.Servers.Length]; // past the end: start again
}
```

`BinarySearch` finds the position in the list. If no place is exactly equal, it returns a negative number, and `~i` turns that into the position of the next larger place.

All app servers build the same list from the names of the servers, so they all find the same server.

### Where you meet it

- **Apache Cassandra**, a distributed database, puts its servers [on such a ring](https://cassandra.apache.org/doc/latest/cassandra/architecture/dynamo.html), with virtual nodes. It also uses the ring for copies. If you want three copies, it walks on until it has met three **different** machines. So when one machine fails, two others have the data.
- **nginx** can choose a server this way, with [`hash ... consistent`](https://nginx.org/en/docs/http/ngx_http_upstream_module.html#hash).
- **Redis Cluster** solves the same problem without a walk on a ring. It has a fixed number of [16,384 slots](https://redis.io/docs/latest/operate/oss_and_stack/reference/cluster-spec/). A key always belongs to the same slot, and each server owns some of the slots. When a server joins, it gets some slots from the others. The number of **slots** never changes, so the calculation never changes.

### What it doesn't solve

- **One very popular product.** The helmet is on the front page, and half of all requests ask for it. It's still on one server. Consistent hashing spreads the products evenly, but some products get far more requests than others.
- **The move itself.** In a cache, a product that moves is only missing for a moment. In a database, the rows must really be copied, while the shop is running.

Our app servers don't need consistent hashing. They are stateless, so any of them can answer any request.

### The definition

**Consistent hashing puts servers and keys on the same ring. A key belongs to the next server clockwise. When a server joins or leaves, only the keys next to it move.**

### Remember

- `hash % n` moves most keys when n changes. The ring moves about 1 of n.
- Virtual nodes make the shares equal, and spread the work of a failed server.
- You need it when servers hold **data**.

### Check your understanding

**Check yourself 27.** On the right ring, server C fails. Which products move, and to which server? [Answer](#answers-to-chapters-21-to-28)

## 29. Message queue: do slow work later

> **Traffic:** 10,000,000 visitors a day, about 29 orders per second at the peak.\
> **Machines:** as before.\
> **What we see:** a customer clicks "Buy" and waits 8 seconds. All machines have time.

Nothing is full, and it's still slow. So we ask: **what does the page wait for?**

### The problem

We follow one click on "Buy" and write down the time:

```text
save the order            20 ms
send the mail          7,800 ms      the mail server is slow today
make the invoice         150 ms
tell the warehouse        90 ms
```

*Invented numbers, for the story.*

The customer waits for the mail server, and a bigger machine of ours can't change that. But the customer only needs to know that the order is **saved**. The mail can come a minute later.

### The solution

The app server saves the order and writes a short message: "Order 7 was placed." It puts this message into a **queue**, and answers the customer. Another program takes the message from the queue and does the slow work. This program is called a **worker**.

```mermaid
flowchart LR
  A["app server"] -->|"order 7 was placed"| Q["queue"]
  Q --> W1["mail worker 1"]
  Q --> W2["mail worker 2"]
  class Q,W1,W2 new
  classDef new fill:#1f4e79,color:#ffffff
```

*The app server doesn't wait for the workers.*

### Is it solved?

Yes. "Buy" now takes about 25 ms. If the mail server is down for an hour, nobody notices it in the shop. The messages wait, and the mails go out later.

### A queue also helps with a rush

During the sale, we get 100 orders per second for ten minutes, and then 5 per second. The workers can send only 40 mails per second.

**Predict.** What happens to the customers: errors, or late mails?

```text
minute  5: 18,000 mails waiting, a new one is sent after  7.5 minutes
minute 10: 36,000 mails waiting, a new one is sent after 15.0 minutes
minute 15: 25,500 mails waiting, a new one is sent after 10.6 minutes
minute 20: 15,000 mails waiting, a new one is sent after  6.2 minutes
minute 25:  4,500 mails waiting, a new one is sent after  1.9 minutes
minute 30:      0 mails waiting, a new one is sent after  0.0 minutes
```

*A [calculation](examples/backlog.cs) of the waiting mails.*

No errors. The mails are late, up to 15 minutes, and after half an hour everything is done. A queue makes a high peak flat, so we need only enough workers for the **average** work.

But **a queue only makes work wait. It doesn't make it faster.** If more messages come than the workers can handle all day, the line grows forever. Watch the age of the oldest message, and add workers when it grows.

### What not to put into a queue

Don't use a queue for things that the customer must know **now**, such as "Is the helmet still in stock?" If we say "thank you" first and look at the stock ten minutes later, we may have to cancel the order.

### The same message can come twice

A worker can fail just after it has sent the mail, and before it says "done". Then the queue gives the message to another worker, and the customer gets two mails. So the work should be **idempotent**: doing it twice has the same result as doing it once. For example, the worker writes down "mail for order 7 is sent", and looks there first. This makes a second mail rare, but it can still happen if the worker fails between sending the mail and writing it down. Repeated messages and their order belong to the topic of messaging.

<!-- pending cross-reference: delivery guarantees, idempotency and the outbox, Messaging and event-driven architecture -->

### Remember

- Do now what the customer must know. Do the rest later.
- A queue makes a peak flat, and protects a slow system.
- It hides overload. Watch the age of the oldest message.

### Check your understanding

**Check yourself 28.** Orders come in at 50 per second all day. The workers handle 40 per second. A colleague says: "No problem, we have a queue." What do you answer? [Answer](#answers-to-chapters-29-to-37)

## 30. Sharding: split the data

> **Traffic:** 10,000,000 visitors a day. New: we save every page view, to show "You looked at these products recently".\
> **Machines:** 45 app servers, 4 cache servers, 1 primary, 2 standbys, 3 read replicas, queue and workers.\
> **What we see:** the primary is full. This time, it's **writing**.

### What is full?

Before, the primary saved 29 orders per second. Now it also saves **11,574 page views per second**.

The data grows too. 200 million rows a day with 200 bytes each are 40 GB a day, and almost **15 TB a year**.

### What helps?

We go through the list from [chapter 22](#22-database-full-four-ways-to-help-it):

- **Cache?** No. It helps with reading.
- **Read replicas?** No. Every replica must do all the writes too.
- **A bigger machine?** For some months.
- **A database of its own for the page views, and a queue in front?** This comes first. It protects the orders, and a worker can save 1,000 page views together. But the data still grows by 15 TB a year, and in our story one database isn't enough.
- **Split the data?** Yes, now we need it.

(Before all this, ask if we need every page view, and for how long. Deleting old data is the cheapest way.)

### The idea

We take four databases, and each keeps **a part of the rows** and gets about a quarter of the writes. This is called **sharding**, and each of these databases is a **shard**.

```mermaid
flowchart LR
  A["app server"] --> H["which customer?"]
  H --> S1[("shard 1")]
  H --> S2[("shard 2")]
  H --> S3[("shard 3")]
  H --> S4[("shard 4")]
  class S1,S2,S3,S4 new
  classDef new fill:#1f4e79,color:#ffffff
```

*Every row is on exactly one shard.*

This is different from replication. With replicas, every database has **all** rows. With shards, every database has **different** rows.

### Who gets which row?

We choose one column that decides it, the **shard key**. A bad choice is hard to change later, because all rows would have to move.

**Predict.** We save one day of page views on four shards. Three ideas for the key: the month, the country or the customer. Which one shares the work evenly?

```text
by month:                         100 %   0 %   0 %   0 %
by country:                        66 %  17 %   9 %   9 %
by customer:                       21 %  21 %  36 %  21 %
```

*The share of the writes for each shard, from a [simulation](examples/sharding.cs).*

- **By month:** all page views of today have the same month, so one shard gets everything, and three do nothing.
- **By country:** most of our customers live in Germany, so one shard gets 66%.
- **By customer:** almost even, but the third shard gets 36%.

The reason for the 36% is one "customer". It's a program that opens our pages all day, to compare prices. It makes 15% of all page views, and they all go to one shard. Without it, the shares are even:

```text
by customer, without the program:  25 %  25 %  25 %  25 %
```

One value of the key that gets far too much traffic is a **hot key**. No hash function can split it, because it's one key. We'll limit this program in [chapter 32](#32-rate-limiting-stop-unwanted-traffic).

### What is a good key?

1. It has **many different values.** There are millions of customers, but only a few countries.
2. It **spreads the work** evenly.
3. We **know it in almost every question.** "What did Anna look at?" has the customer in it, so we ask only one shard.

### What it costs

Sharding makes many simple things difficult:

- **Questions without the key go to all shards.** "Which ten products were opened most today?" must ask all four and put the answers together.
- **No simple transaction over two shards.** If two rows on two shards must change together, the database can't do it for us.
- **More machines.** Every shard needs its own standby and its own backups.
- **Adding a shard moves data.** With consistent hashing from [chapter 28](#28-consistent-hashing-move-only-a-few-keys), only a part of the rows moves. But they must be copied while the shop is running.

**Recommendation:** shard as late as possible, and only the data that needs it. We move only the page views. Orders, stock and payments stay together in one database.

### Remember

- Sharding splits the rows over several databases. It's the way to scale writing.
- The shard key decides if the work is shared evenly.
- Do it late, because many simple things get difficult.

### Check your understanding

**Check yourself 29.** A company sells software to 500 firms and shards by firm. One firm is as large as 200 others together. What happens, and what can they do? [Answer](#answers-to-chapters-29-to-37)

## 31. SQL or NoSQL: choose by the questions

> **Traffic:** as before.\
> **What we see:** we need a new database for the page views. Which kind?

"NoSQL is faster" isn't a good reason. Look at your data, and at the questions that you ask:

| | Orders | Page views |
| --- | --- | --- |
| Which questions do we ask? | Many different ones, and new ones every month | One: the latest views of one customer |
| Must rows change together? | Yes: the order and the stock | No |
| Writes per second | 29 | 11,574 |
| If one row is lost | Not acceptable | Nobody notices |

### What the two kinds are good at

**SQL databases** (also called relational), such as PostgreSQL and SQL Server, keep data in tables with relations between them. They are good at new questions, and at changing several rows together. But most don't spread one table over many machines by themselves.

**NoSQL databases** is a name for several other kinds. Many of them find data by a key, and spread it over many machines by themselves. They do the sharding for you. In return, a question without the key is slow or not possible, and you usually can't join tables. You must know your questions before you start.

| Kind of NoSQL | Good for | Example |
| --- | --- | --- |
| **Key-value** | Get one thing by its key, very fast | Redis, DynamoDB |
| **Document** | Things with different fields, such as a product with all its details | MongoDB |
| **Wide-column** | Very many writes, read by one key in order | Cassandra |
| **Graph** | Relations between things: friends of friends | Neo4j |

### Our choice

- **Orders, stock and payments: SQL.** They change together, and we ask many questions.
- **Page views: NoSQL,** such as Cassandra. One question, one key, very many writes.

### Check your understanding

**Check yourself 30.** A small company starts a booking system for doctors. They expect 50 bookings a minute. They want NoSQL "because it scales". What do you say? [Answer](#answers-to-chapters-29-to-37)

## 32. Rate limiting: stop unwanted traffic

> **Traffic:** 10,000,000 visitors a day.\
> **Machines:** every part can grow now.\
> **What we see:** one program makes 15% of all page views, and it never buys anything.

So far, we answered more traffic with more machines. But **do we want this traffic?** It can come from a program that compares prices, from a mistake in our own mobile app that asks again and again, or from an attacker who tries passwords.

### The solution

We say: "Each client may send 10 requests per second." If a client sends more, it gets the answer **429, too many requests**. This is a **rate limit**. The best place for it is the entrance, before a request costs us work.

### How do we count?

The simple way: count the requests of a client, and start again at zero every second. This is a **fixed window**.

**Predict.** A program sends 10 requests at 0.9 seconds, 10 more at 1.1 seconds, and 10 more at 1.2 seconds. The limit is 10 per second. How many are allowed?

```text
fixed window: at 0.9 s 10 pass, at 1.1 s 10 pass, at 1.2 s 0 pass
```

That's 20 requests in 0.2 seconds. At 1.0, a new second began, and the counter was zero again.

A better way is the **token bucket**. Imagine a bucket for each client:

1. It has space for 10 coins, and it's full at the start.
2. Every request takes one coin.
3. 10 new coins per second fall into the bucket, one after another, until it's full.
4. No coin in the bucket? Then the request is refused.

```text
token bucket: at 0.9 s 10 pass, at 1.1 s 2 pass, at 1.2 s 1 pass
```

At 0.9, the bucket is empty. Until 1.1, only two new coins have fallen in. A short burst is fine, but nobody gets more than 10 per second for long. The [program](examples/ratelimit.cs) needs only a few lines for it.

### Two questions for an interview

**Where are the counters?** We have 45 app servers. If each counts alone, a client can get up to 45 times the limit. So the counters must be in a shared place, such as our cache servers, or the limit must stand at the entrance.

**Who is counted?** If we count by address, a whole office behind one forward proxy is one client ([chapter 17](#17-forward-proxy-for-outgoing-calls)). So count by account when somebody is logged in, and by address only for visitors that you don't know.

### Is it solved?

The price program now gets 10 pages per second, and the hot key on our shard is gone. We didn't need a new machine.

### Remember

- Before you scale, ask if you want this traffic.
- Token bucket: short bursts are fine, more than the limit for a long time isn't.
- Count in a shared place, and by account if you can.

### Check your understanding

**Check yourself 31.** The limit is 100 requests per minute for each address. A university calls: nobody there can use the shop. What happened, and what do you change? [Answer](#answers-to-chapters-29-to-37)

## 33. API gateway: one entrance, many services

> **Traffic:** 10,000,000 visitors a day.\
> **What we see:** the machines are fine. But forty developers work on one program, and they wait for each other.

Every change goes into the same program. If the search team wants to publish, it must wait for the payment team.

### Two parts become services

We take two parts out and make them programs of their own, which are called **services**: the search, and "recently viewed". Each has its own team and its own data.

Now the mobile app must know three addresses, and each service must do the same work again: check the login, limit the requests, write the logs.

### The solution

We put one entrance in front of all services, an **API gateway**:

```mermaid
flowchart LR
  U["app, browser"] --> G["API gateway:<br/>login, limits, routes"]
  G --> P["shop"]
  G --> O["search"]
  G --> Y["recently viewed"]
  class G new
  classDef new fill:#1f4e79,color:#ffffff
```

*One address outside. The gateway sends each request to the right service.*

It's a reverse proxy again. The three differ in the question that they answer:

| | Its question |
| --- | --- |
| **Reverse proxy** | How do I protect and relieve the servers? |
| **Load balancer** | Which **copy** of the server gets the request? |
| **API gateway** | Which **service** gets it, and may this client ask at all? |

### Keep it thin

The gateway checks **who** you are. If order 7 is **yours**, only the shop can know. Leave rules about prices and discounts in the shop too. If they move into the gateway, every team must wait for the team of the gateway, and we have our old problem again.

### Don't split too early

Services help teams to work without waiting for each other. We don't need them for the load, because our one program runs on 45 servers without a problem. (A service can be scaled alone, but that's rarely the first reason to split.) Every split also costs something: calls over the network, more parts in a row, and no simple transaction over two services. Orders, stock and payments change together, so they stay in one program.

<!-- pending cross-reference: borders of services, Microservices -->

### Remember

- An API gateway is one entrance for several services.
- It does the common work: login, limits, routes.
- Splitting a program helps teams. Copies of a program help with load.

### Check your understanding

**Check yourself 32.** "Our monolith (one program for everything) is too slow, so we need microservices." What do you ask first? [Answer](#answers-to-chapters-29-to-37)

## 34. Several regions: lose a whole location

> **Traffic:** 10,000,000 visitors a day.\
> **Machines:** two or more of everything, all near Frankfurt.\
> **What we see:** nothing is wrong. But the insurance company asks: "What if your data centre burns down?"

In [chapter 10](#10-availability-when-one-machine-dies), we asked: what do the copies **share**? Ours share a building.

### Step 1: several zones

Cloud companies have several data centres near each other, with their own power and network. They are called **availability zones**. We put our app servers and the standby into different zones. If one building burns, the standby takes over.

But with three zones, a third of the app servers is gone too. 45 servers become 30, and those are 96% busy. We need 63 servers in three zones. Then 42 remain, and they are 69% busy.

### Step 2: a second region

A **region** is a group of zones in one area, such as Frankfurt. It's very rare that a whole region fails, but it happens. There are three levels of protection:

| Level | What is in the second region | Working again after | Price |
| --- | --- | --- | --- |
| **Backup** | Only a copy of the data | Hours or days | Low |
| **Active and passive** | A copy of the database that is kept up to date, and a few servers | Minutes | Medium |
| **Active and active** | A complete shop that also has customers | Seconds, for most | High |

*The times are rough. They depend on how often you practise.*

### Why not always the best one?

The difficult part is the **data**.

If Sydney must confirm every order from Frankfurt, each order waits at least 165 ms. That's why replication between regions is usually asynchronous. Then the last seconds can be lost when a region fails.

With active and active, there is one more problem. A customer in Sydney and one in Frankfurt buy the last helmet at the same moment. Either one region decides for each helmet, or we must cancel one of the two orders.

**Recommendation:** several zones from the start, and backups in a second region. More only if the business can say what an hour without the shop costs. Practise the failover, because a plan that nobody has tried often fails.

### Remember

- Zones protect against the loss of a building. They cost some spare servers.
- Regions protect against the loss of an area. The data makes it expensive.

### Check your understanding

**Check yourself 33.** The manager wants "no break and no lost data, even if a region is lost". Which two questions do you ask? [Answer](#answers-to-chapters-29-to-37)

## 35. Finished design: the reason for each part

The shop has ten million visitors a day. This is what grew out of one cheap server:

```mermaid
flowchart LR
  U["customers"] --> C["CDN"]
  U --> L["load balancers,<br/>API gateway"]
  L --> A["shop:<br/>app servers"]
  L --> S["search"]
  L --> V["recently<br/>viewed"]
  V --> H[("page views,<br/>4 shards")]
  A --> K["cache servers"]
  A --> P[("primary,<br/>2 standbys")]
  A --> R[("3 read<br/>replicas")]
  A --> Q["queue"] --> W["workers"]
```

*Everything is spread over three zones, and a second region keeps the backups. The forward proxy and the session servers aren't drawn.*

You now know the reason for each box:

| What we saw | What was full | What we changed | New problem |
| --- | --- | --- | --- |
| Slow at strange times | Unknown: shared hosting | Our own server | We must look after it |
| Slow in the evening | CPU | A bigger server ([7](#7-vertical-scaling-a-bigger-server)) | Still one machine |
| Slow, CPU idle | Memory and disk | Separate database ([8](#8-separate-database-one-job-per-machine)) | Every question makes a trip over the network |
| Logged out after a restart | Nothing | Cache server ([9](#9-cache-server-survive-a-restart)) | One more part |
| Shop gone on Saturday | Nothing | Second app server ([11](#11-horizontal-scaling-more-app-servers)) | Two addresses |
| Two addresses | Nothing | Load balancer ([13](#13-load-balancer-share-the-requests)) | It can fail too |
| Errors when one server dies | Nothing | Health checks, one spare ([15](#15-health-checks-avoid-dead-servers)) | A wrong check stops everything |
| The load balancer can die | Nothing | A second one ([16](#16-failover-two-load-balancers)) | A machine that waits |
| One of three payments fails | Nothing | Forward proxy ([17](#17-forward-proxy-for-outgoing-calls)) | One more part |
| The database can die | Nothing | Standbys ([19](#19-database-standby-a-second-copy)) | Slower writes |
| Pictures slow | Internet line | CDN ([20](#20-cdn-when-the-internet-line-is-full)) | Old files |
| More servers don't help | Database, reading | Replicas ([23](#23-read-replicas-copies-that-answer-reads)), cache ([25](#25-product-cache-dont-ask-twice)) | Old data |
| Hit rate falls | Memory of the cache | Several cache servers ([28](#28-consistent-hashing-move-only-a-few-keys)) | A popular product is still on one server |
| "Buy" takes 8 seconds | Nothing | Queue ([29](#29-message-queue-do-slow-work-later)) | Later, and sometimes twice |
| Primary full | Database, writing | Sharding ([30](#30-sharding-split-the-data)) | Questions over all shards |
| 15% useless traffic | Nothing | Rate limit ([32](#32-rate-limiting-stop-unwanted-traffic)) | Who is counted? |
| Forty developers wait for each other | Nothing | Services, API gateway ([33](#33-api-gateway-one-entrance-many-services)) | Calls over the network |
| A building can burn | Nothing | Three zones ([34](#34-several-regions-lose-a-whole-location)) | More spare servers |

In 11 of the 18 rows, nothing was full. **More than half of the changes had nothing to do with full machines.** They were about failures, waiting, unwanted traffic and teams. So ask "What is full?" before you ask "How many servers do we add?"

### Keep looking at the numbers

For every part, watch four numbers: how many requests, how long they take (p99), how many fail, and how full it is. Without them, you can't say what is full.

### Check your understanding

**Check yourself 34.** Which parts would you remove, if the shop had only 50,000 visitors a day? [Answer](#answers-to-chapters-29-to-37)

## 36. Practice: scaling problem or not?

For each of these eight cases, first read what we see. Then stop and decide: **is something full? Does scaling help? What would you check next?** Then read on.

### Case 1: slow every evening

**What you see.** Pages are slow from 19:00 to 22:00. The CPU of the app servers is 95% busy at that time, and the database 30%.

**Scaling problem?** Yes. The slow time follows the traffic, and the CPU is full.

**What to do.** Add app servers. Autoscaling fits, because it happens every evening.

**Solved?** Look at the CPU and p99 the next evening.

### Case 2: slow since Tuesday

**What you see.** One page takes 4 seconds since Tuesday. The traffic is as always. The app servers are 8% busy, and the database 12%.

**Scaling problem?** No. The traffic didn't grow, and nothing is full.

**What you check.** What changed on Tuesday? There was a release. Take one slow page and look where its time goes: a new query needs 3.8 seconds.

**What to do.** Repair this query.

**Solved?** Measure this one page again.

### Case 3: more servers, and more errors

**What you see.** Before a sale, the team doubled the app servers. Now there are errors: "too many connections". The app servers are 20% busy.

**Scaling problem?** Yes, but in another place. The database was the bottleneck ([chapter 21](#21-bottleneck-when-more-servers-dont-help)). More app servers opened more connections.

**What you check.** How many connections does the database allow, and how many does each app server open?

**What to do.** Remove the new servers today. Then take work off the database: queries, cache, replicas.

**Solved?** The errors stop, and the throughput stays the same or grows.

### Case 4: nobody can log in, and all CPUs are idle

**What you see.** Customers can't log in or see their orders. All CPUs are idle. The traffic is as always.

**Scaling problem?** No. The machines have nothing to do, so the pages wait for something.

**What you check.** Take one slow page. It waits for a database connection. Who holds the connections? Orders that wait for the payment company. It needs 10 seconds for an answer today, and not 0.3 as always.

Now use the formula. We have 100 connections, and an order holds one while it waits. 100 ÷ 10 seconds = only **10 payments per second**. But 29 orders per second come in. So soon all connections are taken by orders that only wait, and nobody else gets one.

**What to do.** Don't hold a connection while you wait for somebody else. And stop waiting after a short time, for example 2 seconds. This is a **timeout**. (Attention: after a timeout, you don't know if the payment worked. Ask the payment company before you try again, or send the same order number, so that it charges only once.)

**Solved?** The other pages work again, although the partner is still slow.

<!-- pending cross-reference: timeouts, retries and circuit breakers, Resilience -->

### Case 5: slow every hour

**What you see.** Every hour, always at the same minute, the database jumps to 100% for some seconds.

**Scaling problem?** No. The traffic doesn't jump every hour. Something else does.

**What you check.** What happens in this minute? Here, a job fills the cache once an hour. So all entries expire together, and everybody asks the database ([chapter 26](#26-cache-problems-old-data-and-a-rush)).

**What to do.** Add some random seconds to each TTL.

**Solved?** The jumps are gone.

### Case 6: one server is busy, three do nothing

**What you see.** Four servers stand behind a load balancer. One is at 100%, and the others at 5%.

**Scaling problem?** No. There is enough power. The work isn't shared.

**What you check.** How does the load balancer share? Often, it's a layer 4 load balancer with long connections ([chapter 13](#13-load-balancer-share-the-requests)), a sticky session or a hot key ([chapter 30](#30-sharding-split-the-data)). A fifth server would also do nothing.

**What to do.** Share for each request, with layer 7. Or remove the sticky sessions.

**Solved?** All servers are about equally busy.

### Case 7: the memory grows until it crashes

**What you see.** The memory of every app server grows all day. After about 20 hours, the server crashes. The traffic is the same as last month.

**Scaling problem?** No. The same traffic should need about the same memory.

**What you check.** What fills the memory? If one kind of object only grows, the program keeps something that it doesn't need any more. This is a **memory leak**. (Memory that is high but stays the same isn't a leak.)

**What to do.** Find the leak. A machine with twice the memory only crashes after 40 hours.

**Solved?** The memory stays flat over a day.

### Case 8: no server is healthy, but all are running

**What you see.** The load balancer says that no server is healthy. All app servers are running, and their CPUs are idle.

**Scaling problem?** No. Nothing is full there, and it's strange that all fail in the same second.

**What you check.** What does the health check test? It asks the database too, and the database is slow. So all servers fail at the same time ([chapter 15](#15-health-checks-avoid-dead-servers)).

**What to do.** Test only the app server itself. Watch the database separately.

**Solved?** The next time the database is slow, the pages that don't need it still work.

### From the sign to the cause

| What you see | Look here first |
| --- | --- |
| CPU full, slow when traffic is high | Scale this part, or make its work less |
| CPU idle, slow pages | What do they wait for? Query, connection, partner, lock |
| More servers, same throughput | The part behind them |
| Slow since a certain day | The change of that day |
| Slow at the same minute | A job, or entries that expire together |
| One server busy, others idle | How the work is shared |
| Good average, angry customers | p99 |
| Memory only grows | A leak |

## 37. Design interview: the 45 minutes

"Design an online shop." You have 45 minutes and an empty whiteboard. Use the same way of thinking, only faster.

| Time | Step | What you do |
| --- | --- | --- |
| 5 min | **Questions** | What must it do? How many users? What may never be lost? What may be old? |
| 5 min | **Numbers** | Requests per second on average and at the peak. Data per year |
| 5 min | **API and data** | Two or three requests, and the most important tables |
| 10 min | **Simple design** | Load balancer, app servers, one database with a standby. Follow one request through it |
| 15 min | **Let it grow** | "What is full first?" Repair it, say the disadvantage, and go on to the next |
| 5 min | **Summary** | The weakest point, and what you would do at ten times the traffic |

What the system must do is called its **functional requirements**: show products, take orders. How well it must do it is called the **non-functional requirements**: how fast, how many users, how much downtime. The second group decides the design:

| You ask | If the answer is ... | Then ... |
| --- | --- | --- |
| How many users a day? | 50,000 | One server and a spare are enough |
| More reading or writing? | 400 reads for each write | Cache and replicas, no shards |
| What may never be lost? | Orders | A synchronous standby |
| What may be old? | Product pages, some seconds | A cache with a TTL |
| Where are the customers? | On two continents | CDN first |

For "API and data", this is enough:

```text
GET  /products/7
POST /orders      { "items": [ { "product": 7, "amount": 1 } ] }

products (id, name, price)              stock (product, amount)
orders   (id, customer, status, time)   order_items (order, product, amount, price)
```

Don't draw all boxes in the first minute. If you start small and let the design grow, the interviewer sees that you know **why** each box is there.

### Say a decision in four parts

> "I would add **read replicas**, *because* there are 400 page views for each order, and the database is 90% busy with reading. *The disadvantage* is that a page can be a little old, so checkout reads from the primary. *I would decide differently* if writing were the problem, because replicas don't help there."

What you do, why, what it costs, and what would change your mind. This works for every part in this guide.

### If it isn't a shop

The parts are the same. Only the part that is full first changes. So ask: is it mostly reading, writing or sending big files? And what must never be wrong?

| System | What is special | What is full first | First help |
| --- | --- | --- | --- |
| Short links | Almost only reading, tiny rows | Database, reading | Cache |
| Chat | Very many small writes | Database, writing | Split by conversation |
| Photos | Big files | Internet line, disk space | CDN, storage for files |
| Sensors | Almost only writing | Database, writing | Save many values together |
| Seat booking | Few requests, but for the same seat | Often nothing | One database that decides |

**Example: a photo service.** We assume 1 million uploads and 100 million views a day, and 200 KB for each view.

1. **Uploads:** 1 million ÷ 100,000 seconds = 10 per second, and 50 at the peak.
2. **Views:** 1,000 per second, and 5,000 at the peak.
3. **Line:** 5,000 × 200 KB = 1 GB per second. That's 8 Gbit per second.

Here, the internet line is full first, and not the CPU. The photos go to a storage for files and a CDN. The database keeps only one small row for each photo. Making small versions of a photo is slow, so a worker does it later, from a queue.

### Check your understanding

**Check yourself 35.** In the middle, the interviewer says: "Now it's 100 times bigger." What do you do first? [Answer](#answers-to-chapters-29-to-37)

## 38. Preparing for the interview

Answer aloud first. Then compare.

### What separates the levels

The question: **"Our shop is slow. What do you do?"**

- **A basic answer:** "I add servers and a cache."
- **A senior answer:** "First I look at what is full. If the CPU is full and the traffic grew, I scale that part. If nothing is full, I look for what the pages wait for. Then I change one thing and measure again."
- **A staff answer** adds how to see it earlier: which numbers are watched, which goal the team has, and how changes are released step by step.
- **A principal or architect answer** adds the next two years: what will be full next, what it costs in money and people, and what the company should **not** build yet.

### Say it in one minute

**Vertical or horizontal scaling?**

"Vertical means a bigger machine. The program doesn't change, so I start there. But it's still one machine: if it fails, everything stops. Horizontal means more machines. It also protects against a failure. For that, the servers must be stateless, and I need a load balancer. App servers I scale out early. The database I scale up as long as I can, because splitting data is hard."

- Follow-up: "What makes a server stateless?" Sessions, files and jobs are somewhere else.
- See chapters [7](#7-vertical-scaling-a-bigger-server), [9](#9-cache-server-survive-a-restart) and [11](#11-horizontal-scaling-more-app-servers).

**The CPU is idle, but the pages are slow. What now?**

"Then it isn't a scaling problem. The pages wait for something. I take one slow page and look where its time goes: a slow query, no free connection, a slow partner or a lock. A bigger server would change nothing."

- Follow-up: "How many requests can 10 connections handle?" 10 ÷ the time of a query. With 0.4 seconds, that's 25 per second.
- See chapters [2](#2-capacity-what-can-one-server-do) and [5](#5-diagnosis-is-it-a-scaling-problem).

**The database is full. What do you do?**

"First I make the worst queries faster. Then I ask: reading or writing? For reading, I add a cache and read replicas. The disadvantage is old data. For writing, I take a bigger machine, do work later with a queue, and split the data last."

- Follow-up: "Why last?" Questions over all shards, no simple transactions, and data must move.
- See chapters [22](#22-database-full-four-ways-to-help-it) to [30](#30-sharding-split-the-data).

**What is the difference between a forward and a reverse proxy?**

"Both stand in the middle. The reverse proxy stands in front of our servers and is set up by us: encryption, caching, load balancing. The client doesn't notice it. The forward proxy stands in front of those who ask: one known address, and rules for outgoing calls."

- Follow-up: "Is a load balancer a reverse proxy?" For HTTP, yes, with one special job.
- See chapters [12](#12-reverse-proxy-a-helper-for-the-servers) and [17](#17-forward-proxy-for-outgoing-calls).

**Explain consistent hashing.**

"I have several cache servers, and must know which one has a key. `hash % n` works until n changes. Then most keys move, and the database gets all the misses. With consistent hashing, servers and keys get places on a ring, and a key belongs to the next server clockwise. A new server takes only the keys just before it. Each server gets many places, so that the shares are equal and a failed server's keys go to different neighbours."

- Follow-up: "What doesn't it solve?" One very popular key is still on one server.
- See chapters [27](#27-hashing-find-a-server-without-a-list) and [28](#28-consistent-hashing-move-only-a-few-keys).

**Follow one page through your design.**

"Anna opens a product page. The pictures come from the CDN. The page goes to the load balancer, and it picks a healthy app server. The app server asks the cache for the product. If it's missing, it asks a read replica and stores the answer. If she buys, the order goes to the primary, and a standby confirms it. The mail goes into a queue, so she doesn't wait for it."

- Follow-up: "What can fail without an error for Anna?" A mail worker, a standby, or an app server that the health check has already removed.
- See [chapter 35](#35-finished-design-the-reason-for-each-part).

### Questions to practise

**1. You double the app servers, and the throughput stays the same. Why?** *They test the word "bottleneck".*

- Something behind them is full, usually the database.
- Follow-up: how do you prove it? App servers idle, database at its limit of cores or connections.
- See [chapter 21](#21-bottleneck-when-more-servers-dont-help).

**2. What does a load balancer do when a server dies?** *They want the health check, and the time until it notices.*

- It checks each server every few seconds, and stops sending after some failures. Until then, some requests fail.
- Follow-up: what should the check test? Only the server itself, because all servers share the database.
- Follow-up: how many servers do you need? The peak at 70% busy, plus one.
- See [chapter 15](#15-health-checks-avoid-dead-servers).

**3. The primary database dies in the evening. What happens?** *They test failover from start to end.*

- A majority decides that it's dead. The old one is stopped, the standby takes over, and the app servers connect again. For some seconds or minutes, nobody can order.
- Follow-up: what is lost? With synchronous replication, nothing that was confirmed. With asynchronous, the last moments.
- See [chapter 19](#19-database-standby-a-second-copy).

**4. How do you keep a cache correct?** *They want to hear that you can't fully guarantee it.*

- Delete on change, plus a TTL. Never charge a price from the cache.
- Follow-up: you deleted the entry, and the old price is back. Why? A replica that was behind filled the cache again. The TTL limits how long it stays.
- Follow-up: a popular entry expires. What happens? A stampede. Let one ask, and the others wait.
- See [chapter 26](#26-cache-problems-old-data-and-a-rush).

**5. What is eventual consistency, and when is it fine?** *They want examples too.*

- Copies can differ for a while, and become equal when changes stop. Fine for reviews and product pages, but not for the last item in stock.
- Follow-up: what does CAP say? When the network between copies is broken, refuse, or risk an old answer.
- See [chapter 24](#24-consistency-who-sees-a-change-and-when).

**6. How do you choose a shard key?** *They test if you think of hot keys and of your questions.*

- Many values, even work, and known in almost every question. Test it with real data.
- Follow-up: one customer is huge. Give it its own shard, or split its key.
- See [chapter 30](#30-sharding-split-the-data).

**7. When do you use a queue, and when not?** *They want both sides.*

- For work that may happen later, and to make a peak flat. Not when the customer needs the result now.
- Follow-up: what do you watch? The age of the oldest message.
- Follow-up: the same message comes twice. What happens? Nothing bad, if the work is idempotent.
- See [chapter 29](#29-message-queue-do-slow-work-later).

**8. Estimate the storage for photos:** 1 million uploads a day, 2 MB each, kept for 3 years. *They look at your method.*

- 2 TB a day, about 730 TB a year, about 2.2 PB in three years, for one copy.
- Follow-up: how do you make it cheaper? Smaller versions, cheaper storage for old photos, deleting.
- See [chapter 3](#3-traffic-from-visitors-to-requests).

### Scenarios

**1. The flash sale.** *Senior.* At noon, 500 bicycles are sold at half price. You expect 50 times the normal traffic for ten minutes.

- Start the app servers **before** noon. Autoscaling is too slow.
- Pictures come from the CDN, and the product page from the cache.
- The hard part is one row: the stock of this bicycle. All buyers want to change it. Let only a limited number of customers into the checkout at a time, and show "sold out" as early as possible.
- See chapters [18](#18-autoscaling-servers-come-and-go), [20](#20-cdn-when-the-internet-line-is-full), [25](#25-product-cache-dont-ask-twice) and [32](#32-rate-limiting-stop-unwanted-traffic).

**2. Three teams, one database.** *Staff.* Every Monday, a report of the marketing team makes the checkout slow.

- Today: run the report on a read replica, with a time limit.
- Later: write down who reads which table, and give each table one owner. Offer the others a copy, agree on a date, and then take their access away. One table at a time.
- Prevent it: each team gets its own database user, with a time limit for queries.
- Follow-up: "Marketing says that its data may not be a day old." Ask how old it may be. A replica is usually only seconds behind.
- Don't split the program only because of this report.
- See chapters [23](#23-read-replicas-copies-that-answer-reads), [29](#29-message-queue-do-slow-work-later) and [33](#33-api-gateway-one-entrance-many-services).

**3. "We need two active regions."** *Architect.* The board read about a big outage.

- Ask: what does one hour without the shop cost? How much data may we lose? Which laws say where the data must stay?
- Compare the three levels with their price for a year, including people and practice.
- A good answer can be "no": several zones, a passive second region, and a test every three months.
- See [chapter 34](#34-several-regions-lose-a-whole-location).

**4. "We grow five times next year."** *Architect.* Today: 100,000 visitors a day, one app server with 8 cores, one database with 16. The board asks what to build.

- Calculate: 500,000 visitors are about 580 pages per second at the peak. That's 12 busy cores for the program, and 3 for the database.
- Build now: four app servers, a load balancer, a standby and tested backups.
- Don't build: shards, replicas or several services. The database is only 18% busy.
- Say when you would decide again: "When the database is 60% busy at the peak, we start with a cache."
- Follow-up: "A director wants microservices now." Ask which problem of the teams they solve. Copies of the program already solve the load.
- See chapters [3](#3-traffic-from-visitors-to-requests), [15](#15-health-checks-avoid-dead-servers) and [22](#22-database-full-four-ways-to-help-it).

### From your own work

- Tell the story of a system that you know: how did it start, what was full first, what did you add, and what did it cost?
- Think of a problem where more servers didn't help. What was the real cause?

## 39. Answers

Each answer first gives the result, and then the reason.

### Answers to chapters 2 to 5

1. **800 per second.** 8 cores ÷ 0.010 s. The 90 ms of waiting don't use the processor. (The database may allow less.)
2. **About 2,000 per second, and 10,000 at the peak.** 10 million × 20 = 200 million a day, divided by about 100,000 seconds.
3. **Most pages got a little faster, and a few got much slower.** So the average fell, and p99 rose. The customers with the slow pages write to support.
4. **It won't help.** The database is full, and the app server is idle. More app servers send even more work to the database. Look at the queries first.

### Answers to chapters 6 to 11

5. **Start with one server.** Three machines cost more, need more work and have more ways to fail. Do prepare two cheap things: backups, and sessions outside the program's memory. Then the later steps are easy.
6. **It won't help.** At 20% busy, nobody waits for a core. The page waits for the query, so make the query faster.
7. **How many questions the page asks.** Each one now makes a trip over the network. If the page asks 200 small questions of 0.6 ms each, that's the 120 ms. Ask for everything with one or two queries.
8. **It's state on the app server.** With a second server, the photo is only on one of them. When the server is replaced, the photo is gone. Put it into object storage.
9. **About 99.5%.** You multiply 0.999 five times. That's about 3.6 hours a month, although each service alone is down only 43 minutes.
10. **Every customer gets two mails,** because the job runs on both servers. Let only one machine run it. Or let the servers agree through the database: who writes "I do it tonight" first, does it.

### Answers to chapters 12 to 20

11. **It depends.** It's common inside a private network, and it's simpler. But everybody who gets into this network can then read passwords and addresses. If you handle payments or health data, encrypt the second connection too.
12. **Layer 4 chooses once for each connection.** There is only one connection, so all requests go to one server. Use layer 7, or let the client open connections to all servers.
13. **It gets all new requests at once,** because it has the fewest open ones. And it's still slow. Let it answer "healthy" only when it's ready, or raise its share slowly. This is called **slow start**.
14. **About 30 seconds,** plus the time that the last check waits for an answer.
15. **Their browsers and networks remember the old address** until the TTL ends, and some even longer. Make the TTL short some days before. Let both load balancers run, and switch the old one off when no requests arrive any more.
16. **All five hundred people have one address for us.** Ten people with one wrong password each look like one attacker, and we block the whole company. Count wrong passwords for each account, too.
17. **At 90%, customers already wait** ([chapter 4](#4-latency-why-a-busy-server-is-slow)). And the new server needs some more minutes to start. Use a lower number, such as 40 to 60%.
18. **About one order: the one from the last second.** Its customer has a confirmation, and we don't know the order. If this isn't acceptable, use synchronous replication.
19. **Browsers and the CDN keep the old file** for as long as the header allowed it. You can delete it from the CDN, but not from the browsers. Next time, use a new file name.

### Answers to chapters 21 to 28

20. **Four,** if you look only at the load: 4 × 500 = 2,000, and the database stops at 1,800. With a spare one, five. More don't help.
21. **No.** Both help with reading, and this is writing: 100,000 values per second. Combine many values into one write, use a bigger machine, or split the data.
22. **It won't help.** Every write goes to the primary and to every replica. For writing, you need fewer or combined writes, a bigger primary, or shards.
23. **The balance: strong,** or money is paid out twice. **Likes: eventual.** **The draft: read your own writes,** because only you look at it.
24. **Its work doubles.** The misses grow from 10% to 20%, and every miss is a query. Always look at the misses.
25. **Every page now needs the database, and it's too slow.** The requests stop with a timeout before they can store an answer. So the cache stays empty, and customers press "reload". Let in fewer requests, fill the cache with the popular products first, and then let in more requests step by step.
26. **With three servers, B:** 67 divided by 3 is 22, and 1 remains. **With four servers, D:** 67 divided by 4 is 16, and 3 remains. So it moves.
27. **The pump (37) and the bell (52) move to A.** They belong to C. They walk on, and meet A at 78. Nothing else moves.

### Answers to chapters 29 to 37

28. **The line grows forever:** 10 more messages every second, and 864,000 after a day. A queue helps with a peak. It doesn't help when the average is too much. Add workers.
29. **The shard with this firm is overloaded.** The firm is a hot key. Give it a shard of its own, or add a second value to its key, such as the department.
30. **50 a minute is less than one per second.** Any database can do that. Bookings must not overlap, so rows must change together. SQL is the better choice.
31. **The whole university has one address,** so it has one limit. Count by account for people who are logged in. Give unknown addresses a higher limit. On the login page, count the wrong passwords for each **account**.
32. **"What is full?"** If it's the CPU, more copies of the monolith help. If it's a query, a split doesn't make it faster. Splitting solves problems between teams.
33. **"What does one hour without the shop cost?"** and **"May every order become slower?"** No lost data means that every order waits for the other region.
34. **Almost all of them.** 50,000 visitors are about 58 pages per second, and one server with 4 cores can do that. Keep what protects you from a failure: a second app server with a load balancer, a standby and backups. Keep the sessions outside the app servers, for example in the database.
35. **Ask what is 100 times bigger:** visitors, orders or data. Calculate again. Then find the part that is full first, and repair only that one.

## 40. Brush up

### The way of thinking

1. Traffic grows, or customers complain. Write down the numbers.
2. **What is full?** CPU, memory, disk, network, connections, database.
3. **Nothing is full, and it's slow?** Not a scaling problem. Find out what the pages wait for.
4. Change one thing. **Did it help?** If not, go back to 2. If yes, stop.

### The story in one minute

A cheap server gets slow because the CPU is full: a **bigger server**. Then the memory is full: the **database** gets its own machine. A restart logs everybody out: sessions go to a **cache server**. The server dies: a **second app server**, with a **load balancer** and **health checks**, and a second load balancer. The database gets a **standby**. The internet line is full: a **CDN**. More app servers don't help any more: the **database** is the bottleneck. It's full with reading: **read replicas** and a **product cache**, on several servers with **consistent hashing**. "Buy" waits for a mail: a **queue**. The primary database is full with writing: **sharding**. One client takes too much: a **rate limit**.

### Numbers

- **Capacity = places ÷ time for each request.** 4 cores ÷ 0.025 s = 160 per second. 10 connections ÷ 0.4 s = 25 per second. ([2](#2-capacity-what-can-one-server-do))
- Requests per second = visitors × pages ÷ 100,000. Peak = average × 5 (our assumption). ([3](#3-traffic-from-visitors-to-requests))
- Servers = peak ÷ (capacity of one × 0.7), rounded up, plus one. ([4](#4-latency-why-a-busy-server-is-slow), [15](#15-health-checks-avoid-dead-servers))
- 99.9% = 43 minutes down in 30 days. 99.99% = 4 minutes. In a row: multiply. ([10](#10-availability-when-one-machine-dies))
- Line: requests per second × bytes × 8 = bits per second. ([20](#20-cdn-when-the-internet-line-is-full))

### Definitions: load and failure

- **Latency:** how long one customer waits. **Throughput:** finished requests per second. ([2](#2-capacity-what-can-one-server-do))
- **p99:** 99 of 100 requests took this long or less. **SLO:** a goal, such as "99% under 300 ms". ([4](#4-latency-why-a-busy-server-is-slow))
- **Bottleneck:** the part that limits the whole system. ([21](#21-bottleneck-when-more-servers-dont-help))
- **Vertical scaling:** a bigger machine. **Horizontal:** more machines. ([7](#7-vertical-scaling-a-bigger-server), [11](#11-horizontal-scaling-more-app-servers))
- **Stateless:** the server keeps nothing important about a customer. ([9](#9-cache-server-survive-a-restart))
- **Single point of failure:** a part without a second copy. ([10](#10-availability-when-one-machine-dies))
- **Autoscaling:** servers are added and removed by a rule. Too slow for a sudden rush. ([18](#18-autoscaling-servers-come-and-go))

### Definitions: the entrance

- **Reverse proxy:** stands in front of servers. **Forward proxy:** stands in front of those who ask. ([12](#12-reverse-proxy-a-helper-for-the-servers), [17](#17-forward-proxy-for-outgoing-calls))
- **Load balancer:** which copy? **API gateway:** which service, and may this client ask? ([13](#13-load-balancer-share-the-requests), [33](#33-api-gateway-one-entrance-many-services))
- **Layer 4:** chooses for each connection. **Layer 7:** for each request. ([13](#13-load-balancer-share-the-requests))
- **Round robin** shares the number of requests, **least connections** the work. ([14](#14-balancing-algorithms-who-gets-the-next))
- **Health check:** is this server itself OK? Don't test what all servers share. Time to notice: interval × failures. ([15](#15-health-checks-avoid-dead-servers))
- **Failover:** the second machine takes over. **Active and active:** each must be able to carry everything. ([16](#16-failover-two-load-balancers))
- **Sticky session:** a customer always goes to the same server. The work is shared badly. ([14](#14-balancing-algorithms-who-gets-the-next))
- **Zone:** a data centre with its own power. **Region:** a group of zones in one area. ([34](#34-several-regions-lose-a-whole-location))
- **Token bucket:** short bursts are fine, more than the limit for long isn't. Status 429. ([32](#32-rate-limiting-stop-unwanted-traffic))

### Definitions: data

- **Standby:** a copy that waits. **Read replica:** a copy that answers reads. **Backup:** an older state, from before a mistake. ([19](#19-database-standby-a-second-copy), [23](#23-read-replicas-copies-that-answer-reads))
- **Synchronous:** confirm after the copy has it. **Asynchronous:** confirm at once, and the last moments can be lost. ([19](#19-database-standby-a-second-copy))
- **RPO:** how much data we may lose. **RTO:** how long until we work again. **Split brain:** two primaries. ([19](#19-database-standby-a-second-copy))
- **Replication lag:** how far a replica is behind. ([23](#23-read-replicas-copies-that-answer-reads))
- **Strong consistency:** after a change, everybody sees it. **Eventual:** copies become equal when changes stop. **CAP:** if the network between copies is broken, refuse, or risk an old answer. ([24](#24-consistency-who-sees-a-change-and-when))
- **Read your own writes:** after a change, read your own data from the primary. ([24](#24-consistency-who-sees-a-change-and-when))
- **Cache-aside:** first the cache, then the database, then store. **LRU:** the longest unused leaves first. **TTL:** how long an entry lives. **Stampede:** everybody asks for the same missing entry. ([25](#25-product-cache-dont-ask-twice), [26](#26-cache-problems-old-data-and-a-rush))
- **`hash % n`:** when n changes, most keys move. ([27](#27-hashing-find-a-server-without-a-list))
- **Consistent hashing:** servers and keys on a ring, and the next server clockwise has the key. A change moves only a few keys. **Virtual nodes:** many places for each server. ([28](#28-consistent-hashing-move-only-a-few-keys))
- **CDN:** copies of files near the customers. New version, new file name. ([20](#20-cdn-when-the-internet-line-is-full))
- **Sharding:** each database has different rows. **Shard key:** decides who has a row. **Hot key:** one value with too much traffic. ([30](#30-sharding-split-the-data))
- **Queue:** work happens later. It makes a peak flat, and doesn't make work faster. **Idempotent:** doing it twice has the same result as once. ([29](#29-message-queue-do-slow-work-later))
- **SQL:** many different questions, and rows that change together. **NoSQL:** few known questions, by key, with a lot of traffic. ([31](#31-sql-or-nosql-choose-by-the-questions))

### Each part: when, and what it costs

| Part | Add it when | Disadvantage |
| --- | --- | --- |
| Second app server | One is full, or must not fail alone | Servers must be stateless |
| Cache | The same reads come again and again | Old answers. The database gets everything if it fails |
| Read replicas | The database is full with reading | A little behind. No help with writing |
| Queue | The customer doesn't need to wait | Work comes later, and sometimes twice |
| Shards | The database is full with writing | Questions over all shards, hard to change |
| CDN | The line is full, or customers are far away | Old files |
| API gateway | There are several services | One more part that can fail |
| Second region | The business can't accept losing an area | Money, and data that is seconds behind |

### Easy to mix up

| These two | The difference |
| --- | --- |
| CPU full and slow page | A page can be slow while the CPU is idle ([5](#5-diagnosis-is-it-a-scaling-problem)) |
| Replication and sharding | Every copy has all rows, or each has different ones ([30](#30-sharding-split-the-data)) |
| Standby and backup | The newest state, also with the mistake, or an older one ([19](#19-database-standby-a-second-copy)) |
| Cache and read replica | Some answers for some time, or all data, a little behind ([25](#25-product-cache-dont-ask-twice)) |
| More copies and more services | Help with load, or help the teams ([33](#33-api-gateway-one-entrance-many-services)) |

### What happens if ...

- **... an app server dies?** Some errors until the health check notices. The others must carry the peak. ([15](#15-health-checks-avoid-dead-servers))
- **... the primary dies?** The standby takes over. ([19](#19-database-standby-a-second-copy))
- **... the cache dies?** The database gets all the work at once. ([26](#26-cache-problems-old-data-and-a-rush))
- **... a partner gets slow?** Connections run out, although all CPUs are idle. ([36](#case-4-nobody-can-log-in-and-all-cpus-are-idle))
- **... the interviewer asks "why?"** What, why, the disadvantage, and what would change your mind. ([37](#say-a-decision-in-four-parts))

## 41. Sources

- Load and failure: Google SRE book, [service level objectives](https://sre.google/sre-book/service-level-objectives/) and [availability table](https://sre.google/sre-book/availability-table/); [Stack Overflow's servers in 2016](https://nickcraver.com/blog/2016/02/17/stack-overflow-the-architecture-2016-edition/); [Amazon EC2 U7i](https://aws.amazon.com/ec2/instance-types/u7i/)
- The entrance: MDN, [proxy servers and tunneling](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Proxy_servers_and_tunneling); nginx, [proxy module](https://nginx.org/en/docs/http/ngx_http_proxy_module.html) and [upstream module](https://nginx.org/en/docs/http/ngx_http_upstream_module.html); AWS, [health checks](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/target-group-health-checks.html); YARP, [health checks](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/dests-health-checks)
- Data: PostgreSQL, [standby servers](https://www.postgresql.org/docs/current/warm-standby.html); Werner Vogels, [Eventually Consistent](https://www.allthingsdistributed.com/2008/12/eventually_consistent.html); Eric Brewer, [CAP twelve years later](https://www.infoq.com/articles/cap-twelve-years-later-how-the-rules-have-changed/); [consistent hashing](https://en.wikipedia.org/wiki/Consistent_hashing); [Cassandra's ring](https://cassandra.apache.org/doc/latest/cassandra/architecture/dynamo.html); [Redis Cluster](https://redis.io/docs/latest/operate/oss_and_stack/reference/cluster-spec/); [HybridCache](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid); [HTTP caching](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Caching); [Steam's caching incident](https://store.steampowered.com/oldnews/19852); Azure, [sharding pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/sharding)

**How the examples were run.** Each program is one C# file in the folder `examples`, run with `dotnet run file.cs` on the .NET 10 SDK on Windows. The capacity test, the two slow pages, the restart, the proxies, both load balancers and the health checks used real web servers on one computer with 4 cores, with [YARP](https://github.com/dotnet/yarp) 2.3.0 as the load balancer. In the test of the two slow pages, a waiting time stands in for the slow query. There was no real database. The others are calculations and simulations with fixed random numbers. Your measured times will differ.

**What wasn't run.** No cloud, no real database replication, no Redis, CDN or message queue. The replica, the shards and the waiting mails are models. They show the effect, and leave out much of what happens in real systems.

**What is opinion.** The numbers of the shop, the order of its growth, the 45-minute plan and everything marked as a recommendation. This guide was written with the help of Claude, an AI assistant.
