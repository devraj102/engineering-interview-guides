# Curriculum

45 books in 10 groups. Books that belong together stand together, and each book can be read alone.

**Reading order:** read the 15 books with a ⭐ first, across all groups, from top to bottom. Then fill in the other books group by group. If you finish one group completely before you start the next, an early interview could find you strong in SQL but not ready for system design.

**Status:** ✅ finished, ⬜ planned. Only finished books have a link.

| Group | Books | ⭐ Read first |
| --- | --- | --- |
| [1. SQL Server](#1-sql-server) | 1 to 3 | 1, 2 |
| [2. ASP.NET Core](#2-aspnet-core) | 4 to 10 | 4, 5, 6, 7, 8 |
| [3. C# and design](#3-c-and-design) | 11 to 16 | 11, 12, 13 |
| [4. Microservices and distributed systems](#4-microservices-and-distributed-systems) | 17 to 23 | 17, 18, 19, 20 |
| [5. System design](#5-system-design) | 24 to 26 | 24 |
| [6. AWS](#6-aws) | 27 to 31 | – |
| [7. Running software](#7-running-software) | 32 to 34 | – |
| [8. Front end](#8-front-end) | 35 to 40 | – |
| [9. Generative AI](#9-generative-ai) | 41 to 43 | – |
| [10. Staff level](#10-staff-level) | 44, 45 | – |

## How the books were chosen

The list is for senior, staff and architect roles with C# and ASP.NET Core. It uses two sources from December 2026:

- **Ads:** how many of 71 job ads for lead, staff, principal and architect roles in India require the skill. Two thirds of the ads or more ask for Web API, relational databases, CI/CD, a cloud, architecture ownership and mentoring.
- **Interviews:** how many of 32 reported .NET interviews mention the topic.

A star (\*) after a number means that the number belongs to a wider group. For example, all SQL topics share one number. A dash (–) means that the topic was not counted on its own. Where a book joins several topics that were counted separately, the cell names each number. They can't be added up, because one ad can name several topics.

The numbers don't decide the ⭐ alone. Ads name broad skills and leave out basics such as dependency injection, while interview reports are few and arrive late. The choice also weighs how much a topic decides the level of an offer, and which topics help with the next ones. That part is judgment.

## 1. SQL Server

| # | Book | What it covers | Ads | Interviews | Why it is here | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | ⭐ [SQL Server: queries and stored procedures](topics/sql-server/queries/sql-server-queries-interview.md) | Joins, grouping, subqueries, CTEs, `EXISTS`, NULL, window functions, ranking, running totals, stored procedures, functions, temp tables and table variables, triggers, cursors, error handling | 53* | 17* | Interviews ask for queries written on the spot | ✅ |
| 2 | ⭐ [SQL Server: indexes and query tuning](topics/sql-server/indexes/sql-server-indexes-interview.md) | Clustered and non-clustered indexes, column order, execution plans, statistics, parameter sniffing, tuning step by step | 23 | 7 | The usual follow-up to every SQL question | ✅ |
| 3 | [SQL Server: transactions and locking](topics/sql-server/transactions/sql-server-transactions-interview.md) | ACID, isolation levels, blocking, deadlocks, row versioning, optimistic concurrency | 53* | 17* | Needed for EF Core, the outbox and booking systems | ✅ |

## 2. ASP.NET Core

| # | Book | What it covers | Ads | Interviews | Why it is here | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 4 | ⭐ [Dependency injection](topics/dotnet/dependency-injection/dependency-injection-interview.md) | Lifetimes, scopes, captive dependencies, `DbContext` in background work, disposal, options | 1 | 15* | Ads hardly name it, but interviewers ask it early | ✅ |
| 5 | ⭐ [The ASP.NET Core pipeline: middleware and filters](topics/dotnet/middleware/middleware-interview.md) | Order, short-circuiting, exception handling, filters, routing, correlation IDs | – | 15* | Asked together with dependency injection | ✅ |
| 6 | ⭐ Web API design | REST, status codes, validation, versioning, paging, idempotent requests, error format, OpenAPI, and when to choose gRPC, GraphQL, SignalR or webhooks | Web API 57, gRPC and others 4 | 8 | The most common skill in the ads after C# | ⬜ |
| 7 | ⭐ EF Core | Tracking, query translation, loading and N+1, paging, transactions, concurrency, migrations, query cost | 15 | 10 | Nearly every .NET project uses it, and it builds on SQL | ⬜ |
| 8 | ⭐ [Async and await in ASP.NET Core](topics/dotnet/async-await/async-await-interview.md) | Tasks, the thread pool, cancellation, deadlocks, starvation, shared data, background work | 3 | 5 | Explains slow servers under load, a favourite of senior interviewers | ✅ |
| 9 | Authentication and API security | Cookies, JWT, OAuth 2.0, OpenID Connect, roles, claims, policies, token renewal, OWASP, injection, XSS, CSRF, CORS, secrets, encryption, tenant isolation | Tokens 18, security 36 | – | Security is in half of the ads, and tokens are the common question | ⬜ |
| 10 | Testing .NET applications | Unit and integration tests, test doubles, testing an API with its database, what not to test | 26 | – | In a third of the ads, often as part of a coding round | ⬜ |

## 3. C# and design

| # | Book | What it covers | Ads | Interviews | Why it is here | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 11 | ⭐ Coding tasks and code review in C# | Arrays and strings, counting with a dictionary, stacks and queues, an LRU cache, testing your own code, finding faults in code of others | – | 17 | Reported as often as SQL, and reading alone doesn't prepare for it | ⬜ |
| 12 | ⭐ Object-oriented design and SOLID | Encapsulation, composition or inheritance, interfaces, the five principles, YAGNI, when not to follow a rule | 40* | 14* | Asked with an example from your own code | ⬜ |
| 13 | ⭐ Design patterns in C# | Strategy, factory, decorator, adapter, observer, mediator, repository, and when a pattern is too much | 32 | 14* | Often asked as "where did you use it, and why?" | ⬜ |
| 14 | Collections, IEnumerable and LINQ | Choosing a collection, deferred execution, `IEnumerable` or `IQueryable`, comparers, hashing | – | 11* | Common in first rounds | ⬜ |
| 15 | Memory and garbage collection | Stack and heap, generations, large objects, leaks, `IDisposable`, finding a leak, `Span<T>`, pooling, benchmarks, profiling | Performance 39* | 11* | A typical diagnosis question for experienced engineers | ⬜ |
| 16 | C# language features | Delegates, events, generics, variance, records, patterns, nullability, exceptions, expression trees | 71* | 11* | First-round questions with short follow-ups | ⬜ |

## 4. Microservices and distributed systems

| # | Book | What it covers | Ads | Interviews | Why it is here | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 17 | ⭐ Microservices and domain-driven design | Service borders, data ownership, calls between services, the modular monolith, splitting a monolith, when not to split, clean architecture, aggregates, bounded contexts, domain events | Microservices 46, clean architecture and DDD 17 | 13* | In most ads, and the "why?" questions go deep | ⬜ |
| 18 | ⭐ Messaging and Kafka | Queues and publish/subscribe, delivery guarantees, ordering, retries, dead letters, consumers that run in parallel, partitions, consumer groups, offsets, retention, Kafka or a queue | Messaging 25, Kafka 5 | 13* | The base for outbox, sagas and the cloud messaging services | ⬜ |
| 19 | ⭐ Outbox, inbox and idempotency | Dual writes, the outbox table, duplicate checks, ordering, clean-up | 1 | 13* | A classic staff question: the order was saved, but the event was lost | ⬜ |
| 20 | ⭐ Caching and Redis | Cache-aside, expiry, invalidation, cache stampede and how to prevent it, what happens when the cache is down | 6 | – | Ads and interview reports rarely name it, so its ⭐ is our judgment: it is part of most designs, and its failures lead to deep follow-ups | ⬜ |
| 21 | Resilience | Timeouts, retries, circuit breakers, bulkheads, rate limits, overload, graceful degradation | 21* | 13* | The follow-up to every call between services | ⬜ |
| 22 | Sagas and distributed transactions | Orchestration and choreography, compensation, failed compensation, two-phase commit | 1 | 13* | Builds on the outbox | ⬜ |
| 23 | Consistency and CQRS | CAP and PACELC, eventual consistency, quorums, leaders, distributed locks, separate models for reading and writing, projections, event sourcing, replay, the price | Distributed systems 21*, CQRS 3 | – | Deep follow-ups in design rounds, and knowing when not to use CQRS | ⬜ |

## 5. System design

| # | Book | What it covers | Ads | Interviews | Why it is here | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 24 | ⭐ System design: method and building blocks | Requirements, estimates, load balancing, caching, replication, sharding, queues, trade-offs, the 45 minutes | 56* | 13* | All nine reported staff interviews had a design round | ⬜ |
| 25 | System design: business systems | A payment system: exact states, failures halfway, checking the books. A booking system: the same seat for two people, holds that expire, a late payment, outside partners | 56* | – | Business systems are common in staff design rounds | ⬜ |
| 26 | System design: classic systems | A URL shortener, a chat, a news feed, a rate limiter with an API gateway, and data ingestion from many devices | 56* | – | Famous in question lists. The rate limiter and data ingestion were also reported at staff level | ⬜ |

## 6. AWS

There is no Azure book. AWS covers the cloud here, although 43 of the 71 ads require Azure and 22 require AWS. So each AWS book has one page with the matching Azure names, for example Service Bus for SQS and SNS, or Functions for Lambda. If your ad asks for Azure, learn these pages well.

| # | Book | What it covers | Ads | Interviews | Why it is here | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 27 | AWS messaging: SQS, SNS, EventBridge and Step Functions | Visibility timeout, dead letters, FIFO, fan-out, filters, choosing between the services, Standard and Express workflows, retry and catch, Map, compensation | AWS 22*, Step Functions 0 | 1* | Best learned right after messaging | ⬜ |
| 28 | AWS compute: Lambda, ECS and Fargate | Cold starts, concurrency, tasks and services, scaling, containers or functions | 22* | 1* | The AWS services that ads name first | ⬜ |
| 29 | AWS IAM and secrets | Identities, roles, trust, policy evaluation, access across accounts, KMS, Secrets Manager | 5 | 1* | Part of every AWS design | ⬜ |
| 30 | AWS storage and networking: S3, VPC and API Gateway | Bucket access, presigned URLs, multipart uploads, versions, lifecycle, events, subnets, security groups, NAT, endpoints, load balancer types, throttling | S3 7, networking 1 | 1* | The basics are enough for most backend roles | ⬜ |
| 31 | AWS databases: RDS, Aurora and DynamoDB | Failover, replicas, backups, connections, keys, access patterns, partitions, indexes, consistency, SQL or NoSQL | RDS and CloudWatch 6, NoSQL 16 | 1* | NoSQL is usually asked as a comparison, and the rest helps to run a system | ⬜ |

## 7. Running software

| # | Book | What it covers | Ads | Interviews | Why it is here | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 32 | Containers: Docker and Kubernetes | Images, layers, pods, deployments, probes, limits, scaling, configuration, networking | 34 | – | Required in almost half of the ads | ⬜ |
| 33 | CI/CD and infrastructure as code | Pipelines, quality gates, blue-green and canary, feature flags, rollback, database changes, Terraform, Bicep, CDK, state, modules, drift | CI/CD 49, infrastructure as code 10 | – | In most ads, but usually asked in little depth. Knowing one infrastructure tool is enough | ⬜ |
| 34 | Observability and production incidents | Logs, metrics, traces, OpenTelemetry, CloudWatch, alerts, root cause, first steps when a service is slow | 18 | – | Gives good answers to "how do you find it?" | ⬜ |

## 8. Front end

| # | Book | What it covers | Ads | Interviews | Why it is here | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 35 | JavaScript essentials | Closures, `this`, prototypes, promises, the event loop, equality, modules | 17 | 4 | The base for Angular and React, often asked as "what does this print?" | ⬜ |
| 36 | TypeScript | Narrowing, unions, generics, utility types, strictness, typing an API | 16 | – | Used by Angular and most React projects | ⬜ |
| 37 | Angular 1: components, forms and routing | Components, templates, injection, guards, interceptors, lazy loading, reactive forms, HTTP, splitting a large interface into micro-frontends | Angular 26, micro-frontends 2 | 6 | The front-end framework that the ads name most | ⬜ |
| 38 | Angular 2: RxJS | Observables, subjects, the flattening operators, errors, sharing, clean-up | 3 | 6* | Where Angular interviews go deep | ⬜ |
| 39 | Angular 3: change detection, signals and performance | Zones, OnPush, signals, signals or RxJS, zoneless applications, state | 26* | 6* | The question that separates experienced Angular developers | ⬜ |
| 40 | React | Components, state, effects, keys, why a component renders again, forms, context, state libraries, memoisation, server components, testing | 21 | 0 | In the ads, but in none of the interview reports | ⬜ |

## 9. Generative AI

| # | Book | What it covers | Ads | Interviews | Why it is here | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 41 | Generative AI 1: language models and prompting | Tokens, context, sampling, hallucination, prompts, structured output, cost, fine-tuning or not | 8* | – | The base of the next two. AI is a plus in nine more ads | ⬜ |
| 42 | Generative AI 2: embeddings and RAG | Embeddings, chunking, vector and hybrid search, reranking, grounding, access rights, why an answer is wrong | 8* | – | The AI system that .NET ads name most | ⬜ |
| 43 | Generative AI 3: agents, guardrails and evaluation | Tool calling, MCP, the agent loop, skills, prompt injection, human approval, test sets, monitoring | 8* | – | Central in AI roles, less in .NET roles | ⬜ |

## 10. Staff level

| # | Book | What it covers | Ads | Interviews | Why it is here | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 44 | Architecture decisions and technical leadership | Decision records, trade-offs, reviews, estimates, disagreement, mentoring, project stories, AI coding tools in a team: rules, reviewing generated code, data protection | Leadership 56*, AI coding tools 16 | – | Decides between a senior and a staff offer | ⬜ |
| 45 | Modernising .NET systems | From .NET Framework to .NET, the strangler pattern, moving data, risk, rollback | 17 | 13* | Common work at this level, and a good project story | ⬜ |

## Topics that touch each other

Each book explains what its reader needs. The full treatment has one home:

| Concept | Home | Other books |
| --- | --- | --- |
| Outbox, inbox, idempotency | 19. Outbox, inbox and idempotency | EF Core, messaging and the AWS books show only their own part |
| Retries and timeouts | 21. Resilience | The AWS books give the rules of each service |
| Isolation and locking | 3. SQL Server: transactions and locking | EF Core shows how to use it from code |
| Caching and cache stampede | 20. Caching and Redis | System design gives the short version |
| Prompt injection and guardrails | 43. Generative AI 3 | RAG covers access rights to documents |
| Delivery guarantees and ordering | 18. Messaging and Kafka | AWS messaging gives its own rules |
| Background services and scheduled jobs | 8. Async and await in ASP.NET Core | Dependency injection covers scopes in background work |

Something is missing? [Suggest a topic](CONTRIBUTING.md).
