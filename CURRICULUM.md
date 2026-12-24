# Curriculum map

This map shows which guide teaches what, so that guides fit together and don't repeat each other. It helps when planning, writing and reviewing. No guide depends on it: a topic that isn't listed can still be written, and is added here afterwards.

**Status:** planned, in progress or completed. Only completed guides have a link. The plan can change.

## Subjects and their borders

| Subject | A guide here answers | It leaves to others |
| --- | --- | --- |
| System Design | What is the problem, which patterns solve it, how do they fail, and what do they cost? | Code for one framework, settings of one cloud service |
| AWS | How does this service behave, and how do I use, secure, run and pay for it? | The complete theory of a pattern, details of a framework |
| .NET | How do I build it correctly with C#, ASP.NET Core and EF Core? | The choice between architectures, the inside of the database |
| SQL and Databases | How does the database store, find, lock and protect data? | How an application or a framework calls it |
| Frontend Engineering | How does the user interface work, stay fast and stay correct? | How the server is built |
| AI | How do language models and the systems around them work, and how do I measure them? | General cloud and database knowledge |

Distributed Systems, Software Architecture and Design Patterns have no guides yet. Until they do, System Design is the home of their concepts.

## Where a concept has its home

The home gives a concept its full treatment. Other guides explain as much of it as their readers need, from their own point of view.

| Concept | Home | What other guides cover |
| --- | --- | --- |
| Transactional outbox and inbox | System Design | AWS: publishing from an outbox to SQS, SNS and EventBridge. .NET: building it with EF Core and a background worker. SQL: the transaction, locks and indexes behind it. |
| Idempotency and delivery guarantees | System Design | AWS: what each service promises. .NET: recognising repeated work in code. |
| Retries, timeouts and overload | System Design | AWS: the retry rules of each service. .NET: the libraries. |
| Event filtering and routing | AWS | System Design: when to route by content. |
| Dependency injection | .NET | Frontend: the injector of Angular. |
| Delegates, closures, generics and nullability | .NET | Other guides use them, and explain only what they need. |
| Threads, tasks and cancellation | .NET | System Design: how many requests are in progress, and timeouts between services. |
| Transactions, isolation and locking | SQL and Databases | .NET: how EF Core uses them. |

## Guides

### System Design

| Guide | Primary concepts | Related guides | Status |
| --- | --- | --- | --- |
| How to answer a design question | Requirements, estimates, a first design, going deeper | None yet | Planned |
| Microservices | Borders, ownership of data, communication, when not to split | SQS, SNS and EventBridge | Planned |
| Caching | Where to cache, expiry, stale data, stampedes | None yet | Planned |
| Outbox and saga | Dual writes, outbox, inbox, undoing steps | SQS, SNS and EventBridge | Planned |
| Designing for failure | Timeouts, retries, idempotency, delivery guarantees, overload | SQS, SNS and EventBridge | Planned |

### AWS

| Guide | Primary concepts | Related guides | Status |
| --- | --- | --- | --- |
| Amazon SQS | Queues, visibility timeout, dead-letter queues, FIFO, workers | SNS and EventBridge | Planned |
| Amazon SNS and EventBridge | Fan-out, filters and patterns, failed deliveries, archive and replay | SQS, Dependency injection | Planned |
| [Lambda and API Gateway](topics/aws/lambda-api-gateway.md) | Running functions, events, concurrency, HTTP in front of them | SQS, SNS and EventBridge, Dependency injection | Completed |
| ECS and containers | Images, tasks and services, scaling, deployments | None yet | Planned |
| IAM | Identities, policies, roles | None yet | Planned |
| VPC | Networks, routing, security groups | None yet | Planned |
| DynamoDB | Keys, access patterns, capacity | None yet | Planned |

### .NET

| Guide | Primary concepts | Related guides | Status |
| --- | --- | --- | --- |
| [Dependency injection](topics/dotnet/dependency-injection.md) | Lifetimes, scopes, captive dependencies, disposal | SNS and EventBridge | Completed |
| [Async and await in ASP.NET Core](topics/dotnet/async-await.md) | Tasks, the thread pool, cancellation, deadlocks and starvation, shared data | Dependency injection, SQS | Completed |
| [Object-oriented programming in C#](topics/dotnet/oop.md) | Classes, structs and records, encapsulation, equality and hashing, immutability, inheritance and composition, interfaces, polymorphism | Dependency injection | Completed |
| [Advanced C# language features](topics/dotnet/csharp-language-features.md) | Delegates, events, closures, expression trees, generics and variance, extension methods, nullability, patterns, exceptions | Object-oriented programming, Dependency injection, Async and await | Completed |
| SOLID | The five principles, what they cost, and when not to follow them | Object-oriented programming, Dependency injection | Planned |
| Memory and garbage collection | Stack and heap, generations, leaks, disposal | Dependency injection, Async and await | Planned |
| Collections and LINQ | Choosing a collection, deferred execution, hidden costs | None yet | Planned |
| Middleware | The request pipeline and its order | Dependency injection | Planned |
| Authentication | Sign-in, tokens, cookies, policies | None yet | Planned |
| Web API design | Resources, status codes, versions, errors, paging | None yet | Planned |
| EF Core | Change tracking, loading, query cost | Dependency injection | Planned |

### SQL and Databases

| Guide | Primary concepts | Related guides | Status |
| --- | --- | --- | --- |
| Indexes and execution plans | How indexes are built, chosen and paid for, reading plans, statistics | None yet | Planned |
| Transactions and locking | Transactions, isolation levels, blocking, deadlocks | None yet | Planned |

### Frontend Engineering

| Guide | Primary concepts | Related guides | Status |
| --- | --- | --- | --- |
| Change detection and signals | How Angular notices and shows a change | None yet | Planned |
| RxJS | Streams, subscriptions, choosing operators | None yet | Planned |

### AI

| Guide | Primary concepts | Related guides | Status |
| --- | --- | --- | --- |
| Language models and prompts | Tokens, context, sampling, limits, prompts | None yet | Planned |
| Embeddings and RAG | Meaning as numbers, similarity search, chunking, ranking, evaluation | None yet | Planned |
| Agents | Tools, skills, the harness, memory, several agents, safety | None yet | Planned |
