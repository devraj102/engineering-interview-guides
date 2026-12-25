# Curriculum

One list, in order of priority. Start at number 1 and work down. Each topic is one interview book, and each book can be read alone.

- **High, 1 to 15:** learn these first.
- **Medium, 16 to 44:** learn these next, or earlier when a job ad names them.
- **Low, 45 to 64:** learn these when a job needs them.

**Status:** ✅ finished, ⬜ planned. Only finished topics have a link.

## How the order was decided

The list is for senior, staff and architect roles with C# and ASP.NET Core. It uses two sources from December 2026:

- **Ads:** how many of 71 job ads for lead, staff, principal and architect roles in India require the skill. Two thirds of the ads or more ask for Web API, relational databases, CI/CD, a cloud, architecture ownership and mentoring.
- **Interviews:** how many of 32 reported .NET interviews mention the topic.

A star (\*) means that the number belongs to a wider group. For example, all SQL topics share one number. A dash (–) means that the topic was not counted on its own.

The numbers don't decide the order alone. Ads name broad skills and leave out basics such as dependency injection, while interview reports are few and arrive late. The final order also weighs how much a topic decides the level of an offer, and which topics help with the next ones. That part is judgment.

## High priority

| # | Topic | What it covers | Ads | Interviews | Why it is here | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | Coding tasks and code review in C# | Arrays and strings, counting with a dictionary, stacks and queues, an LRU cache, testing your own code, finding faults in code of others | – | 17 | Reported as often as SQL, and reading alone doesn't prepare for it | ⬜ |
| 2 | SQL Server: writing queries | Joins, grouping, subqueries, CTEs, `EXISTS`, NULL, window functions, ranking, running totals | 53* | 17* | Interviews ask for queries written on the spot | ⬜ |
| 3 | SQL Server: indexes and query tuning | Clustered and non-clustered indexes, column order, execution plans, statistics, parameter sniffing, tuning step by step | 23 | 7 | The usual follow-up to every SQL question | ⬜ |
| 4 | Dependency injection | Lifetimes, scopes, captive dependencies, `DbContext` in background work, disposal, options | 1 | 15* | Ads hardly name it, but interviewers ask it early | ⬜ |
| 5 | The ASP.NET Core pipeline: middleware and filters | Order, short-circuiting, exception handling, filters, routing, correlation IDs | – | 15* | Asked together with dependency injection | ⬜ |
| 6 | Object-oriented design and SOLID | Encapsulation, composition or inheritance, interfaces, the five principles, YAGNI, when not to follow a rule | 40* | 14* | Asked with an example from your own code | ⬜ |
| 7 | Microservices | Borders, data ownership, calls between services, the modular monolith, splitting a monolith, when not to split | 46 | 13* | In most ads, and the "why?" questions go deep | ⬜ |
| 8 | Web API design | REST, status codes, validation, versioning, paging, idempotent requests, error format, OpenAPI | 57 | 8 | The most common skill in the ads after C# | ⬜ |
| 9 | EF Core | Tracking, query translation, loading and N+1, paging, transactions, concurrency, migrations, query cost | 15 | 10 | Nearly every .NET project uses it, and it builds on SQL | ⬜ |
| 10 | [Async and await in ASP.NET Core](topics/dotnet/async-await/async-await-interview.md) | Tasks, the thread pool, cancellation, deadlocks, starvation, shared data | 3 | 5 | Explains slow servers under load, a favourite of senior interviewers | ✅ |
| 11 | Messaging and event-driven architecture | Queues and publish/subscribe, delivery guarantees, ordering, retries, dead letters, consumers that run in parallel | 25 | 13* | The base for outbox, sagas and the cloud messaging services | ⬜ |
| 12 | Outbox, inbox and idempotency | Dual writes, the outbox table, duplicate checks, ordering, clean-up | 1 | 13* | A classic staff question: the order was saved, but the event was lost | ⬜ |
| 13 | System design: method and building blocks | Requirements, estimates, load balancing, caching, replication, sharding, queues, trade-offs, the 45 minutes | 56* | 13* | All nine reported staff interviews had a design round | ⬜ |
| 14 | Design patterns in C# | Strategy, factory, decorator, adapter, observer, mediator, repository, and when a pattern is too much | 32 | 14* | Often asked as "where did you use it, and why?" | ⬜ |
| 15 | Azure for .NET engineers | App Service, Functions, Service Bus, Azure SQL, Key Vault, API Management, Entra ID, and the AWS match for each | 43 | 7 | Asked for twice as often as AWS | ⬜ |

## Medium priority

