# Curriculum

This page shows every guide: what is finished, what is planned, and what comes next. It also shows which guide teaches what, so that guides fit together and don't repeat each other.

One guide covers one topic, and each guide can be read alone. The list isn't closed: a missing topic can be added at any time.

**Status:** ✅ finished, 🔄 in progress or ⬜ planned. Only finished guides have a link.

**Priority:** *High* means: learn this first for a senior interview. *Medium* means: learn it after that, or when the job asks for it. This is our judgment, not a statistic.

## Next to write

The order mixes the subjects, so that the most important topics of each one come early.

1. Collections, IEnumerable and LINQ
2. Indexes and query performance
3. IAM
4. Middleware
5. Caching
6. Amazon SQS
7. Memory and garbage collection
8. Language models and prompting

## All guides

Inside each subject, the guides are in learning order.

### .NET and C#

| Guide | Primary concepts | Related guides | Priority | Status |
| --- | --- | --- | --- | --- |
| [Async and await in ASP.NET Core](topics/dotnet/async-await.md) | Tasks, the thread pool, cancellation, deadlocks and starvation, shared data | Dependency injection, SQS | High | ✅ |
| [Object-oriented programming in C#](topics/dotnet/oop.md) | Classes, structs and records, encapsulation, equality and hashing, immutability, inheritance and composition, interfaces, polymorphism | Dependency injection, SOLID | High | ✅ |
| [Advanced C# language features](topics/dotnet/csharp-language-features.md) | Delegates, events, closures, expression trees, generics and variance, extension methods, nullability, patterns, exceptions | Object-oriented programming, Collections and LINQ | High | ✅ |
| Collections, IEnumerable and LINQ | Choosing a collection, enumeration, deferred execution, `IEnumerable` and `IQueryable`, comparers, complexity | Advanced C# language features, EF Core | High | ⬜ |
| Memory and garbage collection | Stack and heap, generations, large objects, leaks, disposal, finding a memory problem | Object-oriented programming, Dependency injection | High | ⬜ |
| [Dependency injection](topics/dotnet/dependency-injection.md) | Lifetimes, scopes, captive dependencies, disposal, options | Middleware, SOLID | High | ✅ |
| Middleware | The request pipeline and its order, short-circuiting, exception handling, correlation IDs, middleware and filters | Dependency injection, Authentication | High | ⬜ |
| Authentication and authorization | Cookies, tokens, OAuth 2.0 and OpenID Connect, roles, claims, policies | Middleware, IAM | High | ⬜ |
| SOLID and design principles | The five principles, cohesion and coupling, what they cost, and when not to follow them | Object-oriented programming, Dependency injection | High | ⬜ |
| EF Core | Change tracking, query translation, loading, paging, transactions, concurrency, query cost | Collections and LINQ, Transactions and locking | High | ⬜ |
| Testing | Unit and integration tests, test doubles, testing an API with its database, what not to test | Dependency injection, EF Core | Medium | ⬜ |

### SQL and Databases

| Guide | Primary concepts | Related guides | Priority | Status |
| --- | --- | --- | --- | --- |
| SQL fundamentals and querying | Joins, grouping, subqueries, CTEs, `EXISTS`, set operations, NULL, a first look at window functions | Indexes and query performance | Medium | ⬜ |
| Indexes and query performance | How indexes work, column order, execution plans, statistics, parameter sniffing, tuning a slow query step by step | EF Core, Transactions and locking | High | ⬜ |
| Transactions and locking | ACID, isolation levels, blocking, deadlocks, optimistic and pessimistic concurrency | EF Core, Outbox and inbox | High | ⬜ |

### System Design

**First the building blocks:**

| Guide | Primary concepts | Related guides | Priority | Status |
| --- | --- | --- | --- | --- |
| [System design fundamentals](topics/system-design/system-design-fundamentals.md) | Requirements, latency, throughput, availability, estimates, scaling up and out, stateless services, how to lead a design conversation | None | High | ✅ |
| [Load balancers, reverse proxies and API gateways](topics/system-design/load-balancers-and-gateways.md) | What each one does, layer 4 and layer 7, health checks, DNS, CDN, what belongs in a gateway | Amazon API Gateway | High | ✅ |
| Rate limiting | Token bucket, windows, where to limit, one limit for many servers | Load balancers and gateways, Caching | High | ⬜ |
| Caching | Where to cache, expiry, eviction, stale data, stampedes, Redis | Scaling the database | High | ⬜ |
| Scaling the database | SQL or NoSQL, replication, read replicas, partitioning, sharding, consistent hashing, hot keys | DynamoDB, Consistency | High | ⬜ |
| APIs and real-time communication | REST, gRPC, GraphQL, polling, WebSockets, server-sent events, webhooks | Messaging | Medium | ⬜ |

**Then several services together:**

| Guide | Primary concepts | Related guides | Priority | Status |
| --- | --- | --- | --- | --- |
| Consistency in distributed systems | CAP and PACELC, strong and eventual consistency, quorums, leaders, distributed locks | Scaling the database | High | ⬜ |
| Messaging and event-driven architecture | Queues and publish/subscribe, delivery guarantees, ordering, retries, dead letters, backpressure, idempotency | SQS, SNS, EventBridge | High | ⬜ |
| Transactional outbox and inbox | Dual writes, outbox, inbox, duplicates, ordering, clean-up | Messaging, Transactions and locking | High | ⬜ |
| Sagas | Work across several services, orchestration and choreography, undoing steps, two-phase commit | Outbox and inbox, Step Functions | Medium | ⬜ |
| Resilience | Timeouts, retries, circuit breakers, bulkheads, overload, graceful degradation | Messaging, Rate limiting | High | ⬜ |
| Microservices | Borders, ownership of data, the modular monolith, splitting an old system, when not to split | Messaging, Sagas | High | ⬜ |
| CQRS and event sourcing | Separate models for reading and writing, events as the source of truth, the price | Microservices, Messaging | Medium | ⬜ |
| Observability and safe releases | Logs, metrics, traces, service levels, alerts, deployments, rollback, changing a schema safely | CloudWatch | Medium | ⬜ |

**Then complete designs.** Each one practises the guides above on a question that interviewers like to use:

| Guide | What it practises | Related guides | Priority | Status |
| --- | --- | --- | --- | --- |
| Design a URL shortener | Estimates, unique IDs, many reads, caching, sharding | Caching, Scaling the database | High | ⬜ |
| Design a payment system | Idempotency, exact states, failures halfway, checking the books | Outbox and inbox, Sagas | High | ⬜ |
| Design a ticket booking system | Many people want the same seat, locks, reservations that expire | Transactions and locking, Consistency | Medium | ⬜ |
| Design a news feed | Fan-out when writing or reading, very popular accounts, ranking | Caching, Messaging | Medium | ⬜ |
| Design a chat system | Open connections, ordering, delivery to several devices, who is online | APIs and real-time communication | Medium | ⬜ |

### AWS

| Guide | Primary concepts | Related guides | Priority | Status |
| --- | --- | --- | --- | --- |
| IAM | Identities, policies, roles, trust, how a decision is made, access across accounts | None | High | ⬜ |
| VPC | Subnets, routing, security groups, NAT, endpoints, private connections | IAM | High | ⬜ |
| [Lambda](topics/aws/lambda-api-gateway.md) | Environments, concurrency, cold starts, invocation types, retries, releases | SQS, API Gateway | High | ✅ one guide with API Gateway for now |
| [API Gateway](topics/aws/lambda-api-gateway.md) | REST and HTTP APIs, authorization, throttling, CORS, timeouts, stages | Lambda, Load balancers and gateways | High | ✅ one guide with Lambda for now |
| Amazon S3 | Objects and keys, access, versions, lifecycle, events, multipart uploads, presigned URLs, large files | IAM, Lambda | High | ⬜ |
| Amazon SQS | Queues, visibility timeout, dead-letter queues, FIFO, workers | SNS, Messaging | High | ⬜ |
| Amazon SNS | Topics, fan-out, filters, failed deliveries | SQS, EventBridge | High | ⬜ |
| Amazon EventBridge | Event buses, patterns, schedules, archive and replay, choosing between SNS, SQS and EventBridge | SNS, Messaging | Medium | ⬜ |
| Step Functions | State machines, Standard and Express, retry and catch, Map, compensation | Lambda, Sagas | Medium | ⬜ |
| DynamoDB | Keys, access patterns, indexes, conditional writes, streams, capacity | Scaling the database | High | ⬜ |
| RDS and Aurora | Failover, read replicas, backups, connections, choosing between them | Scaling the database | Medium | ⬜ |
| EC2, load balancing and Auto Scaling | Instances, load balancer types, scaling rules, when a server is the right answer | VPC, Load balancers and gateways | Medium | ⬜ |
| ECS and Fargate | Images, tasks and services, scaling, deployments, containers or Lambda | EC2, Lambda | Medium | ⬜ |
| CloudWatch | Logs, metrics, alarms, dashboards, following one request | Observability | Medium | ⬜ |
| KMS and Secrets Manager | Keys, envelope encryption, secrets, rotation, Parameter Store | IAM | Medium | ⬜ |

### TypeScript and React

| Guide | Primary concepts | Related guides | Priority | Status |
| --- | --- | --- | --- | --- |
| [TypeScript, with the JavaScript basics](topics/typescript/typescript-fundamentals.md) | Only the JavaScript that interviews ask for: closures, `this`, promises, the event loop. Then narrowing, generics, unions, utility types, strictness, typing an API | Angular fundamentals | High | ✅ |
| React working knowledge | Hooks, effects, rendering, state, forms. A shorter guide. | TypeScript | Medium | ⬜ |

### Angular

| Guide | Primary concepts | Related guides | Priority | Status |
| --- | --- | --- | --- | --- |
| [Angular fundamentals](topics/angular/angular-fundamentals.md) | Components, templates, injection, routing, guards, forms, HTTP and interceptors, testing basics | TypeScript | High | ✅ |
| RxJS in Angular | Observables, subscriptions and clean-up, choosing an operator, errors, sharing a result | Angular fundamentals | High | ⬜ |
| Change detection and signals | How Angular notices and shows a change, OnPush, signals, zoneless applications, state, performance | Angular fundamentals, RxJS | High | ⬜ |

### AI

| Guide | Primary concepts | Related guides | Priority | Status |
| --- | --- | --- | --- | --- |
| Language models and prompting | Tokens, context, sampling, limits, prompts, structured output, cost | None | High | ⬜ |
| Embeddings and retrieval | Meaning as numbers, similarity search, chunking, hybrid search, reranking | Language models | High | ⬜ |
| RAG systems | Ingestion, grounded answers, citations, freshness, access control, why an answer is wrong | Embeddings and retrieval | High | ⬜ |
| Agents and tools | Tool calling, MCP, the agent loop, state, human approval, prompt injection, several agents | Language models | High | ⬜ |
| Evaluating AI systems | Test sets, graders, measuring retrieval and answers, regressions, monitoring | RAG systems, Agents | Medium | ⬜ |

## Later, when there is a need

Web API design, finding performance problems in .NET, .NET background services, Amazon CloudFront and Route 53, Amazon Cognito, Amazon ElastiCache, Amazon Kinesis, AWS WAF, infrastructure as code with CDK or Terraform, Kubernetes, and Amazon Bedrock.

Something is missing? [Suggest a topic](CONTRIBUTING.md).

## Subjects and their borders

| Subject | A guide here answers | It leaves to others |
| --- | --- | --- |
| System Design | What is the problem, which patterns solve it, how do they fail, and what do they cost? | Code for one framework, settings of one cloud service |
| AWS | How does this service behave, and how do I use, secure, run and pay for it? | The complete theory of a pattern, details of a framework |
| .NET and C# | How do I build it correctly with C#, ASP.NET Core and EF Core? | The choice between architectures, the inside of the database |
| SQL and Databases | How does the database store, find, lock and protect data? | How an application or a framework calls it |
| TypeScript, React and Angular | How does the user interface work, stay fast and stay correct? | How the server is built |
| AI | How do language models and the systems around them work, and how do I measure them? | General cloud and database knowledge |

System Design is also the home of distributed systems and software architecture.

## Where a concept has its home

The home gives a concept its full treatment. Other guides explain as much of it as their readers need, from their own point of view.

| Concept | Home | What other guides cover |
| --- | --- | --- |
| Transactional outbox and inbox | System Design | AWS: publishing from an outbox to SQS, SNS and EventBridge. .NET: building it with EF Core and a background worker. SQL: the transaction, locks and indexes behind it. |
| Idempotency and delivery guarantees | System Design | AWS: what each service promises. .NET: recognising repeated work in code. |
| Retries, timeouts and overload | System Design | AWS: the retry rules of each service. .NET: the libraries. |
| Gateways, load balancers and rate limits | System Design | AWS: the settings and limits of its own services. |
| Replication and sharding | System Design | AWS: how DynamoDB, RDS and Aurora do it. |
| Sagas | System Design | AWS: building one with Step Functions. |
| Event filtering and routing | AWS | System Design: when to route by content. |
| Dependency injection | .NET and C# | Angular: its own injector. |
| Delegates, closures, generics and nullability | .NET and C# | Other guides use them, and explain only what they need. TypeScript: its own closures and generics. |
| Threads, tasks and cancellation | .NET and C# | System Design: how many requests are in progress, and timeouts between services. |
| Signing in and permissions of users | .NET and C# | AWS: permissions between services, in IAM. |
| Transactions, isolation and locking | SQL and Databases | .NET: how EF Core uses them. |
