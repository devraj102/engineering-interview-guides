# Load balancers, reverse proxies and API gateways

*Small lessons, one idea at a time: what stands in front of your servers, and what happens when it goes wrong*

Last updated: 24 December 2026

The shop runs on one server, and customers type its address. Then a second server arrives. Which address do customers type now? Who decides where each request goes? What happens when one server dies, or you want to update it? Something has to stand in front. This guide is about that something.

You should know what an HTTP request is, and what a web server does with it. The experiments use C# and [YARP](https://github.com/dotnet/yarp), Microsoft's reverse proxy library. The ideas hold for any proxy, for example nginx, HAProxy, Envoy or a cloud load balancer.

**How sure is a statement?** A link beside a sentence leads to a source. Printed output comes from real runs on one Windows computer. The run in lesson 4 is a simulation: it models servers. **Recommendation** means engineering judgment, and good engineers may disagree.

Before a result, you are asked to predict it. Take a moment to do it. Coming back before an interview? Go to [Brush up](#18-brush-up). It takes about 10 minutes.

<!-- toc -->

- [1. Why put something in front](#1-why-put-something-in-front)
- [2. A reverse proxy](#2-a-reverse-proxy)
- [3. Layer 4 or layer 7](#3-layer-4-or-layer-7)
  - [Experiment 1: one client, two kinds of balancer](#experiment-1-one-client-two-kinds-of-balancer)
- [4. Choosing a server](#4-choosing-a-server)
  - [Experiment 2: four rules, the same requests](#experiment-2-four-rules-the-same-requests)
- [5. Health checks](#5-health-checks)
  - [Experiment 3: one server dies](#experiment-3-one-server-dies)
- [6. The check that takes everything down](#6-the-check-that-takes-everything-down)
  - [Experiment 4: a database fails](#experiment-4-a-database-fails)
- [7. Removing a server without errors](#7-removing-a-server-without-errors)
- [8. What the server can see](#8-what-the-server-can-see)
  - [Experiment 5: two lies](#experiment-5-two-lies)
- [9. Time limits at the proxy](#9-time-limits-at-the-proxy)
  - [Experiment 6: the answer that never arrives](#experiment-6-the-answer-that-never-arrives)
- [10. The balancer can die too](#10-the-balancer-can-die-too)
- [11. DNS](#11-dns)
- [12. A content delivery network](#12-a-content-delivery-network)
- [13. The API gateway](#13-the-api-gateway)
- [14. The front door of the shop](#14-the-front-door-of-the-shop)
- [15. Problems from production](#15-problems-from-production)
  - [Problem 1: one server is busy and the others idle](#problem-1-one-server-is-busy-and-the-others-idle)
  - [Problem 2: the whole site is down, the database is just slow](#problem-2-the-whole-site-is-down-the-database-is-just-slow)
  - [Problem 3: a few 502 errors on every release](#problem-3-a-few-502-errors-on-every-release)
  - [Problem 4: customers were charged twice after errors](#problem-4-customers-were-charged-twice-after-errors)
  - [Problem 5: all users look like one user](#problem-5-all-users-look-like-one-user)
  - [From the sign to the cause](#from-the-sign-to-the-cause)
- [16. Preparing for the interview](#16-preparing-for-the-interview)
  - [What separates the levels](#what-separates-the-levels)
  - [Say it in one minute](#say-it-in-one-minute)
  - [Questions to practise](#questions-to-practise)
  - [Scenarios](#scenarios)
- [17. Answers](#17-answers)
- [18. Brush up](#18-brush-up)
  - [Easy to mix up](#easy-to-mix-up)
  - [What happens if ...](#what-happens-if-)
- [19. Sources](#19-sources)

<!-- /toc -->

## 1. Why put something in front

With one server, a customer talks to it directly. That breaks in four ways:

- A second server has a second address. Customers can't choose.
- While you update the server, the shop is down.
- A dead server still gets requests.
- Every server must handle certificates, attacks and slow clients itself.

One thing in front solves all four. Customers know **one address**. Behind it, servers come and go.

The thing in front can have three names, for three jobs:

| Name | Its main job |
| --- | --- |
| **Reverse proxy** | Receives requests for servers, and passes them on |
| **Load balancer** | Spreads requests over several copies of a server |
| **API gateway** | One entry for many different services, with rules that they share |

The borders are not sharp. One product often does all three. So think in jobs, not in product names.

### Check your understanding

**Check yourself 1.** You have one server and no plan for a second. Is there still a reason to put a reverse proxy in front?

[Answer](#answers-to-lesson-1)

## 2. A reverse proxy

A **proxy** stands between two parties and speaks for one of them. A company proxy stands in front of **employees** and fetches web pages for them: a **forward proxy**. A **reverse proxy** stands in front of **servers**. The customer thinks it is the shop.

What happens to one request?

```mermaid
sequenceDiagram
  participant C as customer
  participant P as reverse proxy
  participant S as app server
  C->>P: connect, agree on encryption (TLS)
  C->>P: GET /products
  Note over P: pick a healthy server
  P->>S: GET /products, over an open connection
  S-->>P: 200 and the body
  P-->>C: 200 and the body
  Note over P: write a log line and count it
```

*There are two connections, not one. The proxy ends the first and starts the second.*

Because the proxy ends the customer's connection, it can do things on the way: decrypt once for all servers, keep slow customers away from the servers (if it collects the whole request first), compress answers, cache them, and add headers. Because there is a second connection, it can keep connections to the servers open and reuse them.

The price: one more hop, one more thing to run and to update, and a part that **everything** passes through.

### Check your understanding

**Check yourself 2.** A customer on a slow phone uploads a picture for 30 seconds. Why is it better that a proxy takes the upload first?

[Answer](#answers-to-lesson-2)

## 3. Layer 4 or layer 7

A load balancer can look at more or less of what passes. Network people number the levels:

- **Layer 4** is the transport level: TCP connections (and UDP, which this guide leaves aside). The balancer sees addresses and ports, picks a server **once per connection**, and copies bytes.
- **Layer 7** is the application level: HTTP. The balancer reads each **request**: its path, headers and cookies. It picks a server per request.

What difference does that make?

### Experiment 1: one client, two kinds of balancer

**Objective.** See what "once per connection" means.

Two servers, A and B. In front of them, first a tiny layer 4 forwarder:

```csharp
static string StartTcpForwarder(params Uri[] servers)
{
    var listener = new TcpListener(IPAddress.Loopback, 0);
    listener.Start();
    int next = 0;
    _ = Task.Run(async () =>
    {
        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            var target = servers[next++ % servers.Length];   // per connection
            _ = Forward(client, target);
        }
    });
    return $"http://{listener.LocalEndpoint}";
}

static async Task Forward(TcpClient client, Uri target)
{
    using var _ = client;
    using var server = new TcpClient();
    await server.ConnectAsync(target.Host, target.Port);
    var one = client.GetStream();
    var two = server.GetStream();
    await Task.WhenAny(one.CopyToAsync(two), two.CopyToAsync(one));
}
```

And second, YARP, which works at layer 7:

```csharp
var cluster = new ClusterConfig
{
    ClusterId = "shop",
    LoadBalancingPolicy = "RoundRobin",
    Destinations = servers.ToDictionary(
        s => s, s => new DestinationConfig { Address = s }),
};
```

**Predict.** One client sends six requests over the connection that it keeps open. Which servers answer through each?

**Observe.**

```text
layer 4, one client:   A A A A A A
layer 7, one client:   A B A B A B
layer 4, new client:   B B B B B B
```

**Explain.** An HTTP client reuses its connection. Layer 4 chose a server when it was opened, so all six went to A, and a new client got B for all six. Layer 7 chose for every request.

**Apply.** This matters most for HTTP/2 and gRPC, where one connection carries many requests at once. Behind a layer 4 balancer, one busy client can load one server while the others idle. A layer 7 balancer [spreads the streams of one connection](https://grpc.io/blog/grpc-load-balancing/). A WebSocket or one long stream still stays on its server.

In **client-side balancing**, each client holds the server list and picks: no extra hop, but every client needs a current list.

| | Layer 4 | Layer 7 |
| --- | --- | --- |
| Can do | Any TCP protocol, very fast | Route by path, change headers, retry, cache |
| Encryption | Can pass it through unopened | Must open it |

Use layer 4 for protocols that aren't HTTP, or when the traffic must stay encrypted up to the server. Use layer 7 for web applications and APIs.

### Check your understanding

**Check yourself 3.** After a restart, one of four gRPC servers gets no traffic for hours, although all are healthy. The balancer works at layer 4. Why?

[Answer](#answers-to-lesson-3)

## 4. Choosing a server

The balancer has four servers. Which one gets the next request?

- **Random**: any of them.
- **Round robin**: one after another, in turn.
- **Least busy** ("least connections"): the one with the fewest requests in progress.
- **Best of two random**: pick two at random, and take the less busy one. It is [YARP's default](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/load-balancing).

Does it matter? All requests are not equal. Some are quick and some are slow.

### Experiment 2: four rules, the same requests

**Objective.** Compare the rules when a few requests are slow. A server here does one request at a time, like work that needs a whole processor core. "p99" is the time that 99 of 100 requests don't exceed.

Requests arrive at random moments, and every rule gets the same ones. This is the part that differs:

```csharp
int server = rule switch
{
    "random" => picks.Next(4),
    "round robin" => n % 4,
    "least busy" => Least(queues, [0, 1, 2, 3]),
    _ => BestOfTwo(queues, picks),
};
double start = queues[server].Count > 0 ? queues[server][^1] : now;
queues[server].Add(start + work);
times.Add(start + work - now);
```

```csharp
static int BestOfTwo(List<double>[] queues, Random picks)
{
    int first = picks.Next(4);
    int second = (first + 1 + picks.Next(3)) % 4;    // a different one
    return Least(queues, [first, second]);
}

static int Least(List<double>[] queues, int[] candidates) =>
    candidates.MinBy(i => queues[i].Count);
```

**Predict.** Round robin gives every server the same number of requests. Is that the fairest, and also the fastest?

**Observe.** This is a simulation, so the numbers are the same every time.

```text
random               average  143 ms   p99  750 ms
round robin          average  125 ms   p99  726 ms
least busy           average   43 ms   p99  313 ms
best of two random   average   58 ms   p99  391 ms
```

**Explain.** Round robin shares the **number** of requests, not the **work**. A server that got a 200 ms request still gets its turn, and requests queue behind the slow one. "Least busy" looks at what each server has in progress, so it avoids the queue: the average falls from 125 ms to 43 ms. Looking at only two random servers gets much of that benefit, without asking all of them.

**Apply.** Use a rule that looks at load when request times differ a lot. Round robin is fine when they are alike. A balancer can only count what it sent itself, so with several balancers, "least busy" is a guess. Best of two copes well there, because they don't all rush to the same server.

Two more rules you will meet. **Weights** give a bigger server a bigger share. **Affinity**, or sticky sessions, sends a user back to the same server, recognised by a cookie that the balancer sets, or by the client's address, which puts a whole office on one server. Affinity helps a local cache, and hurts when that server dies or gets the heavy users.

### Check your understanding

**Check yourself 4.** A new server joins a pool that uses "least busy". It is empty, so it receives everything at once, before it has warmed up. What helps?

[Answer](#answers-to-lesson-4)


## 5. Health checks

A server crashes. The balancer doesn't know. What happens to its share of the requests?

A balancer can learn in two ways:

- An **active** check: the balancer asks each server regularly, for example `GET /health`.
- A **passive** check: it watches real requests, and counts failures.

### Experiment 3: one server dies

**Objective.** See how fast a dead server is noticed.

Two servers behind YARP, round robin. Then server B stops. The second run turns on an active check:

```csharp
HealthCheck = new HealthCheckConfig
{
    Active = new ActiveHealthCheckConfig
    {
        Enabled = checks,
        Interval = TimeSpan.FromSeconds(1),
        Timeout = TimeSpan.FromSeconds(0.5),
        Path = "/health",
        Policy = "ConsecutiveFailures",    // 2 failures in a row
    },
},
```

**Predict.** Without checks, what does a customer see? With a check every second, when do the errors stop?

**Observe.**

```text
-- no checks
both up:           B A B A B A
B has just died:   502 A 502 A 502 A
4 seconds later:   502 A 502 A 502 A
-- health check every second
both up:           A B A B A B
B has just died:   A 502 A 502 A A
4 seconds later:   A A A A A A
```

**Explain.** Without checks, every second request goes to the dead server and fails with **502** (bad gateway), and it stays so. With checks, some requests still fail: the balancer needs **two failed checks in a row** before it stops using B. Four seconds later, all requests go to A. How many fail before that differs from run to run.

**Apply.** Detection takes about **interval × threshold**. YARP's default is [a check every 15 seconds and 2 failures](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/dests-health-checks), so about half a minute. Shorter is faster, and also reacts to small hiccups. Passive checks react at the speed of real traffic. Health checks are **off** in YARP until you turn them on.

A classic cause of random 502 errors is a server that closes an idle connection sooner than the balancer does. [Keep the server's keep-alive longer](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/load-balancer-troubleshooting.html) than the balancer's idle time.

Requests that were on their way to the dead server still fail. A balancer can **retry** them on another server, but only safely for requests that may run twice.

| Status | From a proxy, it usually means |
| --- | --- |
| 502 Bad gateway | The server couldn't be reached, or sent a broken answer |
| 503 Service unavailable | No server is available, or overload |
| 504 Gateway timeout | The server took too long |

### Check your understanding

**Check yourself 5.** A check runs every 10 seconds and needs 3 failures. About how long can a dead server keep receiving requests?

[Answer](#answers-to-lesson-5)

## 6. The check that takes everything down

What should `/health` check? "Everything that the server needs" sounds careful. Try it.

### Experiment 4: a database fails

**Objective.** Products come from memory, orders need the database. Then the database fails.

```csharp
void Server(WebApplication app)
{
    app.MapGet("/health", () => Results.Ok());                 // shallow
    app.MapGet("/health-deep", () =>                           // deep
        databaseUp ? Results.Ok() : Results.StatusCode(503));
    app.MapGet("/products", () => "helmet, lock");
    app.MapGet("/orders", () =>
        databaseUp ? Results.Ok() : Results.StatusCode(500));
}
```

**Predict.** With the deep check, what happens to the product pages?

**Observe.**

```text
/health-deep HealthyAndUnknown  products 503   orders 503
/health-deep HealthyOrPanic     products 200   orders 500
/health      HealthyAndUnknown  products 200   orders 500
```

**Explain.** The database is shared, so **all** servers fail the deep check at once: 503.

`HealthyOrPanic`, [YARP's default](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/dests-health-checks), uses all servers when none is healthy; the first run turns it off. AWS load balancers also [fail open](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/target-group-health-checks.html). With a shallow check, only orders fail.

Two more traps: **overload** removes servers one by one, and passive checks that count errors repeat this mistake. Limit removals, or fail open early.

**Apply.** A balancer's check asks: **"would another copy serve this request better?"** **Recommendation:** check the server itself, and monitor dependencies apart.

**Liveness** asks whether to restart, **readiness** whether to send traffic. A liveness check that tests the database restarts every server for nothing.

### Check your understanding

**Check yourself 6.** One of five servers has a full disk, and every request on it fails. Its health check only returns "ok". What would you change?

[Answer](#answers-to-lesson-6)

## 7. Removing a server without errors

You update servers one at a time. If you simply stop one, its requests in progress are cut off, and new ones still arrive until the balancer notices.

The order that avoids errors:

```mermaid
flowchart LR
  A["1. stop sending new requests"] --> B["2. let the running ones finish"]
  B --> C["3. stop the server"]
  C --> D["4. start the new version"]
  D --> E["5. wait until ready, then add it back"]
```

*This is called **draining**. Every deployment needs it.*

The time for step 2 has a limit, and long requests decide it. AWS load balancers wait [up to 300 seconds by default](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/edit-target-group-attributes.html), and what still runs then gets an error. Long connections, such as WebSockets, never finish by themselves, so the client must be ready to connect again.

The server has its part too. When asked to stop, it should finish what it has, and take nothing new. Some systems tell the server to stop **while** the balancer still sends requests, so the server waits a few seconds before it closes.

During an update, old and new versions answer side by side. An old page may call a new API, and the reverse. Changes must work for both.

<!-- pending cross-reference: rolling, blue-green and canary releases, Observability and safe releases -->

### Check your understanding

**Check yourself 7.** Every deployment causes a few 502 errors, although servers are updated one at a time. Name two likely causes.

[Answer](#answers-to-lesson-7)

## 8. What the server can see

The proxy ends the customer's connection. So for the app server, every request comes **from the proxy**: its address, and often plain HTTP.

The proxy passes the truth along in headers: `X-Forwarded-For` (the client's address), `X-Forwarded-Proto` (was it HTTPS?) and `X-Forwarded-Host`. The standard form is the [`Forwarded` header](https://www.rfc-editor.org/rfc/rfc7239).

A gateway often does more. It checks who the user is, and tells the service in a header. But anyone can send headers.

### Experiment 5: two lies

**Objective.** See who can claim to be whom.

The service believes the `X-User` header. The client sends `X-User: admin` and `X-Forwarded-For: 1.2.3.4`. The careful gateway removes and sets the header itself:

```csharp
.AddTransforms(context => context.AddRequestTransform(transform =>
{
    var headers = transform.ProxyRequest.Headers;
    if (removeUser) headers.Remove("X-User");
    var key = transform.HttpContext.Request.Headers["X-Api-Key"];
    if (key == "key-of-anna" && removeUser)
        headers.Add("X-User", "anna");           // the gateway says
    return ValueTask.CompletedTask;
}));
```

**Predict.** What does the service see through the careless gateway, the careful one, and without a gateway?

**Observe.**

```text
careless gateway: user=admin  client=127.0.0.1
careful gateway:  user=anna  client=127.0.0.1
no gateway:       user=admin  client=1.2.3.4
```

**Explain.** The careless gateway passed the lie along. The careful one replaced it with what it checked. Both replaced `X-Forwarded-For` with the real address, because [YARP does that by default](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/transforms-request). Without a gateway, both lies arrive.

Not every proxy replaces the header. Some, such as [AWS application load balancers by default](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/x-forwarded-headers.html), **add** to the list, so a forged address stays first. Trust only the entries that your own proxies added, counting from the right. At layer 4 there is no header to add. If you set it up, the balancer keeps the client's address on the connection, or sends it ahead with the [PROXY protocol](https://www.haproxy.org/download/1.8/doc/proxy-protocol.txt).

**Apply.** A header is only as true as the last party that wrote it.

- The front proxy **removes or overwrites** identity and forwarding headers from outside.
- The app trusts forwarding headers **only from known proxies**. ASP.NET Core [asks you to configure them](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer).
- Nobody can reach a service except through the gateway, or the service checks a signed token itself. **Recommendation:** do both.

Where encryption ends is a related choice. **TLS termination** at the proxy is simple: certificates live in one place. Inside, traffic is then plain unless you encrypt again, which many rules require.

### Check your understanding

**Check yourself 8.** A rate limit per IP address blocks all customers at once, soon after a load balancer was added. Why?

[Answer](#answers-to-lesson-8)

## 9. Time limits at the proxy

A proxy gives up after a time limit, with 504. What happens on the server?

### Experiment 6: the answer that never arrives

**Objective.** See what a timeout does and doesn't stop.

The service takes 2 seconds to save an order:

```csharp
var service = await Start(app => app.MapPost("/orders", async () =>
{
    await Task.Delay(TimeSpan.FromSeconds(2));       // a slow day
    orders.Add($"order {orders.Count + 1}");
    return "saved";
}));
```

The gateway gives up after 1 idle second. The client tries twice.

**Predict.** How many orders are saved: none, one or two?

**Observe.**

```text
attempt 1: client gets 504
           saved: order 1
attempt 2: client gets 504
           saved: order 1, order 2
```

**Explain.** The gateway stopped **waiting**. It did not stop the **work**. It cancels its request, but this service never checks, and even one that checks may already have saved. The service finished, twice.

**Apply.** A 504 means **unknown**, not failed.

- Make repeating safe, with an **idempotency key** that the client sends again.
- Set time limits from the outside in: each layer gives up **after** the layer behind it, so the inner layer can answer with a clear error. A client limit of 10 s, a gateway limit of 8 s and a service limit of 5 s.
- Retry in **one** layer. Three layers that each try three times make 27 attempts.

<!-- pending cross-reference: timeouts, retries and overload, Resilience -->

### Check your understanding

**Check yourself 9.** The gateway retries a failed `POST /payments` on another server, to be helpful. What can go wrong?

[Answer](#answers-to-lesson-9)

## 10. The balancer can die too

All traffic passes the balancer. One balancer is a **single point of failure**.

So there are at least two. How does a customer find the one that works?

| Design | How it works | Price |
| --- | --- | --- |
| **Active and passive** | One serves; the other takes over its address when it fails | Half of the machines wait; a short break |
| **Active and active** | Both serve; DNS or the network spreads customers | More complex; each must be able to carry everything |

Managed cloud balancers do this for you: the service is several machines behind one name. Ask which failures it covers: a machine, a data centre, or a whole region.

Who runs the balancer is a choice too:

| | Managed by a cloud | Run it yourself |
| --- | --- | --- |
| Features | What the provider offers | Anything the software can do |
| Cost | Per hour and per traffic | Machines and people |
| On call | Provider for the service, you for settings | You, for all of it |
| Moving away | Settings must be rebuilt | Easier |

**Recommendation:** take the managed one unless a real need forces you.

Surviving the loss of a region takes three things: enough capacity in the other one, the data there (the hard part), and a way to move traffic, practised before you need it. For that last one, there are two main tools. **DNS** answers with a different address by place or health. **Anycast** announces [one address from many places](https://www.rfc-editor.org/rfc/rfc4786), and the network takes each customer to a near one.

### Check your understanding

**Check yourself 10.** Two active balancers each run at 70% of their capacity. What is wrong with that?

[Answer](#answers-to-lesson-10)

## 11. DNS

**DNS** turns a name such as `shop.example` into an address. The answer carries a **TTL**, a time for which it may be remembered.

DNS can list several addresses, which spreads clients. As a load balancer it is weak:

- It doesn't know how busy a server is.
- Answers are **cached** on the way, so a change reaches clients late. Some ignore the TTL.
- A client that holds an open connection doesn't ask again.

The last point bites in .NET. [`HttpClient` looks up a name only when it opens a connection](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines). After a failover by DNS, it can keep calling the old address. For a long-lived client, `PooledConnectionLifetime` closes connections after a while, so the name is looked up again. `IHttpClientFactory` is the other documented way.

So use DNS to reach a balancer or a region, not to balance single servers.

### Check your understanding

**Check yourself 11.** You move an API to a new address and change DNS. An hour later, some callers still hit the old one. Why, and how should you move?

[Answer](#answers-to-lesson-11)

## 12. A content delivery network

A customer in Sydney loads pictures from a server in Frankfurt. Light in fibre alone needs about 160 ms for one round trip.

A **content delivery network** (CDN) is a set of reverse proxies all over the world, which keep **copies** near customers. A request for a picture is answered nearby. Your server, the **origin**, is asked the first time at each location, and again after the copy expires or is dropped.

The server says what may be kept, with [caching headers](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Caching):

| Content | Keep in a CDN? |
| --- | --- |
| Pictures, scripts, style sheets with a version in the name | Yes, for a long time |
| Product pages, the same for everyone | Yes, for a short time |
| Anything about one customer: cart, orders, account | No, unless you know exactly how to separate users |

The header is `Cache-Control`. `max-age` says for how long, `private` says that only the browser may keep it, and `no-store` says that nobody may. A CDN finds a copy by its **cache key**, usually the address. If two users get different content at one address, and the key doesn't include what differs, one of them gets the other's page. Check the CDN's settings too: some override these headers, such as [CloudFront with a minimum TTL above 0](https://docs.aws.amazon.com/AmazonCloudFront/latest/DeveloperGuide/Expiration.html).

The dangerous mistake is the last row: a cached page of one customer is shown to another. When content changes, a new file name is safer than asking every copy to be deleted.

<!-- pending cross-reference: cache invalidation and stampedes, Caching -->

### Check your understanding

**Check yourself 12.** Someone empties the whole CDN at noon. What happens to your server?

[Answer](#answers-to-lesson-12)

## 13. The API gateway

The shop splits into services: products, orders, users. Should the mobile app know all their addresses, and should each service check tokens and count requests?

An **API gateway** is a reverse proxy that holds what **every** service would repeat:

| Belongs in the gateway | Does not belong |
| --- | --- |
| Routing by path or host | Business rules such as prices or stock |
| Ending TLS | Checking whether this user owns this order |
| Checking that a token is valid | Changing data in ways only one service understands |
| Rate limits and size limits | Long chains of calls that build one answer |
| Logs, metrics, request IDs | Anything that one team must change every week |

**Keep the gateway thin.** With business logic, it is an application that every team queues for.

One bad change breaks everyone. **Recommendation:** teams own their routes, a platform team owns shared rules; check each change, release it to a little traffic first, keep a fast way back.

The gateway may check **who** you are. The service must still check **what you may do**, because only it knows that order 7 belongs to Anna.

A **backend for frontend** is a small gateway for one kind of client.

### The names side by side

| You need | Use |
| --- | --- |
| Several copies of one service | A load balancer |
| TLS, caching and protection in front of servers | A reverse proxy |
| One entry with shared rules for many services | An API gateway |
| Rules between services, inside your system | Often a **service mesh**, with a proxy beside each service |

A **service mesh** puts retries, encryption and metrics into proxies beside the services. It costs operation: don't start with it.

<!-- pending cross-reference: token bucket and one limit for many servers, Rate limiting -->

### Check your understanding

**Check yourself 13.** A team wants the gateway to call three services and merge the results for the order page. What do you say?

[Answer](#answers-to-lesson-13)

## 14. The front door of the shop

Put it together. The shop now has: customers in Europe, pictures, three app servers, and a database.

```mermaid
flowchart LR
  U["customers"] --> C["CDN: pictures, scripts"]
  U --> L["load balancer, layer 7, two of them"]
  L --> A["app server 1"]
  L --> B["app server 2"]
  L --> D["app server 3"]
  A --> DB[("database")]
  B --> DB
  D --> DB
```

*Nothing here is exotic. The value is in the settings.*

The decisions, with their reasons:

| Decision | Choice | Reason |
| --- | --- | --- |
| Level | Layer 7 | Route by path, choose per request |
| Rule | Least busy, or best of two | Checkout is slow, product pages are fast |
| Health | Shallow check; 2 failures at 5 s | A database outage must not remove all servers |
| Deploy | Drain, one server at a time | No cut requests, two are still up |
| Time limits | Client over gateway over service | A clear error instead of silence |
| Identity | Gateway checks the token, service checks ownership | Both must be true |
| Balancer failure | Managed, in two data centres | No single machine |

No API gateway yet: there is one application. It comes when there are several services with rules to share.

### Check your understanding

**Check yourself 14.** The interviewer asks: "Why three servers, and what happens to the other two when one dies?"

[Answer](#answers-to-lesson-14)


## 15. Problems from production

Five problems, written as you would meet them.

### Problem 1: one server is busy and the others idle

**What you see.** Processor use is 90% on one server and 10% on the rest.

**What happens.** A layer 4 balancer chose a server once per connection, and a few clients keep long connections ([experiment 1](#experiment-1-one-client-two-kinds-of-balancer)). Sticky sessions can cause the same.

**How to confirm it.** Count requests and connections per server, and per client.

**The fix.** For many requests on one connection, balance at layer 7. For WebSockets, renew connections from time to time.

**The trade-off.** Layer 7 costs more work and ends encryption at the balancer.

### Problem 2: the whole site is down, the database is just slow

**What you see.** Every page answers 503. The app servers run. The balancer fails closed.

**What happens.** A deep health check fails on all servers at once ([experiment 4](#experiment-4-a-database-fails)).

**How to confirm it.** The balancer reports no healthy servers, and `/health` waits for the database.

**The fix.** A shallow check for the balancer. Monitor dependencies separately.

**The trade-off.** A server with its own broken database connection now stays in. Count errors per server to find it.

### Problem 3: a few 502 errors on every release

**What you see.** A short burst of errors each time.

**What happens.** A server stops while it still has requests, or while the balancer still sends new ones.

**How to confirm it.** The times of the errors match the restarts.

**The fix.** Drain first, let the server finish, and add it back only when ready.

**The trade-off.** Releases take longer.

### Problem 4: customers were charged twice after errors

**What you see.** 504 errors, then two orders.

**What happens.** The gateway gave up, the service finished, and someone retried ([experiment 6](#experiment-6-the-answer-that-never-arrives)).

**How to confirm it.** Match gateway 504 logs with successful writes in the service.

**The fix.** Idempotency keys, retries in one layer only, and limits that grow from inside to outside.

**The trade-off.** The service must store keys and results.

### Problem 5: all users look like one user

**What you see.** Rate limits block everyone, logs show one IP address, or redirects go to HTTP.

**What happens.** The app sees the proxy's address and protocol, and doesn't read the forwarding headers.

**How to confirm it.** Log the client address the app sees. It is the proxy's.

**The fix.** Read forwarding headers, from known proxies only ([lesson 8](#8-what-the-server-can-see)).

**The trade-off.** A wrong list of proxies lets clients fake their address.

### From the sign to the cause

| What you see | Look here first |
| --- | --- |
| Uneven load | Layer 4 with long connections, or affinity |
| 503 for everything | No healthy server: what does the health check test? |
| 502 during releases | Draining |
| 504 and duplicates | Time limits and retries |
| One address for all clients | Forwarding headers |
| Old server still called after a move | DNS caches and open connections |

## 16. Preparing for the interview

Answer aloud first, then compare.

### What separates the levels

The question: **"Put your service behind a load balancer."**

- **A basic answer** draws a box called load balancer in front of two servers.
- **A senior answer** chooses layer 4 or 7 with a reason, names health checks, draining and time limits, and says what happens to the client address.
- **A staff answer** also sets rules that several teams follow: what a health check may test, where retries happen, how headers are trusted, and how a change to the gateway is reviewed and rolled back.
- **A principal or architect answer** decides what is central and what stays with teams, compares managed and self-run options by cost and people, and plans for losing a zone or a region.

### Say it in one minute

**What is the difference between a load balancer, a reverse proxy and an API gateway?**

"They are jobs more than products. A reverse proxy receives requests for servers. A load balancer spreads them over copies of a server. A gateway is one entry for many services, with rules that they share, such as token checks and rate limits. One product often does all three. I keep a gateway thin, because business rules there make every team wait for one."

- Follow-up: is a load balancer a reverse proxy? A layer 7 one is.
- See [lessons 1](#1-why-put-something-in-front) and [13](#13-the-api-gateway).

**Layer 4 or layer 7?**

- Layer 4 picks per connection and copies bytes: any protocol, little work, can leave traffic encrypted.
- Layer 7 reads requests: routing by path, retries, headers, a choice per request.
- Cost of layer 7: more work, and it must open the encryption.
- Follow-up: what goes wrong with gRPC on layer 4? All calls of one connection reach one server.
- See [lesson 3](#3-layer-4-or-layer-7).

**What should a health check test?**

- Would another copy serve this request better? Active and passive checks answer it.
- Failure: a shared dependency or overload removes every copy at once.
- Cost: a shallow check can leave a broken copy in, so watch errors per server.
- Follow-up: and the liveness check? Only whether a restart would help.
- See [lesson 6](#6-the-check-that-takes-everything-down).

**Why can a timeout cause duplicates?**

- Problem: the client sees 504 and believes nothing happened.
- Mechanism: the proxy stops waiting, the work goes on.
- Failure: a retry by the client or the proxy does it again.
- Prevention and cost: idempotency keys, which must be stored; one retrying layer; longer limits outside than inside.
- See [lesson 9](#9-time-limits-at-the-proxy).

### Questions to practise

**1. How does a balancer know a server is dead, and how fast?** *They test detection time.*

- Active checks: interval times threshold. Passive: real failures.
- Follow-up: why not check every 100 ms? Load from checks, and removal for small hiccups.
- See [lesson 5](#5-health-checks).

**2. How do you deploy without errors?** *They look for draining.*

- Drain, finish, stop, start, wait until ready, add. Old and new versions must work together.
- Follow-up: WebSockets? Clients reconnect; set a time limit for draining.
- See [lesson 7](#7-removing-a-server-without-errors).

**3. Where is the user's identity checked?** *They test trust between layers.*

- The gateway checks the token. The service checks that this user may touch this data, and accepts headers only from the gateway, or checks the token again.
- Follow-up: what if the service can be reached without the gateway? Then any header can be faked. Close that path, or check a signed token in the service.
- See [lessons 8](#8-what-the-server-can-see) and [13](#13-the-api-gateway).

**4. Which balancing rule would you choose?** *They look for reasons.*

- Round robin for equal requests; a load-aware rule when times differ.
- Follow-up: many balancers? Each sees only its own requests; best of two random works well.
- See [lesson 4](#4-choosing-a-server).

**5. Your region fails. How do customers reach the other one?** *They test failover end to end.*

- DNS answers with the other region, or anycast. DNS takes as long as health detection plus cached answers, and open connections keep the old address.
- The other region needs the capacity and the data. Say what data can be lost.
- See [lessons 10](#10-the-balancer-can-die-too) and [11](#11-dns).

**6. What do you put in a CDN?** *They test caching safely.*

- Versioned files for a long time, shared pages briefly, nothing about one user: mark that `private` or `no-store`.
- Follow-up: the CDN is emptied. All requests reach the origin, so plan capacity or a second layer.
- See [lesson 12](#12-a-content-delivery-network).

### Scenarios

**1. The uneven fleet.** *Senior.* After moving to gRPC, one server of six carries most of the load.

- Suspect connections: check the balancer's level and the connections per server.
- Fix with layer 7 balancing, or balancing in the client. Restarting servers only moves the problem.
- See [lesson 3](#3-layer-4-or-layer-7).

**2. Everything 503.** *Senior.* A report database is slow, and the whole shop answers 503.

- Look at the health check. Make it shallow, and consider failing open.
- Also limit the report calls, so that they can't use up the connections that the shop needs.
- See [lesson 6](#6-the-check-that-takes-everything-down).

**3. One gateway for twenty teams.** *Staff or architect.* Teams wait weeks for gateway changes.

- Ask what changes most. Move business rules and composition back to services, and let teams own their routes, with a review of what is shared.
- Name the price of several gateways: more to run, and rules that drift.
- Follow-up: one team's route change broke all traffic. Own route files per team, checks before release, a small share of traffic first, a fast way back.
- See [lesson 13](#13-the-api-gateway).

**4. Your own gateway, or a managed one?** *Principal or architect.* The company runs its own gateway in one region, and wants to survive losing it.

- Compare outage cost, features, people on call and the cost of moving. The data must be there too.
- A fair answer: managed, moved route by route.
- See [lessons 10](#10-the-balancer-can-die-too) and [13](#13-the-api-gateway).

### From your own work

- What stands in front of your system? Tell of an outage there.
- Which rule did you move out of a gateway, or wish you had?

## 17. Answers

Each answer first gives the result, and then the reason.

### Answers to lesson 1

1. Often yes. One address that survives a server change, certificates in one place, protection from slow clients, and releases by switching from an old copy to a new one.

### Answers to lesson 2

2. The proxy waits for the slow upload, and then sends it to the app quickly. The app server doesn't keep a request busy for 30 seconds. This needs the proxy to buffer, which costs memory or disk, and some proxies stream by default.

### Answers to lesson 3

3. Clients opened their connections while that server was away, and they keep them. Layer 4 only chooses for new connections.

### Answers to lesson 4

4. A **slow start**: raise the new server's share over some time, if the balancer allows it with this rule ([AWS doesn't](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/edit-target-group-attributes.html) with "least outstanding requests"). Or let the server report ready only after it has warmed up.

### Answers to lesson 5

5. About 30 seconds, plus the time of a check that waits for an answer.

### Answers to lesson 6

6. Test what is local to this copy, such as the disk, or use passive checks that remove a server with many failures. A fault of one copy is what a health check is for.

### Answers to lesson 7

7. The balancer still sends requests to a server that is stopping, and the server cuts requests in progress. Also possible: the new server gets traffic before it is ready.

### Answers to lesson 8

8. Every request now comes from the balancer's address, so all customers share one limit. Read the client address that your balancer added to the forwarding header: the last entry.

### Answers to lesson 9

9. The first server may have done the payment before failing to answer. The retry charges again. Retry only what is safe to repeat, or send an idempotency key.

### Answers to lesson 10

10. If one fails, the other gets 140%. Each must be able to carry the whole load alone.

### Answers to lesson 11

11. DNS answers are cached, and open connections aren't looked up again. Lower the TTL days before, keep the old address working, watch its traffic, and remove it when it is quiet.

### Answers to lesson 12

12. All requests reach the origin at once. Plan for it: enough capacity, or a second cache layer in front of the origin, and no purge of everything at peak time. A CDN that is **down** is different: visitors get errors until it recovers, or until you point DNS elsewhere.

### Answers to lesson 13

13. That is product logic. Put it in a service, perhaps a backend for that screen. In the gateway it ties three teams to one release, and its failures are harder to handle.

### Answers to lesson 14

14. Three, so that two can carry the peak when one dies or is being updated. The balancer stops sending after its checks fail, and each of the two then gets half of the load.

## 18. Brush up

Everything on a few pages. Each point leads to its lesson.

### The parts

- **Reverse proxy:** receives requests for servers; two connections, client to proxy and proxy to server. ([Lesson 2](#2-a-reverse-proxy))
- **Load balancer:** spreads over copies. **API gateway:** one entry with shared rules for many services. **CDN:** cached copies near customers. ([Lessons 12](#12-a-content-delivery-network) and [13](#13-the-api-gateway))
- **Gateway:** routing, TLS, token check, limits, logs. Not business rules, not ownership checks. ([Lesson 13](#13-the-api-gateway))

### Balancing

- **Layer 4:** per connection, any TCP. **Layer 7:** per request, reads HTTP. Many requests on one connection (HTTP/2, gRPC calls) need layer 7 or client balancing. A WebSocket or a long stream stays on its server. ([Lesson 3](#3-layer-4-or-layer-7))
- **Rules:** round robin shares requests, not work. Least busy shares work. Best of two random picks two and takes the less busy, at little cost. ([Lesson 4](#4-choosing-a-server))
- **TLS termination:** certificates in one place; encrypt again inside if it must stay protected. ([Lesson 8](#8-what-the-server-can-see))
- **Affinity** helps local caches, and hurts balance and failover. ([Lesson 4](#4-choosing-a-server))

### Failure

- **Detection** takes about interval × threshold. YARP's checks are off until turned on. ([Lesson 5](#5-health-checks))
- **502** bad or no answer, **503** nothing available, **504** too slow. ([Lesson 5](#5-health-checks))
- **Health check:** what makes this copy worse than others. A deep check on a shared dependency removes every server, and so can overload. Fail open early, or limit removals. ([Lesson 6](#6-the-check-that-takes-everything-down))
- **Liveness:** restart? **Readiness:** traffic? ([Lesson 6](#6-the-check-that-takes-everything-down))
- **Draining:** stop new, finish running, stop, start, ready, add. ([Lesson 7](#7-removing-a-server-without-errors))
- **Timeout:** the waiting stops, the work may not. 504 means unknown. ([Lesson 9](#9-time-limits-at-the-proxy))
- **Time limits:** outer layers longer than inner ones; retry in one layer. ([Lesson 9](#9-time-limits-at-the-proxy))
- **Safe retry:** only what may run twice, or with an **idempotency key** that the service remembers. ([Lesson 9](#9-time-limits-at-the-proxy))
- **The balancer** needs a partner; with two active ones, each must carry everything. ([Lesson 10](#10-the-balancer-can-die-too))
- **Regions:** capacity, data and a way to move traffic: DNS (slow, cached) or anycast. ([Lesson 10](#10-the-balancer-can-die-too))

### Trust and names

- The app sees the **proxy** as the client; forwarding headers carry the truth, from known proxies only. Some proxies add to `X-Forwarded-For`, so count from the right. ([Lesson 8](#8-what-the-server-can-see))
- Headers from outside are claims: the gateway removes or overwrites them. ([Lesson 8](#8-what-the-server-can-see))
- **DNS** is cached and ignores load; a long-lived `HttpClient` needs `PooledConnectionLifetime` to see changes. ([Lesson 11](#11-dns))
- **CDN:** `Cache-Control` with `max-age` for shared content, `private` or `no-store` for one user's. Check that the CDN obeys. ([Lesson 12](#12-a-content-delivery-network))

### Easy to mix up

| These two | The difference |
| --- | --- |
| Forward and reverse proxy | A forward proxy speaks for clients, a reverse proxy for servers ([lesson 2](#2-a-reverse-proxy)) |
| Layer 4 and layer 7 | Chooses per connection, against per request ([lesson 3](#3-layer-4-or-layer-7)) |
| Shallow and deep check | This copy, against what all copies share ([lesson 6](#6-the-check-that-takes-everything-down)) |
| Connection refused, timeout | It never arrived, against nobody knows. A 502 can be either ([lesson 9](#9-time-limits-at-the-proxy)) |
| Token check and permission check | Who you are, against what you may do ([lesson 13](#13-the-api-gateway)) |

### What happens if ...

- **... a server dies?** Its requests fail until checks notice. ([Lesson 5](#5-health-checks))
- **... all servers fail the check?** 503, unless the balancer fails open. ([Lesson 6](#6-the-check-that-takes-everything-down))
- **... you stop a server without draining?** Requests in progress are cut. ([Lesson 7](#7-removing-a-server-without-errors))
- **... a client sends its own identity header?** It is believed, unless the gateway removes or overwrites it **and** nobody can get around the gateway. ([Lesson 8](#8-what-the-server-can-see))
- **... the CDN is emptied?** All requests reach your server. ([Lesson 12](#12-a-content-delivery-network))

## 19. Sources

- YARP: [load balancing](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/load-balancing), [health checks](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/dests-health-checks), [request transforms](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/transforms-request)
- [ASP.NET Core behind a proxy or load balancer](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer)
- [HttpClient guidelines](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines)
- AWS: [health checks](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/target-group-health-checks.html), [deregistration delay](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/edit-target-group-attributes.html)
- [gRPC load balancing](https://grpc.io/blog/grpc-load-balancing/)
- [RFC 7239: the Forwarded header](https://www.rfc-editor.org/rfc/rfc7239), [PROXY protocol](https://www.haproxy.org/download/1.8/doc/proxy-protocol.txt)
- AWS: [troubleshooting 502](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/load-balancer-troubleshooting.html), [X-Forwarded headers](https://docs.aws.amazon.com/elasticloadbalancing/latest/application/x-forwarded-headers.html)
- [RFC 4786: operation of anycast services](https://www.rfc-editor.org/rfc/rfc4786)
- [MDN: HTTP caching](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Caching)

**How the examples were run.** Each program is one C# file, run with `dotnet run file.cs` on the .NET 10 SDK with YARP 2.3.0, on Windows. Servers and proxies listen on the same computer. The simulation in experiment 2 uses fixed random seeds. In experiment 3, how many requests fail before detection differs between runs.

**What wasn't run.** No cloud load balancer, CDN, DNS change or multi-region setup was tried. Those parts rest on the sources.

**What is opinion.** The choices in lesson 14, the interview priorities and everything marked as a recommendation. This guide was written with the help of Claude, an AI assistant.
