# AWS

*From your first server to a senior interview, for .NET engineers*

Last updated: 23 December 2026

This book follows one small online shop as it moves to Amazon Web Services (AWS) and grows. The shop has an Angular website, an API written in ASP.NET Core and a SQL Server database. At first, everything runs on one server. Each chapter starts with a problem the shop runs into, explains the AWS service that solves it, and then looks at what that service costs and how it can fail.

Read it in order. New words are explained where they first appear, and all the short forms are listed again near the end. Every chapter closes with questions an interviewer may ask. They start simply and get harder, the way a real interview does. If you already work with AWS, read the start of each chapter quickly and spend your time on those questions. A one-page cheat sheet at the back is for the day of the interview.

<!-- toc -->

- [What you rent, and what stays your job](#what-you-rent-and-what-stays-your-job)
  - [Where your things run](#where-your-things-run)
  - [Doing it yourself, or paying AWS to do it](#doing-it-yourself-or-paying-aws-to-do-it)
  - [Who is responsible for security](#who-is-responsible-for-security)
- [Putting the shop online](#putting-the-shop-online)
  - [One server](#one-server)
  - [Several servers behind one address](#several-servers-behind-one-address)
  - [Adding and removing copies automatically](#adding-and-removing-copies-automatically)
  - [Containers: the same package everywhere](#containers-the-same-package-everywhere)
  - [Choosing where your code runs](#choosing-where-your-code-runs)
- [Keeping the private parts private](#keeping-the-private-parts-private)
  - [Your own network inside AWS](#your-own-network-inside-aws)
  - [How private servers reach the outside](#how-private-servers-reach-the-outside)
  - [Two kinds of locks](#two-kinds-of-locks)
  - [When the API can't reach the database](#when-the-api-cant-reach-the-database)
- [Deciding who can do what](#deciding-who-can-do-what)
  - [Identities and permissions](#identities-and-permissions)
  - [Roles instead of passwords for programs](#roles-instead-of-passwords-for-programs)
  - [Giving only what is needed](#giving-only-what-is-needed)
  - [Passwords and encryption keys](#passwords-and-encryption-keys)
- [Storing files](#storing-files)
  - [A place for files, not a disk](#a-place-for-files-not-a-disk)
  - [How S3 behaves](#how-s3-behaves)
  - [Letting customers upload safely](#letting-customers-upload-safely)
  - [Paying less for old files](#paying-less-for-old-files)
- [Storing orders and customers](#storing-orders-and-customers)
  - [A managed SQL database](#a-managed-sql-database)
  - [Staying up, going faster, and getting data back](#staying-up-going-faster-and-getting-data-back)
  - [Remembering answers in a cache](#remembering-answers-in-a-cache)
  - [When a different kind of database fits better](#when-a-different-kind-of-database-fits-better)
- [Running code only when it is needed](#running-code-only-when-it-is-needed)
  - [Code that waits for an event](#code-that-waits-for-an-event)
  - [How Lambda grows](#how-lambda-grows)
  - [The delay when a new copy starts](#the-delay-when-a-new-copy-starts)
  - [Too many connections to the database](#too-many-connections-to-the-database)
  - [What Lambda can't do](#what-lambda-cant-do)
- [Letting each part work at its own pace](#letting-each-part-work-at-its-own-pace)
  - [A queue: work waiting to be done](#a-queue-work-waiting-to-be-done)
  - [The same message can arrive twice](#the-same-message-can-arrive-twice)
  - [One event, several listeners](#one-event-several-listeners)
  - [A complete example](#a-complete-example)
- [Serving customers quickly and safely](#serving-customers-quickly-and-safely)
  - [Copies close to the customer](#copies-close-to-the-customer)
  - [The front door for your API](#the-front-door-for-your-api)
  - [Signing customers in](#signing-customers-in)
- [Releasing changes without fear](#releasing-changes-without-fear)
  - [Describe the system in files](#describe-the-system-in-files)
  - [Replacing the running version](#replacing-the-running-version)
- [Finding out what went wrong](#finding-out-what-went-wrong)
  - [Three kinds of information](#three-kinds-of-information)
  - [Watch what customers feel](#watch-what-customers-feel)
  - [When the shop is slow at 2 p.m.](#when-the-shop-is-slow-at-2-pm)
- [Planning for a very bad day](#planning-for-a-very-bad-day)
  - [Two questions for the business](#two-questions-for-the-business)
  - [Designing for things to fail](#designing-for-things-to-fail)
- [Keeping the bill under control](#keeping-the-bill-under-control)
- [Bringing it all together](#bringing-it-all-together)
  - [How to answer a design question](#how-to-answer-a-design-question)
  - [What experienced interviewers listen for](#what-experienced-interviewers-listen-for)
  - [How the answer grows with the job](#how-the-answer-grows-with-the-job)
  - [Your own stories](#your-own-stories)
- [Test yourself](#test-yourself)
  - [Practise a full design](#practise-a-full-design)
- [Words and short forms](#words-and-short-forms)
- [Cheat sheet](#cheat-sheet)
- [Sources](#sources)

<!-- /toc -->

## What you rent, and what stays your job

Before the cloud, putting a shop online meant buying servers. You had to guess how busy the busiest day would be, pay for that much hardware, and look after it even when nobody was shopping.

AWS rents you the same things by the hour, by the request or by the gigabyte. If the shop needs ten servers for a festival sale, it rents ten and gives eight back the next day. That is the main idea of the cloud. The rest of this book is about renting the right things and connecting them safely.

### Where your things run

When you create something in AWS, you usually choose a **Region**. A Region is a geographic area, such as Mumbai or Ireland. Choose one close to your customers, because distance makes every request slower. Also check that the law allows your data to be stored there, and that the services you need are available in it.

Inside a Region there are several **Availability Zones**, usually three or more. Each zone is one or more data centers with its own power and network. Think of a Region as a city, and the zones as buildings in different parts of that city. A power cut in one building doesn't stop the others.

This matters from the first day. If the shop runs in one zone and that zone has a problem, the shop is closed. If it runs in two, customers may not notice.

### Doing it yourself, or paying AWS to do it

You can rent a plain server and install SQL Server on it. Then you install the updates, take the backups and get the phone call when the disk is full. Or you can rent a **managed** database, where AWS does most of that work and you only use it.

A managed service usually costs more per hour. It also saves people's time, which is often the more expensive part. For a small team, managed is normally the right choice. Run it yourself when you need control that the managed service doesn't give you.

### Who is responsible for security

AWS calls this the **shared responsibility model**. AWS protects the buildings, the hardware and the services themselves. You protect what you put in them: your data, your code, your passwords, and the rules about who can get in.

The line moves with the service. On a server you rent, you must install the security updates for the operating system. On a fully managed service, AWS does that. But one thing never moves: if you make a folder of customer invoices public, that is your mistake, not theirs.

#### In the interview

**"What is the difference between a Region and an Availability Zone?"**

A Region is a geographic area, such as Mumbai. An Availability Zone is a separate group of data centers inside that Region. I use several zones so that one failure doesn't stop the system. I choose the Region for distance to users, data laws, price and the services available there.

**"When would you not use a managed service?"**

When I need something it doesn't allow, such as a special setting, a plug-in or a version it doesn't support, or when we are so large that running it ourselves is clearly cheaper. In that second case I'd include the engineers' time in the calculation, because people often forget it.

**"You are asked to design a system on AWS. What do you do first?"**

I ask questions before I name any service. How many users, and when are they busiest? How much data? How long may it be down? How much data could the business stand to lose? What does the law require, and what is the budget? The answers decide the design.

**Say this:** "Before I name any service, I ask about traffic, data, how long it may be down, and how much data we can afford to lose."

## Putting the shop online

The shop starts in the simplest way: one rented server that runs everything.

### One server

A rented server is called an **EC2 instance**. EC2 stands for Elastic Compute Cloud. You choose its size, its operating system and its disk, and a minute later you can sign in to it. You can install anything you like, and you must look after all of it.

One server is fine for a test. For a real shop, it has three problems. If it stops, the shop is closed. If too many customers arrive, it becomes slow. And every update means a short break in service.

### Several servers behind one address

The answer to all three is to run two or more copies of the application. But customers need one address, so something must stand in front and share out the visitors. That is a **load balancer**.

![From one server to several copies in two zones](images/aws-one-to-many.svg)

*With copies in two zones, one can fail or be updated while the other keeps serving customers.*

The load balancer regularly asks each server, "Are you healthy?" by calling a small page called a **health check**. If a server doesn't answer, the load balancer stops sending customers to it.

Keep that health page simple. Imagine it also checks the database, and the database becomes slow for a minute. Every server fails its health check at the same moment, the load balancer removes them all, and a slow shop becomes a closed shop.

AWS has two main kinds of load balancer. The **Application Load Balancer** understands web requests, so it can send `/api` to one group of servers and `/images` to another. This is the usual choice for websites and APIs. The **Network Load Balancer** works at a lower level, with plain network connections. Use it for very high traffic, for fixed addresses, or for traffic that isn't web traffic.

### Adding and removing copies automatically

**Auto Scaling** adds copies when the shop is busy and removes them when it is quiet. It also replaces a copy that has failed. You tell it what to watch, such as the average processor use or the number of requests each copy receives.

Three things are easy to miss:

- **New copies take time.** Starting one can take a minute or more, so add them before a sale begins, not after customers arrive.
- **Copies must not keep anything important to themselves.** If a customer's basket is stored in the memory of server A, it is lost when the next request goes to server B. Keep such data in a database or a shared cache. An application built this way is called **stateless**.
- **More copies mean more work for the database.** Twenty copies of the API can overload a database that was comfortable with two. Scaling often moves the problem instead of removing it.

### Containers: the same package everywhere

Setting up servers by hand leads to small differences between them, and then to "it works on my machine". A **container** solves this. It packs the application together with everything it needs to run, so the same package runs on a laptop, in testing and in production.

Something has to start the containers, restart them when they stop, and place new versions. On AWS there are two main choices:

- **Elastic Container Service (ECS)** is Amazon's own and is simpler to learn. One running copy of your container is called a **task**.
- **Elastic Kubernetes Service (EKS)** runs Kubernetes, a very powerful system used across the industry. It gives you more options and noticeably more work.

Both can run on servers you manage, or on **Fargate**. With Fargate you say how much processor and memory each container needs, and AWS finds the machine. There is no server for you to update.

### Choosing where your code runs

The fourth option is **Lambda**, which runs code only when something happens. It has its own chapter later:

| | You look after | A good fit when | The main drawback |
| --- | --- | --- | --- |
| EC2 (a server) | The server, its updates and your application | You need special software, hardware or full control | The most work for your team |
| ECS with Fargate (containers) | The container only | A web API or background worker runs all day | Adding copies takes longer than with Lambda |
| EKS (Kubernetes) | The container and much of the platform around it | The company already knows Kubernetes | Hard to run well with a small team |
| Lambda (code on demand) | Only your code | Work arrives in bursts, or only now and then | Time limits, and a delay when a new copy starts |

The shop's API has customers all day, so containers on Fargate are a sensible start.

#### In the interview

**"What does a load balancer do?"**

It gives users one address and shares their requests between several copies of the application. It stops using a copy that fails its health check. So we can survive a failure, handle more traffic and release updates without closing.

**"Your application runs on four servers, and users are being signed out at random. Why?"**

Each server probably keeps the sign-in session in its own memory, so a user loses it when the next request goes to another server. I'd move the session to a shared cache, or use a signed token that any server can check. The load balancer can also keep each user on one server, called sticky sessions, but users still lose their session when that server stops.

**"Would you use Fargate, EC2, Kubernetes or Lambda for a .NET API?"**

With steady traffic I start with containers on Fargate, because there are no servers to update. I'd choose Lambda if traffic came in bursts with long quiet periods, and EC2 if we needed control over the machine. I'd choose Kubernetes when the company already runs it. If two options look close, I'd compare the monthly cost at our real traffic.

**"You need six servers at peak and must survive losing a zone. How many do you run?"**

With three zones, nine: three in each, so six remain when one zone fails. With two zones, twelve. I wouldn't plan to add servers after the failure, because every other customer in that zone will be asking for capacity at the same moment.

**Say this:** "For a steady .NET API, I start with containers on Fargate. I move to Lambda when traffic comes in bursts, or to EC2 when I need control over the machine."

## Keeping the private parts private

The shop now has an API and a database. Customers need to reach the website. Nobody on the internet should be able to reach the database.

### Your own network inside AWS

A **Virtual Private Cloud (VPC)** is your own private network inside AWS. You divide it into smaller parts called **subnets**, and each subnet sits in one Availability Zone.

There are two kinds. A **public subnet** has a route to the internet, through a component called an **internet gateway**. A **private subnet** doesn't have that route. That is the only difference between them, and interviewers like to check that you know it.

![Only the load balancer faces the internet](images/aws-vpc-layout.svg)

*Customers reach the load balancer. The API and the database have no public address.*

So the usual design is simple. The load balancer goes in the public subnets, because customers must reach it. The API and the database go in private subnets.

### How private servers reach the outside

The API has no public address, but it still needs to call a payment provider. A **NAT gateway** makes this possible. NAT stands for network address translation. It lets private servers start a connection to the internet, and doesn't let anyone on the internet start one to them.

Put one NAT gateway in each zone. If both zones share one, a failure in its zone cuts off the other zone as well.

A NAT gateway charges for every gigabyte that passes through it, and this often surprises people. If the API reads thousands of product images from Amazon's file storage, that traffic may go through the NAT gateway, and you pay for it. A **VPC endpoint** is a private door from your network directly to an AWS service. For file storage (S3) and for a database called DynamoDB, there is a type called a **gateway endpoint** that has no extra charge.

### Two kinds of locks

A **security group** is a list of who may connect to one resource, such as a database. A **network access control list (network ACL)** is a list of rules for a whole subnet.

| | Security group | Network access control list |
| --- | --- | --- |
| What it protects | One resource, such as a database or a container | Every resource in a subnet |
| When you allow a request in | The reply is allowed out automatically | You must also write a rule for the reply |
| What rules can do | Only allow | Allow or block |
| When to use it | Every day, for everything | Now and then, such as to block a range of addresses |

A security group can refer to another security group instead of an address. For the shop's database, the rule is: "Allow port 1433 from anything in the API's security group." Port 1433 is the one SQL Server listens on. When Auto Scaling adds five new copies of the API, they join the group and can connect at once. Nobody has to edit a list of addresses.

### When the API can't reach the database

This happens to everyone, so it is a favourite question. Read the error first, because it tells you where to look. If the connection **times out**, something in the network is probably blocking it silently. If it is **refused**, or the login fails, you did reach the machine, so the problem is in the database or the application.

For a timeout, work from the simple to the unusual:

1. Does the database's name turn into a private address?
2. Does the database's security group allow the API's security group on the right port?
3. Is there a route between the two subnets, and do the network access control lists allow traffic in both directions?

If all of that is right, check the login, the encryption settings, and whether the database has reached its maximum number of connections.

#### In the interview

**"What makes a subnet public?"**

Its route to an internet gateway. A resource in it also needs a public address before the internet can reach it. A subnet without that route is private, whatever we call it.

**"What is the difference between a security group and a network access control list?"**

A security group protects one resource, can only allow traffic, and remembers connections, so replies are allowed automatically. A network access control list protects a whole subnet, can also block traffic, and doesn't remember connections, so I must allow the reply too. I use security groups for nearly everything.

**"Your NAT gateway bill is very high. What do you do?"**

I find out what is moving through it. Network flow logs show where the traffic goes, and it's often file storage, container images or logs. For S3 and DynamoDB I'd add a gateway endpoint, which has no extra charge. For other busy services I'd compare the price of a private endpoint with what we pay now. I wouldn't move servers to a public subnet to save money.

**"The database is in a private subnet. Is it secure?"**

It's a good start, but it is only one layer. If someone breaks into the API, they are already inside the network. I also want the database to accept only the API's security group, a login with limited rights, encryption, passwords that change, and a record of who did what.

**Say this:** "I allow traffic by security group, not by address, so the rule is still correct after the system grows."

## Deciding who can do what

The shop now has a team of five and an API that must read files, send messages and open a database. Not everyone should be able to do everything. This chapter matters more than most, because many serious cloud incidents begin with too much access or a stolen key.

### Identities and permissions

**Identity and Access Management (IAM)** is the part of AWS that answers one question, millions of times a day: may this person or program do this action on this resource?

The answer comes from **policies**, which are small documents that list what is allowed. AWS reads them in a fixed order:

1. At the start, everything is refused.
2. If any policy says **deny**, the answer is no, and nothing can change that.
3. Otherwise, if a policy says **allow**, the answer is yes.

So "deny" always wins over "allow". If a permission looks correct but still fails, look for a deny somewhere else.

### Roles instead of passwords for programs

A person signs in with a password. How does the API prove who it is? The old way was an **access key**, which is a kind of username and password for programs. The trouble is that a key works until somebody deletes it. Keys end up in source code, on laptops and in chat messages, and criminals search GitHub for them all day.

The better way is a **role**. A role is an identity that a program can borrow for a short time. AWS gives the program temporary credentials and replaces them automatically before they expire. There is nothing to store and nothing to leak in your configuration. The AWS library for .NET finds these credentials by itself.

Use the same idea everywhere:

- **Your application** uses the role attached to its container, function or server.
- **Your team** signs in through one central place, called IAM Identity Center, with a second proof such as a code on their phone.
- **Your release pipeline**, such as GitHub Actions, can borrow a role for a few minutes. This uses a standard called OpenID Connect. Limit it to your own repository and branch.

There is one trap with containers on ECS. Each task has **two** roles. The **task role** is for your code: reading a file, sending a message. The **task execution role** is for ECS itself: downloading your container image, reading secrets at the start and writing logs. If your code gets "access denied", look at the task role. If the container won't start at all, look at the execution role.

### Giving only what is needed

This is called **least privilege**. The shop's invoice service needs to read and write invoices. It doesn't need to delete product photos. Its policy should say exactly that:

```json
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Sid": "ReadAndWriteInvoices",
      "Effect": "Allow",
      "Action": ["s3:GetObject", "s3:PutObject"],
      "Resource": "arn:aws:s3:::example-invoices/invoices/*"
    },
    {
      "Sid": "ListInvoicesOnly",
      "Effect": "Allow",
      "Action": "s3:ListBucket",
      "Resource": "arn:aws:s3:::example-invoices",
      "Condition": { "StringLike": { "s3:prefix": "invoices/*" } }
    }
  ]
}
```

The long text that starts with `arn` is an **Amazon Resource Name**, the full address of one thing in AWS. Notice that the two are different. Reading and writing are actions on the **files**, so that address ends with `/*`. Listing is an action on the **bucket** that holds them, so that address doesn't. Mixing these up is one of the most common reasons for "access denied".

Policies can be attached to two sides. An **identity policy** is attached to the role and says what it may do. A **resource policy** is attached to the thing itself, such as a storage bucket, and says who may use it. Inside one AWS account, an allow on either side is usually enough. When the two are in **different accounts**, both sides must agree.

Larger companies also set limits from above. A **service control policy** sets the maximum that anyone in an account can do, even its administrators. A **permissions boundary** does the same for one role. Neither of them gives any permission. They only limit what other policies can give.

### Passwords and encryption keys

The API still needs the database password. Don't put it in the code or in a settings file. AWS has two places for it. **Secrets Manager** can also change the password regularly for you, and charges a monthly fee for each secret. **Parameter Store** is simpler, suits ordinary settings and basic secrets, and its standard level is free.

Read the secret when the application starts, and keep it in memory for a few minutes. If a database login suddenly fails, read it again, because it may have just been changed.

**Encryption** makes data unreadable without a key. AWS keeps those keys in the **Key Management Service (KMS)**. To read an encrypted file, a program needs two permissions: one for the file and one for the key. People often forget the second, and get an "access denied" that makes no sense until they check the key.

#### In the interview

**"What is the difference between a user and a role?"**

A user is a fixed identity, often with long-lived credentials. A role is borrowed for a short time, and its credentials expire by themselves. I use roles for all software, and for people I use central sign-in, which also gives them temporary access.

**"The policy allows it, but you still get 'access denied'. What do you check?"**

First the exact action and address in the error, because file and bucket addresses are easy to mix up. Then a deny somewhere else, such as in the bucket's own policy or a service control policy. Then the encryption key, if the file is encrypted. If the file is in another account, that account must allow it too. CloudTrail, the record of actions in an AWS account, shows which identity made the call. I'd never add "allow everything" to see if it helps.

**"A developer pushed an access key to a public GitHub repository, then deleted the commit two minutes later. What now?"**

I treat the key as stolen, because automated programs find keys within minutes. I disable it at once, then check CloudTrail for what it was used for and remove anything created with it. I tell the security team. To stop it happening again, I'd remove long-lived keys completely and add a check that blocks a push containing a secret.

**Say this:** "I never give software an access key. It gets a role with only the permissions it needs, and I can show you the policy."

## Storing files

The shop has thousands of product photos, and customers upload their own pictures. They can't live on the API's own disk. Containers come and go, and their local files disappear with them.

### A place for files, not a disk

**Simple Storage Service (S3)** stores files and gives each one a web address. A file is called an **object**, and objects live in a container called a **bucket**. You don't choose a size. You put files in and pay for what you store and for the requests you make.

S3 isn't the only kind of storage, and interviewers may ask how it differs from the other two:

| | What it is like | Use it for |
| --- | --- | --- |
| S3 | A huge online store for files, reached over the web | Photos, documents, backups, website files, logs |
| Elastic Block Store (EBS) | A hard disk plugged into one server | The disk of a server, or a database you run yourself |
| Elastic File System (EFS) | A shared network folder | Several servers that need the same folder at the same time |

### How S3 behaves

S3 looks like folders and files, but it works a little differently:

- **There are no real folders.** `invoices/2026/1.pdf` is simply one long name with slashes in it.
- **You always read the latest version.** As soon as a write succeeds, the next read returns the new file. Many older articles say you may see the old one for a while. That stopped being true in December 2020.
- **If two people save the same name, the last one wins.** There is no lock and no warning. When that matters, ask S3 to save the file only if nothing with that name exists.
- **Versioning keeps the older copies.** Turn it on for anything you can't afford to lose. Then an overwrite or a delete can be undone. The old copies still cost money, so add a rule that removes them after a while.
- **New buckets are private.** Leave them that way. If the public needs to see the files, there is a safer way, explained in the chapter on serving customers quickly.

S3 is designed so that losing a file is extremely unlikely, because it keeps copies in several zones. That is called **durability**. It doesn't protect you from your own mistakes. If your code deletes the wrong files, S3 deletes them very reliably. That is why you still need versioning or backups.

### Letting customers upload safely

A customer wants to upload a large video. If it goes through the API, the API is busy for minutes just passing data along. A better way is to give the browser a **pre-signed URL**: a temporary link that lets it send one file directly to S3.

```csharp
public string CreateUploadUrl(string customerId, string fileType)
{
    var request = new GetPreSignedUrlRequest
    {
        BucketName = _bucket,
        Key = $"uploads/{customerId}/{Guid.NewGuid()}",
        Verb = HttpVerb.PUT,
        ContentType = fileType,
        Expires = DateTime.UtcNow.AddMinutes(10)
    };

    return _s3.GetPreSignedURL(request);
}
```

The API checks who the customer is, creates the link and steps aside. Look at two details in the code. The **server** chooses the file name, because a customer who could choose it might overwrite someone else's file. And the link expires after ten minutes, because anyone who has it can use it.

This kind of link doesn't limit the size of the file, so check it after the upload. (A slightly different kind, a pre-signed POST, can set a limit.) Also scan the file for viruses before anyone else can download it.

### Paying less for old files

Few people open a three-year-old invoice. S3 has cheaper **storage classes** for files you rarely read, and a **lifecycle rule** can move files to them automatically as they get older. The cheap classes charge you for reading and for a minimum storage time, so they are a poor choice for files that are opened often. If you don't know how often files are used, a class called Intelligent-Tiering watches and moves them for you.

#### In the interview

**"What is the difference between S3 and a disk?"**

A disk is attached to a server, has a fixed size and lets a program change part of a file. S3 is a separate service reached over the web. It has no fixed size, and a file is normally replaced as a whole. I use S3 for files that several parts of the system need, and a disk for the server itself or a database I run on it.

**"Users upload 2 GB videos. How would you design it?"**

The API checks the user and returns a temporary upload link. The browser sends the video straight to S3 in parts, so if the connection drops at 80%, it only sends the missing parts again. When the upload finishes, S3 sends a notification that puts a message on a queue, and separate workers convert the video. Viewers get it through CloudFront, Amazon's network for delivering files quickly, with a signed link. The bucket stays private. A lifecycle rule removes uploads that were never finished.

**"S3 almost never loses data. So why do you need backups?"**

Because it protects against broken hardware, not against us. A bug, a wrong script or an attacker with the right permission can still delete files. I'd turn on versioning, and for important data keep a copy in another account that our normal administrators can't delete.

**Say this:** "Files go straight from the browser to S3 with a short-lived link. My API gives permission, but it never carries the file."

## Storing orders and customers

Now for the most valuable thing the shop has: its data. If the website is down for ten minutes, customers come back. If the orders are gone, the business may be too.

### A managed SQL database

**Relational Database Service (RDS)** runs a normal SQL database for you, such as SQL Server or PostgreSQL. You connect to it from Entity Framework Core exactly as before. AWS installs it, takes the backups and applies updates in a time window you choose.

For the shop, this is the right default. Orders belong to customers and contain products, and the owner will ask for reports nobody has thought of yet. A relational database is good at all of that. Choose something else only when you can name the reason.

### Staying up, going faster, and getting data back

These are three different needs with three different answers. Mixing them up is one of the most common mistakes in an AWS interview, so take a moment here.

**Staying up: Multi-AZ.** AZ is short for Availability Zone. RDS keeps a second copy of the database in another zone and updates both together. If the first one fails, RDS switches to the second, usually in one to two minutes. In the classic setup you can't read from that second copy. It only waits.

**Going faster: a read replica.** This is another copy, meant for reading. You can send reports and searches to it and take work away from the main database. It is updated a moment **after** the main one, so it can be slightly behind. Don't use it to show a customer the order they placed one second ago.

**Getting data back: a backup.** If someone runs `DELETE` without a `WHERE`, the mistake is copied to the second copy and to the replicas within moments. Only a backup helps. RDS can restore your database to a chosen moment in the past, up to 35 days back if you set it that way.

| If this happens | Multi-AZ | Read replica | Backup |
| --- | --- | --- | --- |
| The database's zone fails | Switches over by itself | Not its main job | Slow, and you lose recent changes |
| Reports make the shop slow | No help | Takes the reading work away | No help |
| Someone deletes the wrong rows | Deletes them too | Deletes them too | Brings them back |

Two details show real experience. First, a switch to the other zone **breaks open connections**. The address stays the same, but your application must connect again and retry. Entity Framework Core can retry for you if you turn it on. Second, restoring a backup creates a **new** database with a **new** address. It doesn't repair the old one. Practise it before you need it, and write down how long it took.

RDS also offers SQL Server, but its licence is a large part of the price, and read replicas need the more expensive Enterprise edition. **Aurora** is Amazon's own database, compatible with MySQL and PostgreSQL. It keeps six copies of your data across three zones and usually switches over in under a minute. It can't run SQL Server.

### Remembering answers in a cache

Thousands of customers open the same popular product. Asking the database the same question each time is wasteful. A **cache** keeps recent answers in memory, where they can be read much faster. On AWS this is **ElastiCache**, which can run Redis.

A cache brings a new question: what if the price changes? The cached answer is now wrong. The simplest solution is to let each entry expire after a short time, such as a minute. Also remove the entry when the product changes. And treat everything in the cache as something you can lose, because one day you will.

### When a different kind of database fits better

The shop adds a feature that saves every visitor's basket. There are millions of them, always looked up by customer, with no reports and no joins. **DynamoDB** is made for this. It isn't a SQL database. It stores items under a key and finds them in a few milliseconds, whether you have a thousand or a billion.

The price for that speed is planning. In SQL you store the data and decide your questions later. In DynamoDB you must know your questions first, because the key decides which of them are fast.

Each item has a **partition key**, which decides where it is stored. It can also have a **sort key**, which keeps related items in order. With the customer's number as the partition key and the date as the sort key, "the last ten baskets of customer 42" is one quick read. "All baskets that contain product 7" is slow, because DynamoDB has to look at everything. Reading one partition is called a **query**. Reading the whole table is called a **scan**, and you pay for every item it reads.

Now a deeper problem. Suppose you choose today's date as the partition key. Every write today goes to the same place. One partition can handle about 1,000 basic writes a second, so it becomes overloaded while the rest of the table is idle. This is called a **hot partition**. Choose a key with many different values, such as the customer or order number.

By default, DynamoDB may return data that is a moment old. This is called **eventual consistency**. You can ask for the latest value when it matters, and pay twice as much for that read.

DynamoDB is also useful for stopping duplicates. Here, a payment is saved only if its number isn't there yet. If two requests arrive together, exactly one succeeds:

```csharp
var amountText = amount.ToString(CultureInfo.InvariantCulture);

var request = new PutItemRequest
{
    TableName = "Payments",
    Item = new Dictionary<string, AttributeValue>
    {
        ["PaymentId"] = new AttributeValue { S = paymentId },
        ["Amount"] = new AttributeValue { N = amountText }
    },
    ConditionExpression = "attribute_not_exists(PaymentId)"
};

try
{
    await dynamo.PutItemAsync(request, cancellationToken);
    return true;
}
catch (ConditionalCheckFailedException)
{
    return false; // this payment was already recorded
}
```

#### In the interview

**"What is the difference between Multi-AZ and a read replica?"**

Multi-AZ is for staying up. It keeps a second copy in another zone, updated at the same time, and switches to it after a failure. A read replica is for speed. It takes reading work away from the main database, but it can be slightly behind. Neither is a backup, because a wrong delete is copied to both.

**"The database switches to the other zone at 3 a.m. What do your users see?"**

For a minute or two, requests that need the database fail or wait. The application should retry with a short, growing delay and connect again to the same address. Things that go wrong are old addresses remembered too long, and every copy retrying at the same instant. A payment that was in progress may or may not have been saved, so it must be safe to send again. I'd test this by forcing a switch while the test system is under load.

**"When would you choose DynamoDB instead of SQL Server?"**

When I know exactly how the data will be looked up, the volume is very high, and the records are simple, such as baskets, sessions or device readings. I give up joins, easy reports and the freedom to ask new questions later. If the business then wants reports, I'd copy the changes to a reporting store instead of scanning the main table.

**"How do you move a 2 TB SQL Server database to AWS with very little downtime?"**

I restore a full backup in AWS while the old system keeps running. Then I keep the copy up to date with replication or regular log backups. When the two are nearly equal, I stop writes for a short time, apply the last changes, check the data and switch the application over. I rehearse it first, and we agree in advance on the point after which we no longer go back.

**Say this:** "Multi-AZ keeps me running, a replica gives me more reading capacity, and only a tested backup protects me from my own mistakes."

## Running code only when it is needed

When a customer uploads a photo, the shop wants a small version for the product list. That is two seconds of work, perhaps 200 times a day. Keeping a server running all day for it makes no sense.

### Code that waits for an event

**Lambda** runs a function when something happens: a file arrives, a message is waiting, a web request comes in, or it is 6 a.m. You give AWS the code. It starts a copy, runs it, and charges you for the time it ran. When nothing happens, you pay nothing for running it. This style is called **serverless**. There are still servers, but you never see them.

### How Lambda grows

One idea explains almost everything about Lambda: **each copy of a standard function handles one request at a time.** If 50 requests arrive together, Lambda needs 50 copies. The number running at the same moment is called **concurrency**, and you can work it out:

> Copies needed = requests per second × seconds each request takes

Suppose the shop's API runs on Lambda, receives 200 requests a second, and each takes half a second. It needs 100 copies. Now the database becomes slow and each request takes 5 seconds. The traffic hasn't changed, but it needs 1,000 copies.

By default, 1,000 is also the limit for **all** the functions in your account in one Region, and new accounts can start lower. So one slow function can use up everything and stop functions that have nothing to do with it. When the limit is reached, Lambda refuses new requests. This is called **throttling**.

You have two settings to control this, and their names are easy to confuse:

- **Reserved concurrency** sets aside a number of copies for one function. It guarantees them and is also the most that function can use. There is no extra charge. Use it to protect the database, or to protect other functions.
- **Provisioned concurrency** keeps a number of copies started and ready. You pay for them all the time. Use it to avoid the delay described next.

### The delay when a new copy starts

A new copy has to load your code and start .NET before it can do any work. That is a **cold start**, and it can add a noticeable delay. The next request to the same copy is fast, because everything is already loaded.

Try the simple things first:

1. **Load less.** A smaller package with fewer libraries starts faster.
2. **Create connections and clients once,** outside the function's main method, so later requests use them again.
3. **Give it more memory.** Lambda gives more processor power with more memory, so a bigger function may finish sooner and cost about the same.
4. **Use SnapStart.** AWS starts your function once, saves a picture of its memory, and starts new copies from that picture. It works with .NET 8 and later, for an extra charge. Don't create random numbers or open connections before the picture is taken, because every copy would share them.
5. **Use provisioned concurrency** when the response time must be steady. You can't combine it with SnapStart.

### Too many connections to the database

Each copy of a function opens its own database connection. A thousand copies can mean a thousand connections, and most databases struggle long before that. **RDS Proxy** sits between them, keeps a small group of connections open and shares them. You can also use reserved concurrency to limit the copies.

### What Lambda can't do

| Limit | In December 2026 |
| --- | --- |
| Longest run for a standard function | 30 minutes. It was 15 until November 2026, so most articles still say 15. |
| Memory | From 128 MB to 10 GB |
| Size of a request or a normal response | 6 MB each |
| Size of your code | 250 MB unzipped, or a 10 GB container image |

Customers often reach a function through API Gateway, the AWS service that gives it a web address. Then a second limit applies: by default, the answer must come within 29 seconds. For longer work, accept the request, reply "we're working on it", and let a queue do the rest. The next chapter shows how.

In 2026, AWS also added **Web Functions**, where one copy handles many web requests at once, like a normal web server. At the time of writing, AWS describes them for Node.js and Python, not .NET. If you mention the "one request at a time" rule in an interview, say that you mean standard functions.

#### In the interview

**"What is a cold start, and how do you reduce it?"**

It's the delay when Lambda starts a new copy and has to load the code and .NET. I make the package smaller, create clients once and test more memory. Then I'd look at SnapStart. If the delay still hurts users, I pay for provisioned concurrency. I'd measure first, because for background work nobody notices it.

**"Your function gets ten times more traffic and starts failing. Why?"**

Two likely reasons: we reached the concurrency limit, or the database ran out of connections. They feed each other. A slow database makes each request longer, longer requests need more copies, and more copies open more connections. I'd check the throttling numbers and the connection count. Then I'd add RDS Proxy, limit the function, cache common reads, and put work that can wait on a queue. Only asking AWS for a higher limit would send even more load to the database.

**"Is serverless always cheaper?"**

No. It's usually cheaper when traffic is low or comes in bursts, because we don't pay for quiet time. With busy, steady traffic all day, containers often cost less. I'd calculate both with our real numbers.

**Say this:** "The first number I work out is concurrency: requests per second times seconds each. It tells me about the limit, the cost and the load on the database."

## Letting each part work at its own pace

A customer presses "Buy". The shop must save the order, take the payment, reduce the stock and send an email. At first, the API does all four before it answers. Then one evening the email service is slow, and nobody can buy anything.

The email isn't urgent. The order is. The solution is to save the order, answer the customer, and leave the rest for later.

### A queue: work waiting to be done

A **queue** holds messages until someone is ready for them, like order slips in a restaurant kitchen. The waiter doesn't stand and wait for the food. If the kitchen is busy, slips pile up, but the waiter can still serve new tables.

On AWS this is **Simple Queue Service (SQS)**. It works like this:

1. The API puts a message on the queue: "Order 1001 needs an email."
2. A worker takes it. The message isn't deleted yet. It is only **hidden** from other workers for a while, 30 seconds by default. This is the **visibility timeout**.
3. When the worker finishes, it deletes the message.
4. If the worker crashes, the message appears again after the timeout and another worker takes it.
5. If a message fails several times, SQS moves it to a separate **dead-letter queue**, so a person can look at it and the rest can continue.

Step 4 is why queues are safe: work isn't lost when a worker crashes. It also has a consequence you must design for.

### The same message can arrive twice

Imagine the worker sends the email and then crashes before it deletes the message. SQS doesn't know the email was sent. The message returns, and the customer gets a second email. The same happens if the work takes longer than the visibility timeout. SQS promises to deliver a message **at least once**, not exactly once.

Two emails are annoying. Two payments are serious. So the worker must be **idempotent**, which means that doing the same thing twice has the same result as doing it once. The usual way is to save the order number in a table that doesn't allow duplicates, in the same database transaction as the work. If the number is already there, skip the message.

For Lambda, AWS recommends a visibility timeout of at least six times the function's own time limit.

A normal queue may also deliver messages out of order. If order matters, use a **FIFO queue**. FIFO means "first in, first out". It keeps messages in order inside a group and removes duplicates that arrive within five minutes. Use one group for each customer or order. If you put everything in a single group, one failed message holds up the whole shop. And even with FIFO, keep the worker safe to repeat.

### One event, several listeners

Now four parts of the shop want to know about each new order: payment, stock, email and, later, reports. The API could send four messages, but then it must be changed every time someone new is interested.

**Simple Notification Service (SNS)** solves this. The API publishes one message to a **topic**: "Order 1001 was placed." Every subscriber gets its own copy. Give each subscriber its own queue, so a slow one doesn't affect the others.

![A queue per consumer keeps one failure from spreading](images/aws-fan-out.svg)

*The email worker can be down for an hour. Its messages wait, and orders continue.*

**EventBridge** does a similar job with smarter rules. It can look inside each event and decide where it goes, for example "only orders above 50,000 rupees go to the fraud check". It also connects different AWS accounts and outside services.

| | Think of it as | It keeps messages | Use it when |
| --- | --- | --- | --- |
| SQS | A to-do list | Yes, up to 14 days | Each piece of work needs one worker |
| SNS | An announcement | No | Several parts need the same news |
| EventBridge | A mail sorter with rules | Only if you turn on an archive | Events go to different places depending on their content |

Two more services come up in interviews. **Kinesis** is for a continuous flow of data, such as every click on the site. It keeps the records in order, and several readers can read them again. **Step Functions** runs a process with many steps and shows exactly where each one stopped. Use it when a chain of queues becomes hard to follow.

### A complete example

This code creates a queue for payments, a dead-letter queue, and a function that does the work. It uses the **AWS Cloud Development Kit**, which lets you describe AWS resources in a programming language. The chapter on releases explains why that is better than clicking in a web page.

```ts
const deadLetters = new sqs.Queue(this, 'PaymentDeadLetters', {
  retentionPeriod: Duration.days(14),
});

const payments = new sqs.Queue(this, 'Payments', {
  visibilityTimeout: Duration.seconds(180), // six times the function's timeout
  deadLetterQueue: { queue: deadLetters, maxReceiveCount: 5 },
});

const worker = new lambda.Function(this, 'PaymentWorker', {
  runtime: lambda.Runtime.DOTNET_10,
  handler: 'Payments::Payments.Function::Handle',
  code: lambda.Code.fromAsset('publish'),
  memorySize: 1024,
  timeout: Duration.seconds(30),
});

worker.addEventSource(new SqsEventSource(payments, {
  batchSize: 10,
  maxConcurrency: 20, // protects the database
  reportBatchItemFailures: true, // only failed messages come back
}));
```

Lambda receives up to ten messages at a time here. Without the last setting, one bad message would make all ten run again. With it, the function reports which ones failed, and only those return:

```csharp
public async Task<SQSBatchResponse> Handle(SQSEvent batch, ILambdaContext context)
{
    var failures = new List<SQSBatchResponse.BatchItemFailure>();

    foreach (var message in batch.Records)
    {
        try
        {
            await _payments.ProcessAsync(message.Body);
        }
        catch (Exception ex)
        {
            context.Logger.LogError(ex, "Message {MessageId} failed", message.MessageId);
            failures.Add(new() { ItemIdentifier = message.MessageId });
        }
    }

    return new SQSBatchResponse(failures);
}
```

A queue is very good at hiding problems. The website looks healthy while payments have been waiting for three hours. So set two alarms: one when anything enters the dead-letter queue, and one when the **oldest message** has waited too long.

#### In the interview

**"Why use a queue?"**

So that one slow or broken part doesn't stop the others. The customer gets a quick answer, and the work is done a little later. It also smooths out busy moments, because messages wait instead of overloading the database. The cost is that things happen later, may happen twice and may happen in a different order.

**"What is the difference between SQS, SNS and EventBridge?"**

SQS is a list of work, and each message is handled by one worker. SNS is an announcement, and every subscriber gets a copy. EventBridge also delivers events to several places, but chooses where by looking at the content. I often use them together: SNS or EventBridge to spread the news, and an SQS queue in front of each worker.

**"A customer was charged twice. What happened, and how do you prevent it?"**

SQS can deliver a message more than once, for example when the work takes longer than the visibility timeout. A FIFO queue alone doesn't solve it, because the worker can still charge the card and crash before it deletes the message. I make the work safe to repeat: record the payment number with a unique rule, and send the same number to the payment provider so it also refuses a second charge. I'd set the timeout above the slowest normal run as well.

**"You save the order and then publish a message. What if the application crashes between the two?"**

Then the order exists, but nobody hears about it. I'd use the **outbox pattern**. In one database transaction, I save the order and also save the message in an "outbox" table. A separate process reads that table and publishes the messages. It may publish one twice, which is fine, because the workers are safe to repeat.

**Say this:** "I assume every message will arrive twice. So the first thing I design is how the worker recognises one it has already handled."

## Serving customers quickly and safely

The shop now has customers in Delhi, Dubai and London. Its servers are in Mumbai. For someone in London, every photo makes a long trip.

### Copies close to the customer

**CloudFront** is Amazon's content delivery network (CDN). It keeps copies of your files in many cities around the world. The first visitor in London waits for the photo to come from Mumbai. Everyone after that gets the copy that is already nearby.

It also gives us the safer way to show files from S3. The bucket stays private, and only CloudFront may read it. That setting is called **Origin Access Control**.

This is a good way to host the shop's Angular site, because a built Angular app is only a set of files:

- **Send unknown paths to `index.html`.** The address `/orders/5` exists only inside Angular. Without this rule, a customer who refreshes that page gets an error.
- **Keep files with a code in their name for a long time.** Angular adds a code such as `main.8f3a.js`, and the name changes with every release, so an old copy can never be wrong.
- **Don't keep `index.html`.** It tells the browser which files to load. If an old copy stays around, customers keep the old version of the shop after a release.
- **Send `/api` to your API through the same address.** Browsers block a page from calling a different address unless it gives permission, a rule known as cross-origin resource sharing (CORS). With one address for both, the question never comes up.

You can also attach a **web application firewall (WAF)**. It blocks common attacks and visitors who send far too many requests.

### The front door for your API

Something must receive requests for the API. If it runs in containers, the load balancer you already know can do this. With Lambda, the usual choice is **API Gateway**. It receives the request, can check who is calling, can limit how often they call, and passes it on to your function.

API Gateway comes in two versions with confusing names. An **HTTP API** is simpler and cheaper. A **REST API** costs more and adds features such as keys for each customer, checking requests before they reach your code, and caching. Both can serve a REST-style API. Start with the simpler one unless you need one of those features.

You pay API Gateway for each request, and a load balancer mostly for each hour. With constant heavy traffic, the load balancer usually costs less.

### Signing customers in

**Cognito** handles sign-up, sign-in, forgotten passwords and a second proof of identity. After a customer signs in, Cognito gives the browser a **JSON Web Token (JWT)**. This is a small signed message that says who they are. The API checks the signature on each request, so it doesn't need to ask Cognito every time.

A valid token proves **who** the customer is. It doesn't prove they may see order 1001. The API must still check that the order belongs to them. Forgetting this check is one of the most common security mistakes in web applications.

#### In the interview

**"How would you host an Angular application on AWS?"**

I'd put the built files in a private S3 bucket with CloudFront in front of it. Unknown paths return `index.html`. Files with a code in their name are kept for a long time, and `index.html` isn't. The API is reached under the same address, so the browser has no cross-origin problem.

**"You released a new version, but some users still see the old one. Why?"**

Their browser or CloudFront is still holding an old `index.html`, which points to the old files. I'd stop caching that file and clear it from CloudFront after each release. I'd also keep the previous version's files for a while, so someone in the middle of an order doesn't get an error.

**"The user has a valid token. Is the request safe?"**

Not yet. The token tells me who they are. I still have to check that they may do this action on this exact record. Otherwise a customer could change the number in the address and read someone else's order.

**Say this:** "CloudFront serves the site and the API from one address. That removes cross-origin problems and gives me one place for caching and protection."

## Releasing changes without fear

The first version of the shop was set up by clicking in the AWS website, called the **console**. Then someone asks for a second copy for testing. Nobody remembers all the clicks.

### Describe the system in files

**Infrastructure as code** means that you write down everything you need in files: the network, the database, the queues, the permissions. A tool reads the files and creates it all. The files go into Git, so every change is reviewed and recorded, and the test system matches the real one.

There are three common tools. **CloudFormation** is Amazon's own and uses text files. The **AWS Cloud Development Kit (CDK)**, used in the queue example earlier, lets you write C# or TypeScript and turns it into CloudFormation. **Terraform** is made by another company and also works with other clouds.

Always read the list of planned changes before you accept it. Some small edits, such as renaming a database, make the tool **replace** it with a new, empty one. Turn on deletion protection for anything that holds data.

Keep the real system and the test system in separate AWS accounts. Then a mistake in testing can't touch real customers.

### Replacing the running version

An automatic **pipeline** builds the code, runs the tests and releases it. There are three common ways to do the last step:

| Method | What happens | The drawback |
| --- | --- | --- |
| Rolling | Old copies are replaced a few at a time | Both versions run together for a while |
| Blue/green | A complete new set is started, then all customers move to it | You pay for two sets for a short time |
| Canary | 5% of customers get the new version first, then everyone | You need good measurements to judge those 5% |

In all three, the old and new versions use the same database for a while. So a database change must work with both. To rename a column, first add the new one, then release code that uses both, and remove the old one in a later release.

Let an alarm start the return to the old version. A person watching a screen is slower and gets tired.

#### In the interview

**"Why describe infrastructure in code?"**

Because the test and real systems stay the same, every change is reviewed, and I can rebuild everything after a disaster. It also shows who changed what, and when.

**"How do you change a database column without stopping the system?"**

In small steps. I add the new column, release code that writes to both, copy the old data across, move reading to the new column, and remove the old one in a later release. At every step, the version before and the version after both work.

**"Someone changed a security group by hand during an incident. What happens at the next release?"**

The files and reality no longer match. This is called **drift**. The next release may undo the fix without anyone noticing. During an incident, a quick manual change can be right, but it must go into the files the same day. I'd also run a regular check for drift.

**Say this:** "Every change to production goes through a reviewed file, and an alarm can undo a release without waiting for a person."

## Finding out what went wrong

A customer writes: "The shop is slow today." Is it slow for everyone? Since when? Which part? Without preparation, the team can only guess.

### Three kinds of information

- **Metrics** are numbers over time, such as requests per minute or errors per minute. They tell you **that** something is wrong.
- **Logs** are the detailed notes your application writes. They tell you **what** happened. Write them in a structured form with an order number, so you can search them.
- **Traces** follow one request through every part of the system. They show **where** the time went.

**CloudWatch** is the AWS service that collects metrics and logs and sends alarms. For traces, use **OpenTelemetry**, an open standard that .NET supports well and that works with many tools. **CloudTrail** is something different, although the name is similar. It records who did what in your AWS account.

### Watch what customers feel

An average can lie. If 90 customers wait 0.1 seconds and ten wait 10 seconds, the average is about 1 second, which looks acceptable. Nobody actually waited 1 second, and ten people had a terrible time. So people measure the slow end. The **95th percentile (p95)** is the time that 95% of requests stay under. The slowest 5% take longer. **p99** is the same for 99%.

Set alarms on things a customer would notice, and on limits you are getting close to:

| Part | Send an alarm when |
| --- | --- |
| Website and API | Errors go up, or the slowest responses get slower |
| Queues | The oldest message has waited too long, or a message has failed |
| Lambda | Requests are refused, or run close to their time limit |
| Database | Connections, processor or free disk space are near their limit |
| Money | This month's cost is heading above the plan |

Every alarm should need an action. If people learn to ignore alarms, they will ignore the important one too.

### When the shop is slow at 2 p.m.

A calm order of steps is worth more than clever guesses:

1. **How big is it?** Which pages, how many customers, and does AWS itself report a problem?
2. **What changed?** Look for a release first, then a settings change, then unusual traffic.
3. **If a release caused it, go back to the old version now.** Look for the reason later.
4. **Follow one slow request** through a trace to the slow part.
5. **Check the limits:** refused Lambda requests, database connections, full disks.
6. **Afterwards, write down what happened** and what will stop it next time. Look for causes in the system, not for someone to blame.

#### In the interview

**"What is the difference between CloudWatch and CloudTrail?"**

CloudWatch shows how the system is doing: numbers, logs and alarms. CloudTrail shows who did what in the AWS account. If the site is slow, I open CloudWatch. If someone deleted a database, I open CloudTrail.

**"Why look at p99 when the average is good?"**

Because an average hides the customers who have a bad time. With a million requests a day, 1% is ten thousand slow ones. They are often the customers with the most data, who may be the most valuable.

**"Tell me about a production problem you solved."**

Use a true story in this order: what customers noticed, how you found the cause, what you did first to stop the damage, what the real reason was, and what you changed so it couldn't return. Include a number if you can.

**Say this:** "I go back to the working version first and investigate second. Finding the cause can wait ten minutes. Customers can't."

## Planning for a very bad day

The shop already survives the loss of one server, and even of one zone. That is **high availability**: small failures happen and the shop stays open. But what if the whole Region has a problem, or someone deletes the database? Getting back from that is **disaster recovery**.

### Two questions for the business

Before any technical choice, ask the owner two questions:

- **How long can the shop be closed?** This is the **recovery time objective (RTO)**.
- **How much recent data can we lose?** This is the **recovery point objective (RPO)**. If you make a copy every hour, you can lose up to an hour of orders.

The first answer is always "zero and zero". Then you show what that costs, and the real conversation begins:

| Plan | What is waiting in the second Region | Data you may lose | Time to return | Cost |
| --- | --- | --- | --- | --- |
| Backup and restore | Only backups | Hours | Up to 24 hours | Lowest |
| Pilot light | A live copy of the data, with the servers switched off | Minutes | Tens of minutes | Low |
| Warm standby | A small working copy of the whole system | Seconds | Minutes | Medium |
| Active in both | Two full systems, both serving customers | Almost none | Almost none | Highest |

Most systems don't need two active Regions. Several zones in one Region already cover the common failures. With two active Regions, two people can change the same order at the same moment in different countries, and your code must decide who wins. Do it when the law or the numbers demand it, not because it sounds impressive.

### Designing for things to fail

- **Set a time limit on every call, and retry with care.** Wait a little longer each time, and add a small random delay so that all copies don't retry together. The AWS library for .NET already retries, so don't add three more layers on top.
- **Lose a part, not the whole.** If product recommendations are down, show the page without them.
- **Keep a backup where your own administrators can't delete it,** in a separate account. It protects you from a stolen password as well as from an accident.
- **Don't depend on creating new things during a disaster.** That may be exactly what isn't working. Keep the minimum already running.
- **Practise.** A recovery plan that nobody has tried is only a hope.

#### In the interview

**"What is the difference between high availability and disaster recovery?"**

High availability keeps us running through small failures, such as a server or a zone. Disaster recovery brings us back after a big one, such as losing a Region or our data. A system in three zones can still lose everything to one bad script, so we need both.

**"The company wants to run in two Regions at the same time. What do you say?"**

I ask which problem it solves. If it's speed for distant customers, CloudFront or a read copy may be enough. If the law requires it, that decides the design. If it's fear of losing a Region, I'd suggest a warm standby first, because it covers most needs for much less money. If they still want both to accept changes, I'd explain that each record needs one owner, or we need clear rules for conflicts.

**"How do you know your backups work?"**

Because we restore one regularly, check the data, and measure how long it takes. Until we have done that, we don't have a backup. We have a file.

**Say this:** "I give the business three options, each with a price, a recovery time and the data at risk. Then they decide, and we write it down."

## Keeping the bill under control

At the end of the first year, the owner asks why the AWS bill has doubled. "We grew" isn't an answer.

Work in this order, because each step makes the next one smaller:

1. **See where the money goes.** Put a label, called a **tag**, on everything, with the team and the product. Set a budget alert on the first day.
2. **Turn off what nobody uses.** Test systems at night and on weekends, disks that aren't attached to anything, old copies of disks, forgotten load balancers.
3. **Look for the quiet costs.** Traffic through NAT gateways, traffic between zones, and logs. CloudWatch keeps logs **forever** unless you set a limit.
4. **Choose the right size.** Look at what each server and database really uses, and make the big, idle ones smaller.
5. **Then promise to stay.** With a **Savings Plan**, you agree to spend a certain amount for one or three years and get a lower price. Do this last, or you promise to keep paying for waste.

For work that can stop and start again, such as converting videos, use **Spot** capacity. It is spare AWS capacity at a much lower price, but AWS can take it back with two minutes' warning.

A bigger bill isn't always bad news. Talk about the **cost per order**. If the bill doubled while orders tripled, the shop has become more efficient.

#### In the interview

**"Our AWS bill doubled this year. What do you do?"**

First I find the three largest increases by service and by team. Then I remove what isn't used, and check the quiet costs: NAT traffic, traffic between zones, and logs kept forever. After that I adjust sizes, and only then buy a Savings Plan. I'd also compare the cost with the number of orders, because the growth may be healthy.

**"How do you stop it from happening again?"**

I make cost visible to the teams that create it. Every resource gets a tag, each team has a budget with an alert, and the shared templates already include log limits and the free S3 endpoint. Then the cheap way is also the easy way.

**Say this:** "I remove waste before I buy a discount. Otherwise we commit to paying for the waste."

## Bringing it all together

Here is the whole shop, one year later. Every part is here because of a problem you have read about.

![The whole shop on AWS](images/aws-full-picture.svg)

*Follow one order from the customer to the email, and say aloud why each part is there. If you can do that, you can explain a design on a whiteboard.*

### How to answer a design question

Suppose the interviewer says: "Design an online shop." A good answer has a clear path:

1. **Ask first.** How many customers at the busiest time? What must never go wrong? How long can it be down? What is the budget?
2. **Say what you assume,** if they don't know. "I'll assume 500 orders a minute at the busiest time."
3. **Start simple.** Draw the smallest design that works, and follow one order through it.
4. **Find what breaks first** as it grows. Usually it's the database.
5. **Fix that one thing,** and say what the fix costs.
6. **Talk about failure.** Pick one part, imagine it is down, and say what the customer sees.
7. **Finish with security, monitoring and cost.** Many people forget these, so mentioning them stands out.

Don't list ten services in the first minute. Interviewers want to see how you decide.

### What experienced interviewers listen for

Everyone can learn what a service does. With many years behind you, they expect you to know when **not** to use it and what goes wrong. Compare these answers:

| The question is about | A common answer | A stronger answer |
| --- | --- | --- |
| Lambda | "It scales automatically." | "It does, up to a limit, and the database usually suffers first." |
| Multi-AZ | "It makes the database faster." | "It keeps the database running. Connections still break, so the application must retry." |
| Queues | "They separate the parts." | "They do, but messages can arrive twice, so the worker must be safe to repeat." |
| DynamoDB | "It's very fast." | "It's fast for questions I planned. Tell me the questions first." |
| Security | "It's in a private subnet." | "That's one layer. I also want limited permissions, encryption and a record of access." |
| Two Regions | "For high availability." | "Several zones cover most failures. What would the second Region protect us from?" |
| Cost | "Buy a Savings Plan." | "First I remove what we don't use." |

If they ask about a service you haven't used, say so, then think aloud from one you know: "I haven't used Kinesis in production, but I've used Kafka. I'd check how it keeps order and how long it stores data." That is a good answer. Pretending isn't.

### How the answer grows with the job

Job titles differ between companies, but the scope usually grows like this. Take the bill that doubled:

- **A senior engineer** finds the causes, fixes them in their own system and shows the saving.
- **A staff engineer** changes the shared templates and alerts, so no team makes the same mistake again.
- **A principal engineer or architect** connects the cost to the business, decides which systems are worth keeping, and agrees a target with finance.

If you are applying for one level, tell at least one story from the level above.

### Your own stories

Interviewers remember stories, not definitions. Write a few lines for each, with a number where you can.

| A story about | Your notes |
| --- | --- |
| A system you designed on AWS, and what you'd change now | |
| A production problem: how you found it, and what changed | |
| A cost you reduced: before and after | |
| A security or access problem you fixed | |
| A time you chose the simpler option on purpose | |

## Test yourself

Say your answer out loud, then open the question to check. These mix ideas from several chapters, as real interviews do.

<details>
<summary>A customer places an order. Describe everything that happens in the shop, from the browser to the email.</summary>

The browser sends the order to CloudFront, which passes it to the load balancer and then to one copy of the API. The API checks the token, then checks that this customer may place the order. In one database transaction, it saves the order and an outbox message. It answers the customer.

A separate process publishes "order placed" to a topic. The payment, stock and email queues each get a copy. Each worker checks whether it has already handled that order, does its work and deletes the message.

**They may ask next:** Where can it fail, and what does the customer see? Choose any step and answer in the same way.

</details>

<details>
<summary>The API in a private subnet can't download a product photo from S3. What are the possible reasons?</summary>

There are two families of reasons, and the error tells you which. If it **times out**, it is the network: no route through a NAT gateway or a gateway endpoint. If it says **access denied**, it is permission: the task role, the bucket's policy, a policy on the endpoint, or the encryption key.

**They may ask next:** It works on your laptop. Why? Because your laptop uses your own permissions and your own network, not the API's.

</details>

<details>
<summary>During a sale, the database reaches 100% processor use. What do you do now, and what do you do next month?</summary>

**Now:** find the few queries that use the most, and stop or reduce what isn't essential, such as reports. Turn on caching for popular products. If the platform allows it, move to a larger database, knowing that this usually causes a short break.

**Next month:** fix the indexes and queries, send reports to a read replica, and put work that can wait on a queue. Then test the system with sale-level traffic before the next sale.

**They may ask next:** Why not just add more API servers? They would send the database even more work.

</details>

<details>
<summary>A failed message goes to the dead-letter queue. What happens to it then?</summary>

Nothing, unless you planned it, and that is the point of the question. An alarm should tell the team. Someone reads the message and finds the reason. After the fix, the messages are sent back to the main queue, which SQS can do for you.

**They may ask next:** Is it safe to send them again? Yes, if the worker recognises work it has already done.

</details>

<details>
<summary>How would you move an old .NET Framework application to AWS?</summary>

In stages, so that the business keeps working. First I'd move it nearly unchanged to a Windows server, with a managed SQL Server database. That already gives us backups and an easier life. Then I'd take the part that causes the most trouble or changes most often, and rebuild only that in modern .NET.

**They may ask next:** Why not rewrite it all? A full rewrite takes long, delivers nothing until the end, and has to copy years of small rules that nobody wrote down.

</details>

<details>
<summary>What would you do differently if the shop had only 50 orders a day?</summary>

Much less. One small managed database with backups, the API on Lambda or two small containers, and the website on S3 with CloudFront. No Kubernetes, no second Region, and a queue only where something is slow.

**They may ask next:** When would you add more? When a measurement shows a real problem, not before. Choosing the simple design with a clear reason is a senior skill.

</details>

### Practise a full design

These have no answers on purpose. Take ten minutes for each. Ask your questions, state your assumptions, then talk through your design.

1. **Ticket sale.** 300,000 people arrive in one minute for 20,000 seats. A seat must never be sold twice. What do most people see?
2. **Business customers.** You have 40 companies in one database. The largest wants its data kept apart, and another needs its data to stay in India. What do you change, and in what order?
3. **Small team, large bill.** Three developers run 25 small services on Kubernetes for 2,000 users. The bill is high and releases are slow. What do you suggest, and how do you convince them?

## Words and short forms

| Short form | Full name | In plain words |
| --- | --- | --- |
| ACL | Access control list | Rules for a whole subnet |
| ALB, NLB | Application or Network Load Balancer | Shares requests between copies |
| API | Application programming interface | The way programs talk to your system |
| ARN | Amazon Resource Name | The full address of one thing in AWS |
| AZ | Availability Zone | Separate data centers inside a Region |
| CDK | Cloud Development Kit | Describe AWS resources in C# or TypeScript |
| CDN | Content delivery network | Copies of files close to users |
| CORS | Cross-origin resource sharing | A browser rule about calling another address |
| DLQ | Dead-letter queue | Where failed messages wait for a person |
| DR | Disaster recovery | Coming back after a very large failure |
| EBS | Elastic Block Store | A disk for a server |
| EC2 | Elastic Compute Cloud | A rented server |
| ECS, EKS | Elastic Container or Kubernetes Service | Runs your containers |
| EFS | Elastic File System | A shared folder for several servers |
| FIFO | First in, first out | A queue that keeps order |
| IAM | Identity and Access Management | Decides who may do what |
| JWT | JSON Web Token | A signed note that says who you are |
| KMS | Key Management Service | Keeps encryption keys |
| NAT | Network address translation | Lets private servers call out |
| p95, p99 | 95th and 99th percentile | The time that 95% or 99% of requests stay under |
| RDS | Relational Database Service | A SQL database that AWS looks after |
| RPO | Recovery point objective | How much recent data you may lose |
| RTO | Recovery time objective | How long you may be down |
| S3 | Simple Storage Service | An online store for files |
| SCP | Service control policy | The most an account may ever do |
| SNS | Simple Notification Service | One message, many listeners |
| SQS | Simple Queue Service | Work waiting to be done |
| VPC | Virtual Private Cloud | Your private network in AWS |
| WAF | Web application firewall | Blocks common web attacks |

## Cheat sheet

| If they ask about | Remember |
| --- | --- |
| Any design | Ask about traffic, data, downtime and budget before you name a service. |
| Regions and zones | A Region is a geographic area. Use at least two of its Availability Zones. |
| Where to run code | Containers for steady traffic. Lambda for bursts. A server for full control. |
| Private networks | Only the load balancer is public. The API and database are not. |
| Security groups | They protect one resource. Allow other groups, not addresses. |
| "Access denied" | Check the address, then a deny somewhere, then the encryption key. |
| Access for programs | Use roles that expire. Never store access keys. |
| File storage (S3) | Keep buckets private. Upload directly with a temporary link. |
| Database copies | Multi-AZ keeps you running. A read replica adds speed. Neither is a backup. |
| DynamoDB | Know your questions first. Choose a key with many different values. |
| Lambda | Copies needed = requests per second × seconds each. Protect the database. |
| Cold start | The delay when a new copy starts. Load less, then try SnapStart. |
| Queues (SQS) | A message can arrive twice. Make the worker safe to repeat. |
| One event, many listeners | Publish once with SNS or EventBridge. Give each listener its own queue. |
| Hosting Angular | Private S3 bucket behind CloudFront. Never cache `index.html`. |
| Releases | Describe everything in code. Let an alarm undo a bad release. |
| Production problems | Return to the working version first. Find the cause second. |
| Disaster recovery | Agree how long you can be down and how much data you can lose. |
| Cost | Remove waste first. Buy a discount last. |

## Sources

These pages were used to check the main facts:

- [Lambda 30-minute time limit](https://aws.amazon.com/blogs/compute/announcing-30-minute-timeout-for-on-demand-aws-lambda-event-functions/)
- [Lambda Web Functions](https://docs.aws.amazon.com/lambda/latest/dg/web-functions.html)
- [Lambda concurrency](https://docs.aws.amazon.com/lambda/latest/dg/lambda-concurrency.html)
- [Lambda limits](https://docs.aws.amazon.com/lambda/latest/dg/gettingstarted-limits.html)
- [Lambda SnapStart](https://docs.aws.amazon.com/lambda/latest/dg/snapstart.html)
- [Lambda with SQS](https://docs.aws.amazon.com/lambda/latest/dg/services-sqs-configure.html)
- [SQS visibility timeout](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/sqs-visibility-timeout.html)
- [SQS, SNS or EventBridge](https://docs.aws.amazon.com/decision-guides/latest/sns-or-sqs-or-eventbridge/sns-or-sqs-or-eventbridge.html)
- [How permissions are decided](https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_policies_evaluation-logic.html)
- [Security groups and network access control lists](https://docs.aws.amazon.com/vpc/latest/userguide/infrastructure-security.html)
- [Gateway endpoints](https://docs.aws.amazon.com/vpc/latest/privatelink/gateway-endpoints.html)
- [S3 overview](https://docs.aws.amazon.com/AmazonS3/latest/userguide/Welcome.html)
- [RDS Multi-AZ](https://docs.aws.amazon.com/AmazonRDS/latest/UserGuide/Concepts.MultiAZ.html)
- [RDS Proxy](https://docs.aws.amazon.com/AmazonRDS/latest/UserGuide/rds-proxy.html)
- [DynamoDB partition keys](https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/bp-partition-key-design.html)
- [HTTP APIs and REST APIs](https://docs.aws.amazon.com/apigateway/latest/developerguide/http-api-vs-rest.html)
- [Disaster recovery plans](https://docs.aws.amazon.com/wellarchitected/latest/reliability-pillar/rel_planning_for_recovery_disaster_recovery.html)
- [System Design Primer](https://github.com/donnemartin/system-design-primer), a free guide that inspired some of the layout. No text was copied.

**What was tested:** the infrastructure example builds, and its output and the permission policy passed a CloudFormation check. The C# compiles with simple stand-ins for the AWS libraries. A local simulator confirmed the behaviour of queues, duplicate payments and deny rules. Nothing was run in a real AWS account.

**Still to check:** price comparisons, SQL Server licensing, database switch-over times, CloudFront, Cognito and release methods come from general engineering knowledge. Limits and prices change, so check any number before you use it.

The interview questions and answers are suggestions written with the help of Claude, an AI assistant. They aren't quotes from real interviews.