| # | Topic | What it covers | Ads | Interviews | Why it is here | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 16 | Architecture decisions and technical leadership | Decision records, trade-offs, reviews, estimates, disagreement, mentoring, project stories | 56* | – | Decides between a senior and a staff offer | ⬜ |
| 17 | Authentication and authorization | Cookies, JWT, OAuth 2.0, OpenID Connect, roles, claims, policies, token renewal | 18 | – | Security is in half of the ads, and tokens are the common question | ⬜ |
| 18 | SQL Server: transactions and locking | ACID, isolation levels, blocking, deadlocks, row versioning, optimistic concurrency | 53* | 17* | Needed for EF Core, the outbox and booking systems | ⬜ |
| 19 | Collections, IEnumerable and LINQ | Choosing a collection, deferred execution, `IEnumerable` or `IQueryable`, comparers, hashing | – | 11* | Common in first rounds | ⬜ |
| 20 | Resilience | Timeouts, retries, circuit breakers, bulkheads, rate limits, overload, graceful degradation | 21* | 13* | The follow-up to every call between services | ⬜ |
| 21 | Containers: Docker and Kubernetes | Images, layers, pods, deployments, probes, limits, scaling, configuration, networking | 34 | – | Required in almost half of the ads | ⬜ |
| 22 | CI/CD and safe releases | Pipelines, quality gates, blue-green and canary, feature flags, rollback, database changes | 49 | – | In most ads, but usually asked in little depth | ⬜ |
| 23 | Memory and garbage collection | Stack and heap, generations, large objects, leaks, `IDisposable`, finding a leak | – | 11* | A typical diagnosis question for experienced engineers | ⬜ |
| 24 | Application security for APIs | OWASP, injection, XSS, CSRF, CORS, secrets, encryption, tenant isolation | 36 | – | In half of the ads | ⬜ |
| 25 | Modernising .NET systems | From .NET Framework to .NET, the strangler pattern, moving data, risk, rollback | 17 | 13* | Common work at this level, and a good project story | ⬜ |
| 26 | Angular 1: components, forms and routing | Components, templates, injection, guards, interceptors, lazy loading, reactive forms, HTTP | 26 | 6 | The front-end framework that the ads name most | ⬜ |
| 27 | Angular 2: RxJS | Observables, subjects, the flattening operators, errors, sharing, clean-up | 3 | 6* | Where Angular interviews go deep | ⬜ |
| 28 | Angular 3: change detection, signals and performance | Zones, OnPush, signals, signals or RxJS, zoneless applications, state | 26* | 6* | The question that separates experienced Angular developers | ⬜ |
| 29 | JavaScript essentials | Closures, `this`, prototypes, promises, the event loop, equality, modules | 17 | 4 | The base for Angular and React, often asked as "what does this print?" | ⬜ |
| 30 | TypeScript | Narrowing, unions, generics, utility types, strictness, typing an API | 16 | – | Used by Angular and most React projects | ⬜ |
| 31 | AWS messaging: SQS, SNS and EventBridge | Visibility timeout, dead letters, FIFO, fan-out, filters, choosing between the three | 22* | 1* | Best learned right after messaging | ⬜ |
| 32 | AWS compute: Lambda, ECS and Fargate | Cold starts, concurrency, tasks and services, scaling, containers or functions | 22* | 1* | The AWS services that ads name first | ⬜ |
| 33 | AWS IAM and secrets | Identities, roles, trust, policy evaluation, access across accounts, KMS, Secrets Manager | 5 | 1* | Part of every AWS design | ⬜ |
| 34 | Generative AI 1: language models and prompting | Tokens, context, sampling, hallucination, prompts, structured output, cost, fine-tuning or not | 8* | – | The base of the next two. AI is a plus in nine more ads | ⬜ |
| 35 | Generative AI 2: embeddings and RAG | Embeddings, chunking, vector and hybrid search, reranking, grounding, access rights, why an answer is wrong | 8* | – | The AI system that .NET ads name most | ⬜ |
| 36 | Generative AI 3: agents, guardrails and evaluation | Tool calling, MCP, the agent loop, skills, prompt injection, human approval, test sets, monitoring | 8* | – | Central in AI roles, less in .NET roles | ⬜ |
| 37 | Testing .NET applications | Unit and integration tests, test doubles, testing an API with its database, what not to test | 26 | – | In a third of the ads, often as part of a coding round | ⬜ |
| 38 | Observability and production incidents | Logs, metrics, traces, OpenTelemetry, alerts, root cause, first steps when a service is slow | 18 | – | Gives good answers to "how do you find it?" | ⬜ |
| 39 | Sagas and distributed transactions | Orchestration and choreography, compensation, failed compensation, two-phase commit | 1 | 13* | Builds on the outbox | ⬜ |
| 40 | C# language features | Delegates, events, generics, variance, records, patterns, nullability, exceptions, expression trees | 71* | 11* | First-round questions with short follow-ups | ⬜ |
| 41 | React 1: hooks and rendering | Components, state, effects, keys, why a component renders again, forms | 21 | 0 | In the ads, but in none of the interview reports | ⬜ |
| 42 | Clean architecture and domain-driven design | Layers, dependencies, aggregates, bounded contexts, domain events, when it is too much | 17 | – | Named by architects, and useful for service borders | ⬜ |
| 43 | Design a payment system | Idempotency, exact states, failures halfway, checking the books | 56* | – | Business systems are common in staff design rounds | ⬜ |
| 44 | Design a booking system | The same seat for two people, holds that expire, a late payment, outside partners | 56* | – | Reported in staff interviews | ⬜ |

## Low priority

| # | Topic | What it covers | Ads | Interviews | Why it is here | Status |
| --- | --- | --- | --- | --- | --- | --- |
| 45 | Caching and Redis | Cache-aside, expiry, invalidation, stampedes, what happens when the cache is down | 6 | – | Part of most designs, rarely a topic of its own | ⬜ |
| 46 | NoSQL: Cosmos DB and DynamoDB | Keys, access patterns, partitions, indexes, consistency, SQL or NoSQL | 16 | – | Usually asked as a comparison | ⬜ |
| 47 | SQL Server programming | Stored procedures, functions, temp tables and table variables, triggers, cursors, error handling | 53* | 17* | More common in older systems | ⬜ |
| 48 | Consistency in distributed systems | CAP and PACELC, eventual consistency, quorums, leaders, distributed locks | 21* | – | Deep follow-ups in design rounds | ⬜ |
| 49 | Infrastructure as code | Terraform, Bicep, CDK, state, modules, drift | 10 | – | Knowing one tool is enough | ⬜ |
| 50 | AI coding tools in a team | Copilot, Claude Code, reviewing generated code, rules, data protection, measuring the effect | 16 | – | New in the ads, and still short in interviews | ⬜ |
| 51 | Amazon S3 | Access, presigned URLs, multipart uploads, versions, lifecycle, events | 7 | 1* | Easy to learn | ⬜ |
| 52 | AWS networking: VPC, load balancers and API Gateway | Subnets, security groups, NAT, endpoints, load balancer types, throttling | 1 | 1* | The basics are enough for most backend roles | ⬜ |
| 53 | Design a rate limiter and an API gateway | Token bucket, shared counters, what to do when the store is down | 56* | – | A short design question, reported at staff level | ⬜ |
| 54 | Design a data ingestion system | Many devices, bursts, partitions, late data, a dashboard | 56* | – | Reported in one staff interview | ⬜ |
| 55 | CQRS and event sourcing | Separate models for reading and writing, projections, replay, the price | 3 | – | Know when not to use it | ⬜ |
| 56 | Kafka | Topics, partitions, consumer groups, offsets, retention, Kafka or a queue | 5 | – | Only when the ad names it | ⬜ |
| 57 | Background services and scheduled jobs | Hosted services, scopes, graceful shutdown, several instances, job libraries | – | – | Partly covered by dependency injection and async | ⬜ |
| 58 | gRPC, GraphQL and real-time APIs | Contracts, streaming, SignalR, WebSockets, server-sent events, webhooks | 4 | – | Usually one comparison question | ⬜ |
| 59 | AWS Step Functions | Standard and Express, retry and catch, Map, compensation | 0 | 1* | In none of the ads by name | ⬜ |
| 60 | RDS, Aurora and CloudWatch | Failover, replicas, backups, connections, logs, metrics, alarms | 6 | 1* | Useful for running a system, rare in interviews | ⬜ |
| 61 | React 2: state and performance | Context, state libraries, memoisation, server components, testing | 21* | 0 | For roles where React is the main skill | ⬜ |
| 62 | High-performance .NET | `Span<T>`, pooling, allocations, benchmarks, profiling | 39* | – | Only for products with special speed needs | ⬜ |
| 63 | Micro-frontends and front-end architecture | Splitting an interface, module federation, shared design, releases | 2 | – | For front-end leads | ⬜ |
| 64 | Design a URL shortener, a chat and a news feed | Unique IDs, open connections, fan-out, ranking | 56* | – | Famous in question lists, rare in the reports | ⬜ |

## The same topics by subject

The numbers are the places in the list above.

| Subject | Topics |
| --- | --- |
| .NET and C# | 1, 4, 5, 8, 9, 10, 17, 19, 23, 24, 25, 37, 40, 57, 62 |
| Databases | 2, 3, 18, 46, 47 |
| Design and leadership | 6, 14, 16, 42 |
| Distributed systems and system design | 7, 11, 12, 13, 20, 39, 43, 44, 45, 48, 53, 54, 55, 56, 58, 64 |
| Azure | 15 |
| AWS | 31, 32, 33, 51, 52, 59, 60 |
| Running software | 21, 22, 38, 49 |
| Angular | 26, 27, 28 |
| JavaScript, TypeScript and React | 29, 30, 41, 61, 63 |
| Generative AI | 34, 35, 36, 50 |

## Topics that touch each other

Each book explains what its reader needs. The full treatment has one home:

| Concept | Home | Other books |
| --- | --- | --- |
| Outbox, inbox, idempotency | Outbox, inbox and idempotency | EF Core, messaging and the AWS and Azure books show only their own part |
| Retries and timeouts | Resilience | The cloud books give the rules of each service |
| Isolation and locking | SQL Server: transactions and locking | EF Core shows how to use it from code |
| Caching | Caching and Redis | System design gives the short version |
| Prompt injection and guardrails | Generative AI 3 | RAG covers access rights to documents |
| Delivery guarantees and ordering | Messaging and event-driven architecture | Kafka and AWS messaging give their own rules |

Something is missing? [Suggest a topic](CONTRIBUTING.md).
