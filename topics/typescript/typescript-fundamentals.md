# TypeScript and the JavaScript basics

*Small lessons, one idea at a time: what runs, what is only checked, and how to explain the difference*

Last updated: 24 December 2026

This guide teaches the JavaScript that interviews ask about, and then the TypeScript that you use every day. The first eight lessons are JavaScript. The rest build types on top of it. The example is a small online shop. You should be able to program in some language, and to read a function.

It describes TypeScript 7.1 and Node.js 24 (December 2026). The user interface frameworks, and streams in RxJS, are subjects of their own.

**How sure is a statement?** A link beside a sentence leads to documentation. Printed output comes from real runs with Node.js or the TypeScript compiler. **Recommendation** means engineering judgment, and good developers may disagree.

Before a result, you are asked to predict it. Take a moment to do it. Coming back before an interview? Go to [Brush up](#25-brush-up). It takes about 15 minutes.

<!-- toc -->

- [1. Values and references: two names, one object](#1-values-and-references-two-names-one-object)
- [2. Equality and coercion: equal, or not?](#2-equality-and-coercion-equal-or-not)
  - [Experiment 1: the discount of zero](#experiment-1-the-discount-of-zero)
- [3. Closures: functions remember](#3-closures-functions-remember)
  - [Experiment 2: three mails](#experiment-2-three-mails)
- [4. this: which object does a function use?](#4-this-which-object-does-a-function-use)
  - [Experiment 3: the timer that forgets the shop](#experiment-3-the-timer-that-forgets-the-shop)
- [5. Prototypes and classes: where methods live](#5-prototypes-and-classes-where-methods-live)
- [6. The event loop: one thread, two queues](#6-the-event-loop-one-thread-two-queues)
  - [Experiment 4: six lines](#experiment-4-six-lines)
  - [Experiment 5: one long calculation](#experiment-5-one-long-calculation)
  - [Experiment 6: the microtask that never lets go](#experiment-6-the-microtask-that-never-lets-go)
- [7. Promises and await: results for later](#7-promises-and-await-results-for-later)
  - [Experiment 7: the loop that doesn't wait](#experiment-7-the-loop-that-doesnt-wait)
  - [Experiment 8: the forgotten await](#experiment-8-the-forgotten-await)
- [8. Modules: share code between files](#8-modules-share-code-between-files)
- [9. What TypeScript is: types, gone at run time](#9-what-typescript-is-types-gone-at-run-time)
  - [Experiment 9: a text that claims to be a number](#experiment-9-a-text-that-claims-to-be-a-number)
- [10. Structural typing: shapes, not names](#10-structural-typing-shapes-not-names)
  - [Experiment 10: the password in the answer](#experiment-10-the-password-in-the-answer)
- [11. Type inference: what the compiler works out](#11-type-inference-what-the-compiler-works-out)
- [12. Narrowing: from many possible types to one](#12-narrowing-from-many-possible-types-to-one)
  - [Experiment 11: the check that was true once](#experiment-11-the-check-that-was-true-once)
- [13. Discriminated unions: no impossible states](#13-discriminated-unions-no-impossible-states)
- [14. any, unknown and "trust me"](#14-any-unknown-and-trust-me)
- [15. Generics: one function for many types](#15-generics-one-function-for-many-types)
- [16. Utility and mapped types: types from types](#16-utility-and-mapped-types-types-from-types)
- [17. Strict mode: how strict should you be?](#17-strict-mode-how-strict-should-you-be)
  - [Experiment 12: the empty list](#experiment-12-the-empty-list)
- [18. Validation: check data from outside](#18-validation-check-data-from-outside)
  - [Experiment 13: a guard that lies](#experiment-13-a-guard-that-lies)
- [19. Unsound types: where the compiler is wrong](#19-unsound-types-where-the-compiler-is-wrong)
  - [Experiment 14: a cat in the dog list](#experiment-14-a-cat-in-the-dog-list)
- [20. Older code and new tools](#20-older-code-and-new-tools)
- [21. Problems from production](#21-problems-from-production)
  - [Problem 1: the price is "205"](#problem-1-the-price-is-205)
  - [Problem 2: a password hash in the response](#problem-2-a-password-hash-in-the-response)
  - [Problem 3: the server keeps restarting](#problem-3-the-server-keeps-restarting)
  - [Problem 4: everything freezes](#problem-4-everything-freezes)
  - [Problem 5: the page is slow](#problem-5-the-page-is-slow)
  - [From the sign to the cause](#from-the-sign-to-the-cause)
- [22. Decisions about design](#22-decisions-about-design)
- [23. Preparing for the interview](#23-preparing-for-the-interview)
  - [What separates the levels](#what-separates-the-levels)
  - [Say it in one minute](#say-it-in-one-minute)
  - [Questions to practise](#questions-to-practise)
  - [Scenarios](#scenarios)
- [24. Answers](#24-answers)
- [25. Brush up](#25-brush-up)
  - [Easy to mix up](#easy-to-mix-up)
  - [What happens if ...](#what-happens-if-)
- [26. Sources](#26-sources)

<!-- /toc -->

## 1. Values and references: two names, one object

A customer saves the cart for later. A colleague writes `const saved = cart;`. Is that a second cart?

```js
const cart = { items: ['Helmet'] };
const saved = cart;               // a second name, not a copy
saved.items.push('Lock');
console.log(cart.items);

function replace(c) { c = { items: [] }; }   // points the local name elsewhere
function empty(c) { c.items = []; }          // changes the object

replace(cart);
console.log(cart.items);
empty(cart);
console.log(cart.items);
```

```text
[ 'Helmet', 'Lock' ]
[ 'Helmet', 'Lock' ]
[]
```

There was never a second cart. There is one object, and two names for it.

JavaScript has two kinds of values:

| Kind | Examples | A variable holds |
| --- | --- | --- |
| **Primitive** | number, string, boolean, `null`, `undefined`, symbol, bigint | The value itself |
| **Object** | object, array, function | A reference, that is, where the object is |

A primitive can't be changed. You can only give the variable another value. An object can be changed, and everybody who has a reference sees it.

A function gets a **copy of what the variable holds**. For an object, that's a copy of the reference. So `empty` changed our cart. `replace` only pointed its own parameter somewhere else.

`const` protects the **name**, and not the object. You can't point `saved` at something else, but you can still `push` into it.

### A copy that is only half a copy

The spread syntax `{ ...order }` looks like a copy of the order:

```js
const order = { id: 1, customer: { name: 'Anna' } };

const copy = { ...order };
copy.id = 2;
copy.customer.name = 'Ben';
console.log(order);

const deep = structuredClone(order);
deep.customer.name = 'Carl';
console.log(order.customer.name, deep.customer.name);
```

```text
{ id: 1, customer: { name: 'Ben' } }
Ben Carl
```

The order's ID stayed. The customer's name changed. Spread copies **one level**. The inner object is still shared. This is a **shallow copy**. [`structuredClone`](https://developer.mozilla.org/en-US/docs/Web/API/Window/structuredClone) makes a **deep copy**, with the inner objects too. It can't copy functions, and an object of a class comes back without its methods.

### Check your understanding

**Check yourself 1.** A function receives an order and runs `order.items = [...order.items, extra]`. Does the caller see the new item? And after `order = { items: [] }`?

[Answers](#answers-to-lesson-1)

## 2. Equality and coercion: equal, or not?

The shop's free shipping check says that `'0'` equals `0`. Is that right?

JavaScript has two comparisons. `==` first **converts** the values to a common type. This is called **coercion**. `===` compares without converting.

```js
console.log(0 == '', 0 == '0', '' == '0');
console.log(null == undefined, null === undefined);
console.log(NaN === NaN, Number.isNaN(NaN));
console.log('20' + 20, '20' - 1);
console.log(0.1 + 0.2, 0.1 + 0.2 === 0.3);
```

```text
true true false
true false
false true
2020 19
0.30000000000000004 false
```

The first line shows why `==` is confusing: `0` equals `''`, and `0` equals `'0'`, but `''` doesn't equal `'0'`. **Recommendation:** use `===`. One common exception is `value == null`, which is true for both `null` and `undefined`.

Two more lines matter. `+` with a string **joins** text, while `-` calculates. So `'20' + 20` is `'2020'`. And `0.1 + 0.2` isn't `0.3`, because numbers are binary fractions. For money, calculate in the smallest unit, such as cents.

Two objects are equal only if they are the **same object**. `{} === {}` is false.

*Source: [equality comparisons](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Equality_comparisons_and_sameness).*

### Experiment 1: the discount of zero

**Objective.** See the difference between `||` and `??`.

```js
function discountText(discount) {
  console.log(`or: ${discount || 10}   nullish: ${discount ?? 10}`);
}

discountText(5);
discountText(0);          // "no discount" is a real value
discountText(undefined);  // nobody said anything
```

**Predict.** `0` means "no discount". What does each version print for `discountText(0)`?

**Observe.**

```text
or: 5   nullish: 5
or: 10   nullish: 0
or: 10   nullish: 10
```

**Explain.** `a || b` takes `b` when `a` is **falsy**: `false`, `0`, `-0`, `0n`, `''`, `null`, `undefined` or `NaN`. So a real zero was replaced by 10. `a ?? b` takes `b` only for `null` and `undefined`. It is called **nullish coalescing**.

**Apply.** For a default value, use `??`. The same trap is in `if (discount)`, which skips zero.

### Check your understanding

**Check yourself 2.** A form field gives the text `'5'`, and the code computes `quantity + 1`. What is the result, and where would you fix it?

[Answer](#answers-to-lesson-2)

## 3. Closures: functions remember

Each mail needs a number. Who keeps the count between the calls?

```js
function makeCounter() {
  let count = 0;
  return () => ++count;
}

const orders = makeCounter();
const visits = makeCounter();
console.log(orders(), orders(), visits());
```

```text
1 2 1
```

`count` is a local variable of `makeCounter`, and `makeCounter` has finished. Still, the returned function can use it. Each call of `makeCounter` made a new `count`, so `orders` and `visits` don't disturb each other.

**A closure is a function together with the variables around it, which it can still use later.** It holds the **variables**, not copies of their values. *Source: [closures](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Closures).*

Closures are everywhere: event handlers, timers, and private state like this counter. A favourite interview task is **debounce**: run the work only when the calls have stopped for a moment, for example when a customer stops typing.

```js
function debounce(work, ms) {
  let timer;                              // remembered between the calls
  return (...args) => {
    clearTimeout(timer);                  // forget the earlier request
    timer = setTimeout(() => work(...args), ms);
  };
}

const search = debounce((text) => console.log(`search for ${text}`), 100);
search('h');
search('he');
search('hel');
```

```text
search for hel
```

A closure also has a price. Everything it uses **stays in memory** as long as the function can be reached. So a listener or a timer that is never removed, or a module-level `Map` that only grows, is a memory leak. To confirm one, compare two heap snapshots and look for what keeps the objects.

### Experiment 2: three mails

**Objective.** See how many variables a loop has.

```js
const withVar = [];
for (var i = 1; i <= 3; i++) withVar.push(() => `mail ${i}`);
console.log(withVar.map((job) => job()));

const withLet = [];
for (let n = 1; n <= 3; n++) withLet.push(() => `mail ${n}`);
console.log(withLet.map((job) => job()));
```

**Predict.** Both loops count from 1 to 3. Do they print the same?

**Observe.**

```text
[ 'mail 4', 'mail 4', 'mail 4' ]
[ 'mail 1', 'mail 2', 'mail 3' ]
```

**Explain.** `var` belongs to the whole function. There is **one** `i`, and all three functions share it. When they run, the loop is over and `i` is 4. `let` makes a **new** variable in every round.

**Apply.** Use `const`, and `let` when the value must change. Don't use `var` in new code.

### Hoisting

The engine reads a whole scope before it runs it. So it knows all the names before the first line. This is called **hoisting**, and it differs by keyword:

```js
console.log(total);       // the name exists, the value doesn't yet
var total = 5;

greet();                  // the whole function is ready
function greet() {
  console.log('hello');
}

try {
  console.log(price);
  let price = 10;
} catch (error) {
  console.log(`${error.name}: ${error.message}`);
}
```

```text
undefined
hello
ReferenceError: Cannot access 'price' before initialization
```

A `var` exists from the start, with the value `undefined`. A function declaration is complete from the start. A `let` or `const` exists, but must not be touched before its line. The time until then is the **temporal dead zone**. *Source: [let](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/let).*

### Check your understanding

**Check yourself 3.** A page adds a click handler that uses a variable `user`. The handler is added before the user has signed in. After the sign-in, the code assigns to `user`. What does the handler see at the next click?

[Answer](#answers-to-lesson-3)

## 4. `this`: which object does a function use?

A method counts the items in the cart. It works on the cart, and fails in a click handler. Why?

```js
class Cart {
  items = ['Helmet'];
  count() {
    return this.items.length;
  }
}

const cart = new Cart();
console.log(cart.count());

const count = cart.count;        // the function without its object
try {
  count();
} catch (error) {
  console.log(error.message);
}

console.log(cart.count.bind(cart)());
console.log((() => cart.count())());
```

```text
1
Cannot read properties of undefined (reading 'items')
1
1
```

The second line is the error. `count` holds the function without its object, and calls it alone.

**`this` isn't fixed when you write a function. It's fixed when the function is called.**

| How it's called | `this` is |
| --- | --- |
| `cart.count()` | `cart`, the object before the dot |
| `count()` | `undefined` in modules and classes |
| `new Cart()` | The new object |
| `count.call(other)`, `count.bind(other)` | `other` |
| An arrow function, `() => ...` | The `this` of the place where the arrow was **written** |

An arrow function has no `this` of its own. It takes it from the surrounding code, just as it takes any other variable. That's why it's the usual cure.

*Source: [this](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/this).*

### Experiment 3: the timer that forgets the shop

**Objective.** See which `this` a callback gets.

```js
class Shop {
  name = 'Bike shop';
  hello() {
    console.log(`hello from ${this.name}`);
  }
}

const shop = new Shop();
setTimeout(shop.hello, 0);
setTimeout(() => shop.hello(), 0);
setTimeout(shop.hello.bind(shop), 0);
```

**Predict.** Three timers call the same method. How many print "Bike shop"?

**Observe.**

```text
hello from undefined
hello from Bike shop
hello from Bike shop
```

**Explain.** `shop.hello` as an argument is only the function. Node calls it with its own timer object as `this`, and that has no `name`. A browser would use the window. The arrow calls `shop.hello()` with the dot, and `bind` fixes `this` for good.

**Apply.** Whenever you **pass** a method as a value, ask who will call it. No error appears here. The output is only wrong.

### Check your understanding

**Check yourself 4.** A class has a field `save = () => this.send()`, and another has a method `save() { this.send(); }`. You pass both to a button. Which one works, and what does the field version cost?

[Answer](#answers-to-lesson-4)

## 5. Prototypes and classes: where methods live

The shop has 10,000 products in memory. Does each one carry its own copy of `label`?

```js
class Product {
  constructor(name) {
    this.name = name;
  }
  label() {
    return `Product: ${this.name}`;
  }
}

const helmet = new Product('Helmet');
const lock = new Product('Lock');

console.log(Object.keys(helmet));
console.log(helmet.label === lock.label);
console.log(Object.getPrototypeOf(helmet) === Product.prototype);

const copy = JSON.parse(JSON.stringify(helmet));
console.log(copy, copy instanceof Product, copy.label);
```

```text
[ 'name' ]
true
true
{ name: 'Helmet' } false undefined
```

Each product has only one property of its own, `name`. Both share one function, `label`. It lives in `Product.prototype`.

Every object has a link to another object, its **prototype**. When you read a property that the object doesn't have, JavaScript follows the link and looks there, and then further up. This is the **prototype chain**. A `class` is built on this: `extends` links one prototype to the next.

```mermaid
flowchart LR
  A["helmet: name"] --> P["Product.prototype: label"]
  B["lock: name"] --> P
  P --> O["Object.prototype"]
```

*Each object holds its data. The method is found through the link.*

*Source: [inheritance and the prototype chain](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Inheritance_and_the_prototype_chain).*

### JSON forgets the class

The last line of the output is the trap. After a trip through JSON, the data is there, and `label` is `undefined`. JSON carries only data. What comes from a server is a **plain object**, even if a type says it's a `Product`. We'll meet this again in lesson 18.

### Check your understanding

**Check yourself 5.** Your API returns `{"name":"Helmet"}`, and the code calls `product.label()` on it. What happens, and what are two repairs?

[Answer](#answers-to-lesson-5)

## 6. The event loop: one thread, two queues

JavaScript runs your code on **one thread**. So how can it wait for a server and still react to a click?

It doesn't wait. It starts the request, and goes on. Something else, the browser or Node, does the waiting. When the answer is there, a callback is put into a queue. The **event loop** takes callbacks from the queues and runs them, one at a time.

There are two queues that matter:

| Queue | What goes in | When it runs |
| --- | --- | --- |
| **Macrotasks** (tasks) | Timers, clicks, network events | One, then the microtasks, then the next |
| **Microtasks** | Promise callbacks, the code after `await` | All of them, as soon as the current code ends |

```mermaid
flowchart TD
  A["Run current code to its end"] --> B["Run ALL microtasks"]
  B --> C["Take ONE task from the queue"]
  C --> A
```

*Microtasks always finish before the next timer or click.*

Node has one more queue, `process.nextTick`. Its order against promises [differs between CommonJS and ES modules](https://nodejs.org/api/process.html#when-to-use-queuemicrotask-vs-processnexttick), so don't build on it.

### Experiment 4: six lines

**Objective.** See the order of code, microtasks and timers.

```js
console.log('1 start');

setTimeout(() => console.log('2 timer'), 0);
Promise.resolve().then(() => console.log('3 then'));

async function place() {
  console.log('4 inside place');
  await null;
  console.log('5 after await');
}
place();

console.log('6 end');
```

**Predict.** In which order do the numbers appear?

**Observe.**

```text
1 start
4 inside place
6 end
3 then
5 after await
2 timer
```

**Explain.** First all code that runs directly: 1, then `place` starts and runs until its `await` (4), then 6. Now the current code is finished. The microtasks run: the `then` (3), and the rest of `place` (5). Only then comes the timer (2), although it asked for 0 milliseconds.

**Apply.** "0 milliseconds" means "as soon as the loop gets to the tasks", and not now.

### Experiment 5: one long calculation

**Objective.** See what a busy thread does to a timer.

```js
const start = Date.now();
const after = () => Math.round((Date.now() - start) / 100) * 100;

setTimeout(() => console.log(`timer after ${after()} ms`), 100);

while (Date.now() - start < 1000) {
  // a long calculation
}
console.log(`calculation done after ${after()} ms`);
```

**Predict.** The timer is set to 100 ms. When does it run?

**Observe.**

```text
calculation done after 1000 ms
timer after 1000 ms
```

**Explain.** The timer was ready after 100 ms. But the thread was busy for a second, and the loop can't take a task while code is running. **One long calculation stops everything:** clicks, timers, and on a server every other request.

**Apply.** Split big work into several tasks, for example with `setImmediate`, not into microtasks. Or give it to a worker thread or another service.

### Experiment 6: the microtask that never lets go

**Objective.** See whether microtasks can delay a timer too.

```js
let count = 0;
setTimeout(() => console.log(`timer ran after ${count} microtasks`), 0);

function again() {
  if (++count < 100_000) queueMicrotask(again);
}
queueMicrotask(again);
```

```text
timer ran after 100000 microtasks
```

**Explain.** Each microtask adds another one, and the loop empties the microtask queue **completely** before it takes a task. So the timer had to wait for all of them. An endless chain of promises can freeze a program without any long calculation.

*Sources: [microtasks](https://developer.mozilla.org/en-US/docs/Web/API/HTML_DOM_API/Microtask_guide), [the event loop in Node.js](https://nodejs.org/en/learn/asynchronous-work/event-loop-timers-and-nexttick).*

### Check your understanding

**Check yourself 6.** In a Node server, one endpoint reads a 50 MB file with `readFileSync` and parses it. What do the other customers notice?

[Answer](#answers-to-lesson-6)

## 7. Promises and `await`: results for later

A **Promise** is an object for a result that isn't there yet. It is **pending**, and later either **fulfilled** with a value or **rejected** with an error. That happens only once.

`await` pauses the **function**, not the thread. The rest of the function becomes a microtask that runs when the promise is done. An `async` function always returns a promise.

### One after another, or together?

A product page needs stock, delivery time and reviews.

```js
const wait = (ms) => new Promise((resolve) => setTimeout(resolve, ms));

async function measure(name, work) {
  const start = Date.now();
  await work();
  console.log(`${name}: ${Math.round((Date.now() - start) / 100) * 100} ms`);
}

await measure('one after another', async () => {
  await wait(300);   // stock
  await wait(500);   // delivery
  await wait(400);   // reviews
});

await measure('together', () => Promise.all([wait(300), wait(500), wait(400)]));
```

```text
one after another: 1200 ms
together: 500 ms
```

With `await` on each line, the second call starts only when the first is done. In the second version, all three calls start while the list is built. `Promise.all` starts nothing: it waits for promises that are already running. The waits overlap, and the page needs only as long as the slowest. Use it when the calls don't depend on each other. (`new Promise` makes a promise by hand: calling `resolve` fulfills it.)

### Experiment 7: the loop that doesn't wait

**Objective.** See whether `forEach` waits for `async` functions.

```js
const wait = (ms) => new Promise((resolve) => setTimeout(resolve, ms));

async function save(id) {
  await wait(50);
  console.log(`saved ${id}`);
}

[1, 2].forEach(async (id) => await save(id));
console.log('forEach: done?');

await wait(200);

for (const id of [3, 4]) await save(id);
console.log('for: done');
```

**Predict.** Where does "forEach: done?" appear?

**Observe.**

```text
forEach: done?
saved 1
saved 2
saved 3
saved 4
for: done
```

**Explain.** `forEach` calls the function and **ignores the promise**. So the line after it runs at once. A `for ... of` loop with `await` waits for each save. To run them together, use `await Promise.all(ids.map(save))`. With thousands of IDs, that starts thousands of saves at once, so send them in groups: `ids.slice(i, i + 10)` in a loop.

**Apply.** `forEach` with `async` is nearly always a mistake.

### When one of them fails

```js
const wait = (ms) => new Promise((resolve) => setTimeout(resolve, ms));

async function charge() {
  await wait(50);
  throw new Error('card declined');
}

async function reserve() {
  await wait(100);
  console.log('stock reserved');
}

try {
  await Promise.all([charge(), reserve()]);
} catch (error) {
  console.log(`caught: ${error.message}`);
}

await wait(200);
const results = await Promise.allSettled([charge(), reserve()]);
console.log(results.map((result) => result.status));
```

```text
caught: card declined
stock reserved
stock reserved
[ 'rejected', 'fulfilled' ]
```

Look at the second line. The order failed, and the stock was reserved **afterwards**. `Promise.all` rejects as soon as one promise rejects. It **doesn't cancel** the others. They go on, and nobody waits for them. `Promise.allSettled` waits for all and tells you each result. To stop waiting for a request, you need an [`AbortController`](https://developer.mozilla.org/en-US/docs/Web/API/AbortController). The operation must accept its signal, and aborting doesn't undo what the server has already done. Two relatives: `Promise.race` settles with the first promise that settles, and `Promise.any` with the first that succeeds.

So what about the reserved stock? Release it, after `allSettled` has told you that the charge failed. Or run the steps one after another, and undo the first if the second fails: reserve the stock, then charge, and release the stock if the charge fails.

*Source: [Promise.all](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise/all).*

### Calling an API

`fetch` is the usual way to ask a server, and it has two traps. It **doesn't throw** for an answer such as 500. And by itself, it waits much too long for a silent server. This example starts its own small server, so it runs alone:

```ts
import { createServer } from 'node:http';
import { z } from 'zod';

const server = createServer((request, response) => {
  if (request.url === '/ok') response.end('{ "price": 20 }');
  if (request.url === '/broken') response.writeHead(500).end('<h1>Sorry</h1>');
  // any other address: no answer at all
}).listen(0);
const address = server.address() as { port: number };

const Product = z.object({ price: z.number() });

async function getProduct(path: string) {
  const url = `http://localhost:${address.port}/${path}`;
  const response = await fetch(url, { signal: AbortSignal.timeout(200) });
  if (!response.ok) throw new Error(`HTTP ${response.status}`);
  return Product.parse(await response.json());
}

for (const path of ['ok', 'broken', 'silent']) {
  try {
    console.log(path, await getProduct(path));
  } catch (error) {
    console.log(path, error instanceof Error ? error.message : error);
  }
}
server.closeAllConnections();
server.close();
```

```text
ok { price: 20 }
broken HTTP 500
silent The operation was aborted due to timeout
```

Check `response.ok`, set a time limit with `AbortSignal.timeout`, and check the data (`z.object` is explained in [lesson 18](#18-validation-check-data-from-outside)). In TypeScript, a caught value is `unknown`, so `instanceof Error` comes before `.message`.

A time limit that ran out doesn't mean "failed". It means **unknown**: the server may have done the work. Stopping to wait doesn't undo it.

*Source: [using fetch](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch).*

### Experiment 8: the forgotten `await`

**Objective.** See where an error goes when nobody waits.

```js
async function sendMail() {
  throw new Error('mail server down');
}

function placeOrder() {
  try {
    sendMail();                  // no await
    console.log('order placed');
  } catch {
    console.log('caught');
  }
}

placeOrder();
setTimeout(() => console.log('still running'), 100);
```

**Predict.** `sendMail` fails inside a `try`. What is printed, and does the program go on?

**Observe.**

```text
order placed
Error: mail server down
```

**Explain.** Without `await`, the call returns a promise, and the `try` block ends before the promise is rejected. So the `catch` never runs. Nobody handles the rejection, and **Node stops the whole program** by default. That's why "still running" is missing. A browser only writes it to the console. *Source: [unhandled rejections](https://nodejs.org/api/cli.html#--unhandled-rejectionsmode).*

**Apply.** Await every promise, or add a `.catch`. A linter rule for floating promises finds the rest.

### Check your understanding

**Check yourself 7.** Stock and price are loaded with `Promise.all`. The price call fails after 50 ms, and the stock call takes 2 s. When does your `catch` run, and what happens to the stock call?

**Check yourself 8.** The shop saves 5,000 orders with `await Promise.all(orders.map(save))`. What can go wrong?

[Answers](#answers-to-lesson-7)

## 8. Modules: share code between files

The shop has one stock counter. How do two files share it?

Each file is a **module**. It has its own scope, and shares only what it **exports**. Another file **imports** it. In browsers and in Node, this is the standard system, called **ES modules**.

The file `stock.js`:

```js
export let count = 3;

export function sell() {
  count -= 1;
}
```

And the file that uses it, `modules.js`:

```js
import { count, sell } from './stock.js';

console.log(count);
sell();
console.log(count);

try {
  count = 100;
} catch (error) {
  console.log(error.message);
}
```

```text
3
2
Assignment to constant variable.
```

The imported `count` changed by itself. An import is a **live, read-only view** of the exported variable, and not a copy. You can't assign to it from outside. *Source: [modules](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Modules).*

Older Node code uses `require` instead. A module runs **once**, however many files import it. So a module-level variable exists once per process, a simple shared object. Each worker thread and each server has its own. On a server, that also means all requests share it. Don't keep one customer's data there.

### Check your understanding

**Check yourself 9.** A server module keeps `let currentUser` and sets it at the start of each request. The handler then awaits a database call. What can go wrong?

[Answer](#answers-to-lesson-8)


## 9. What TypeScript is: types, gone at run time

In lesson 2, `'20' + 20` gave `'2020'`. The program ran, and nobody complained. Could a tool complain before the customer sees it?

**TypeScript is JavaScript with types, and a compiler that checks them.** You write the types, the compiler checks them, and then it **removes** them. What runs is plain JavaScript.

The compiler turns this program into the one below it:

```ts
function withShipping(price: number): number {
  return price + 5;
}

const answer = JSON.parse('{ "price": "20" }');
console.log(withShipping(answer.price));
```

```text
function withShipping(price) {
    return price + 5;
}
const answer = JSON.parse('{ "price": "20" }');
console.log(withShipping(answer.price));
export {};
```

The types are gone, and `export {}` only marks the file as a module. Because nothing is left, **types don't exist when the program runs**. They can't check anything then.

### Experiment 9: a text that claims to be a number

**Objective.** See what a type does with data that arrives at run time.

The server's answer says `"20"`, a text. Our function says `price: number`.

**Predict.** Does the compiler complain about the program above? What does it print?

**Observe.**

```text
205
```

**Explain.** `JSON.parse` returns `any`, which switches the check off for that value. So the compiler had nothing to say. At run time, the type is gone, and `'20' + 5` joins text.

**Apply.** A type is a claim. It's checked only where the compiler can see the data. Lesson 18 shows what to do at the border.

### Node runs it, the compiler rejects it

Since [Node.js 24 can run `.ts` files directly](https://nodejs.org/api/typescript.html#type-stripping), you may not even notice the compiler. Node only **strips** the types. It doesn't check them:

```ts
const price: number = 'twenty';
console.log(typeof price, price);
```

```text
string twenty
```

That ran, and the value is a string. The compiler refuses the same file:

```text
line 1: TS2322: Type 'string' is not assignable to type 'number'.
```

So a test run can't replace a type check. Run `tsc --noEmit` in your build.

Some TypeScript is more than types, and Node can't strip it. An `enum` becomes real JavaScript code:

```ts
enum Status {
  New,
  Paid,
}
console.log(Status.Paid);
```

```text
SyntaxError [ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX]: TypeScript enum is not supported
  in strip-only mode
```

The compiler option `erasableSyntaxOnly` rejects such features before Node does. With several files, Node also needs the `.ts` extension in imports, and `import type` for types.

*Sources: [TypeScript everyday types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html), [Node type stripping](https://nodejs.org/api/typescript.html#type-stripping).*

### Check your understanding

**Check yourself 10.** A test suite runs `.ts` files with Node and passes. The build still fails. How is that possible?

[Answer](#answers-to-lesson-9)

## 10. Structural typing: shapes, not names

A colleague passes a voucher to a function that expects a product. Should the compiler refuse?

```ts
interface Product {
  name: string;
  price: number;
}

function label(product: Product): string {
  return `${product.name}: ${product.price}`;
}

const voucher = { name: 'Gift card', price: 50, code: 'SECRET' };
console.log(label(voucher));
```

```text
Gift card: 50
```

It doesn't. The voucher has a `name` and a `price`, so it **fits**. TypeScript compares the **shape** of values, and not the names of types. This is **structural typing**. In C# or Java, two types with the same fields are still two types. Here they are the same.

A fresh object written in place is checked more strictly. This is the **excess property check**:

```ts
interface Product {
  name: string;
  price: number;
}

const bell: Product = { name: 'Bell', price: 5, colour: 'red' };
```

```text
line 6: TS2353: Object literal may only specify known properties, and 'colour'
  does not exist in type 'Product'.
```

With a variable in between, as with the voucher, there's no such error.

### Experiment 10: the password in the answer

**Objective.** See whether a type removes extra properties.

```ts
interface PublicUser {
  name: string;
}

const row = { name: 'Anna', passwordHash: 'x9f3k' };   // from the database
const user: PublicUser = row;

console.log(JSON.stringify(user));
```

**Predict.** `user` has the type `PublicUser`, with only a name. What is sent to the customer?

**Observe.**

```text
{"name":"Anna","passwordHash":"x9f3k"}
```

**Explain.** The type only limits what the **code** may read. The object is the same object, with all its properties, and `JSON.stringify` sends them all.

**Apply.** Build the public object explicitly, with the fields you want, or use a schema that drops the others (lesson 18). Never rely on a type to hide data.

### When two types must not mix

An order ID and a customer ID are both strings. To the compiler, they're the same shape. A common trick is a **branded type**, which adds a property that exists only in the type:

```ts
type OrderId = string & { readonly __brand: 'OrderId' };
type CustomerId = string & { readonly __brand: 'CustomerId' };

const orderId = (value: string) => value as OrderId;
const customerId = (value: string) => value as CustomerId;

function cancel(id: OrderId) {
  console.log(`cancel ${id}`);
}

cancel(orderId('o-7'));
console.log(typeof customerId('c-1'));
```

```text
cancel o-7
string
```

At run time, it's still a string. But passing the wrong one is now an error:

```ts
type OrderId = string & { readonly __brand: 'OrderId' };
type CustomerId = string & { readonly __brand: 'CustomerId' };

declare const customer: CustomerId;
declare function cancel(id: OrderId): void;

cancel(customer);
```

```text
line 7: TS2345: Argument of type 'CustomerId' is not assignable to parameter of
  type 'OrderId'.
  Type 'CustomerId' is not assignable to type '{ readonly __brand: "OrderId"; }'.
    Types of property '__brand' are incompatible.
      Type '"CustomerId"' is not assignable to type '"OrderId"'.
```

### `interface` or `type`?

Both describe shapes, and for a plain object they behave the same. These are the differences:

| | `interface` | `type` |
| --- | --- | --- |
| Union, `string \| number` | Not possible | Possible |
| Combine | `extends` | `&`, an **intersection** |
| Same name twice | The declarations **merge** | Error |
| `id: string` combined with `id: number` | `extends`: an error at the declaration | `&`: `id` silently becomes `never` |

**Recommendation:** use `interface` for object shapes that others extend, and `type` for unions and for everything else. The important point is to be consistent.

*Source: [type compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html).*

### Check your understanding

**Check yourself 11.** A function accepts `{ id: string }`. You pass a whole database row. Does it compile, and what might go wrong later?

[Answer](#answers-to-lesson-10)

## 11. Type inference: what the compiler works out

You don't need to write every type. The compiler **infers** it from the value. Which type does it choose?

```ts
const paid = 'paid';              // type "paid": a const can't change
let status = 'paid';              // type string: a let can change
const order = { status: 'paid' }; // status: string, a property can change
const fixed = { status: 'paid' } as const; // status: "paid", read-only
```

A type such as `'paid'` that allows one exact value is a **literal type**. The widening to `string` surprises people in this case:

```ts
type Status = 'new' | 'paid';
declare function ship(status: Status): void;

const order = { status: 'paid' };
ship(order.status);
```

```text
line 5: TS2345: Argument of type 'string' is not assignable to parameter of type
  'Status'.
```

`order.status` can be changed to any text, so the compiler calls it `string`. Write `as const`, or give the object a type.

### Annotate, or `satisfies`?

A list of routes must fit a type. There are two ways to say it, and they differ:

```ts
type Routes = Record<string, string | string[]>;

const routes: Routes = { home: '/', admin: ['/admin'] };

routes.home.toUpperCase();
routes.hmoe;
```

```text
line 5: TS2339: Property 'toUpperCase' does not exist on type 'string | string[]'.
  Property 'toUpperCase' does not exist on type 'string[]'.
```

With the annotation, the compiler forgets what you wrote and keeps only the declared type. So `home` may be a list, and it doesn't know it isn't. And there is a second problem: the last line, with the misspelled `hmoe`, has **no error**, because a `Record<string, ...>` accepts any name.

`satisfies` checks the value against the type, and **keeps the type that the compiler infers**. So `home` is a `string`, and not `string | string[]`:

```ts
type Routes = Record<string, string | string[]>;

const routes = {
  home: '/',
  admin: ['/admin', '/manage'],
} satisfies Routes;

console.log(routes.home.toUpperCase());
console.log(routes.admin.length);
```

```text
/
2
```

**Recommendation:** let inference work for local variables. Write types for function parameters, return values of exported functions, and data that crosses a border.

### Check your understanding

**Check yourself 12.** A config object is annotated as `Record<string, number>`. Somebody reads `config.timeuot`. What does the compiler say, and what is the value?

[Answer](#answers-to-lesson-11)

## 12. Narrowing: from many possible types to one

A function accepts a text, a number, a list or nothing. Inside, you must find out which one it is.

```ts
function describe(value: string | number | string[] | null): string {
  if (value === null) return 'nothing';
  if (typeof value === 'string') return `text with ${value.length} letters`;
  if (Array.isArray(value)) return `${value.length} items`;
  return `number ${value.toFixed(2)}`;
}

console.log(describe(null));
console.log(describe('Lock'));
console.log(describe(['Helmet', 'Bell']));
console.log(describe(7));
```

```text
nothing
text with 4 letters
2 items
number 7.00
```

After `typeof value === 'string'`, the compiler knows that `value` is a string. It follows your `if` statements and **narrows** the type. It understands `typeof`, `instanceof`, `in`, comparisons with `===` and `null`, and functions such as `Array.isArray`. After each `return`, the handled case is gone.

A check can be weaker than it looks. `typeof null` is `'object'`, so `typeof items === 'object'` still lets `null` through, and the compiler knows it. A check like `if (name)` also narrows, but it throws away `''`, as in lesson 2.

### A callback keeps less

The compiler can't know when a callback runs. A variable that is assigned again later loses its narrowing inside it:

```ts
declare function later(work: () => void): void;

let coupon: string | null = 'SPRING';
if (coupon !== null) {
  later(() => coupon.length);
}
coupon = null;
```

```text
line 5: TS18047: 'coupon' is possibly 'null'.
```

### Experiment 11: the check that was true once

**Objective.** See whether the compiler notices that a function changed an object.

```ts
const order: { coupon: string | null } = { coupon: 'SPRING' };

function clearCoupon() {
  order.coupon = null;
}

if (order.coupon !== null) {
  clearCoupon();
  console.log(order.coupon.length);    // the compiler still says: string
}
```

**Predict.** The compiler accepts this program. What happens when it runs?

**Observe.**

```text
TypeError: Cannot read properties of null (reading 'length')
```

**Explain.** The compiler checked `coupon` on the line with `if`. It doesn't follow what `clearCoupon` does, and keeps the narrowed type. At run time, the value is `null`.

**Apply.** Copy the value into a `const` **before** the check, and then check and use the copy: `const coupon = order.coupon; if (coupon !== null) { ... }`.

*Source: [narrowing](https://www.typescriptlang.org/docs/handbook/2/narrowing.html).*

### Check your understanding

**Check yourself 13.** `if (!quantity) return;` narrows `number | undefined` to `number`. Which valid value does it also throw away?

[Answer](#answers-to-lesson-12)

## 13. Discriminated unions: no impossible states

A page loads orders. A first model says:

```ts
interface Page {
  loading: boolean;
  orders?: string[];
  error?: string;
}
```

It allows states that make no sense: loading **and** an error, or nothing at all. Every reader of this object must guess what the combination means.

### The solution

Say that there are exactly three cases, and give each only its own data:

```ts
type State =
  | { kind: 'loading' }
  | { kind: 'done'; items: string[] }
  | { kind: 'failed'; message: string };

function show(state: State): string {
  switch (state.kind) {
    case 'loading':
      return 'Loading ...';
    case 'done':
      return `${state.items.length} items`;
    case 'failed':
      return state.message;
    default: {
      const nothingLeft: never = state;
      return nothingLeft;
    }
  }
}

console.log(show({ kind: 'done', items: ['Helmet'] }));
console.log(show({ kind: 'failed', message: 'No connection' }));
```

```text
1 items
No connection
```

The property `kind` tells the cases apart. This is a **discriminated union**. After `case 'done'`, the compiler knows that `items` exists. In the loading case, `items` doesn't exist at all.

### `never`: nothing left

In `default`, all cases are handled, so `state` has the type **`never`**, the type of no value. That line turns into a check that the list is complete. Here, a new case `empty` was added to a type and forgotten in the `switch`:

```ts
type State = { kind: 'loading' } | { kind: 'done' } | { kind: 'empty' };

function show(state: State): string {
  switch (state.kind) {
    case 'loading':
      return 'Loading ...';
    case 'done':
      return 'Done';
    default: {
      const nothingLeft: never = state;
      return nothingLeft;
    }
  }
}
```

```text
line 10: TS2322: Type '{ kind: "empty"; }' is not assignable to type 'never'.
```

The compiler names the case that you forgot, at build time. This is an **exhaustiveness check**, and it's the best reason to model states as unions.

### Check your understanding

**Check yourself 14.** A function returns `{ ok: true; value: T } | { ok: false; error: string }`. Why is that better than throwing, and when is it worse?

[Answer](#answers-to-lesson-13)

## 14. `any`, `unknown` and "trust me"

A value arrives and you don't know what it is. There are two types for that, and they are opposites.

**`any` switches the check off.** You can do anything with it, and it spreads: what you read from an `any` is `any` too.

**`unknown` means: something, and you must find out.** You can't use it before you check it. Reading `answer.price` from an `unknown` gives the error "`answer` is of type `unknown`".

**Recommendation:** for data from outside, use `unknown`. Keep `any` for moving old JavaScript step by step.

### Telling the compiler what you believe

Sometimes you write `value as Product`. This is a **type assertion**. It changes nothing at run time, and checks almost nothing:

```ts
interface Product {
  name: string;
}

const product = {} as Product;       // "trust me"
try {
  console.log(product.name.toUpperCase());
} catch (error) {
  console.log((error as Error).message);
}
```

```text
Cannot read properties of undefined (reading 'toUpperCase')
```

The same is true of `value!`, which says "this isn't `null`". Both are claims that nobody checks. Look for them in every review.

A caught error is `unknown` too. Check it with `instanceof Error`, rather than `as Error` as here.

### Check your understanding

**Check yourself 15.** With the browser's types, `response.json()` returns `Promise<any>`. A colleague writes `const p: Product = await response.json();`. What has been checked?

[Answer](#answers-to-lesson-14)

## 15. Generics: one function for many types

We want the prices of all products, and the names of all products. Do we write two functions?

A **generic** function takes a **type** as a parameter:

```ts
function pluck<T, K extends keyof T>(items: T[], key: K): T[K][] {
  return items.map((item) => item[key]);
}

const products = [
  { name: 'Helmet', price: 40 },
  { name: 'Lock', price: 20 },
];

console.log(pluck(products, 'price'));
console.log(pluck(products, 'name'));
```

```text
[ 40, 20 ]
[ 'Helmet', 'Lock' ]
```

Read `<T, K extends keyof T>` like this: `T` is the type of the items. `keyof T` is the union of its property names. `K` must be one of them. And `T[K]` is the type of that property. So the call with `'price'` returns `number[]`, and a misspelling is an error:

```ts
declare function pluck<T, K extends keyof T>(items: T[], key: K): T[K][];

pluck([{ name: 'Helmet', price: 40 }], 'prise');
```

```text
line 3: TS2345: Argument of type '"prise"' is not assignable to parameter of type
  '"name" | "price"'.
```

You rarely write `T` when you call: the compiler infers it from the arguments. `extends` limits what `T` may be. It's called a **constraint**.

### A generic that only pretends

```ts
function parse<T>(json: string): T {
  return JSON.parse(json);
}

const product = parse<{ price: number }>('{ "price": "20" }');
console.log(product.price + product.price);
```

```text
2020
```

`T` appears only in the return type. So nothing connects it to the data, and `parse<...>` is a cast with a nicer name. The same is true of many `get<Product>()` methods. **A generic should connect at least two places**, such as a parameter and the result.

A **type** can take a parameter too. A list that arrives in pages is the classic case, and `Page<Product>` then reads as it sounds:

```ts
interface Page<T> {
  items: T[];
  next?: string;            // missing on the last page
}
```

*Source: [generics](https://www.typescriptlang.org/docs/handbook/2/generics.html).*

### Check your understanding

**Check yourself 16.** `function first<T>(items: T[]): T` returns `items[0]`. What is wrong with the return type?

[Answer](#answers-to-lesson-15)

## 16. Utility and mapped types: types from types

The product has an ID, a name and a price. The form for a new product has no ID yet. Writing the type twice means changing it twice.

TypeScript can build one type from another:

| Utility type | Gives |
| --- | --- |
| `Partial<T>` | All properties optional |
| `Required<T>` | All properties required |
| `Readonly<T>` | No property can be assigned |
| `Pick<T, K>` | Only the properties `K` |
| `Omit<T, K>` | All but the properties `K` |
| `Record<K, V>` | An object with keys `K` and values `V` |
| `ReturnType<F>` | What a function returns |
| `Exclude<U, X>`, `Extract<U, X>` | The members of a **union** without `X`, or only those that fit `X` |
| `NonNullable<T>` | `T` without `null` and `undefined` |

Behind most of them is a **mapped type**, a loop over the keys:

```ts
type Optional<T> = { [K in keyof T]?: T[K] };
```

Three of these surprise people.

**`Readonly` is shallow.** It protects the property, and not what's inside:

```ts
interface Product {
  name: string;
  tags: string[];
}

const helmet: Readonly<Product> = { name: 'Helmet', tags: ['new'] };
helmet.tags.push('sale');           // allowed
console.log(helmet);
```

```text
{ name: 'Helmet', tags: [ 'new', 'sale' ] }
```

**`Omit` doesn't check the name.** A misspelled key is accepted, and nothing is removed:

```ts
interface Product {
  id: number;
  name: string;
}

type Draft = Omit<Product, 'idd'>;      // misspelled, and accepted

const draft: Draft = { id: 1, name: 'Lock' };
console.log(Object.keys(draft));
```

```text
[ 'id', 'name' ]
```

**`Omit` on a union merges the cases.** It keeps only the properties that all cases share:

```ts
type Payment =
  | { id: string; kind: 'card'; last4: string }
  | { id: string; kind: 'bank'; iban: string };

type NewPayment = Omit<Payment, 'id'>;

const card: NewPayment = { kind: 'card', last4: '4242' };
```

```text
line 7: TS2353: Object literal may only specify known properties, and 'last4' does
  not exist in type 'NewPayment'.
```

The repair applies `Omit` to each case by itself:

```ts
type DistributiveOmit<T, K extends PropertyKey> =
  T extends unknown ? Omit<T, K> : never;
```

In a conditional type, `A extends B ? X : Y`, something special happens when `A` is a type parameter on its own, as `T` here. The condition is applied to each member of a union. That is called **distribution**.

*Source: [utility types](https://www.typescriptlang.org/docs/handbook/utility-types.html).*

### Check your understanding

**Check yourself 17.** An update endpoint accepts `Partial<Product>`. A client sends `{ "id": 7, "price": -1 }`. Which problems does the type prevent?

[Answer](#answers-to-lesson-16)

## 17. Strict mode: how strict should you be?

The same code can be accepted or rejected. It depends on the settings in **`tsconfig.json`**.

Since TypeScript 6.0, [`strict` is on by default](https://devblogs.microsoft.com/typescript/announcing-typescript-6-0/). It turns on a group of checks. Two of them matter most:

- `noImplicitAny`: the compiler refuses to guess `any`.
- `strictNullChecks`: `null` and `undefined` are not part of other types. You must handle them.

```ts
function add(a, b) {
  return a + b;
}
```

```text
line 1: TS7006: Parameter 'a' implicitly has an 'any' type.
line 1: TS7006: Parameter 'b' implicitly has an 'any' type.
```

Some useful checks aren't part of `strict`.

### Experiment 12: the empty list

**Objective.** See what the compiler believes about `list[0]`.

```ts
const prices: number[] = [];

try {
  console.log(prices[0].toFixed(2));
} catch (error) {
  console.log((error as Error).message);
}
```

**Predict.** The list is empty, and `strict` is on. Does this compile?

**Observe.** It compiles, and this is what it prints when it runs:

```text
Cannot read properties of undefined (reading 'toFixed')
```

**Explain.** Under `strict`, `prices[0]` has the type `number`. With the option `noUncheckedIndexedAccess`, it's `number | undefined`, and the compiler stops you:

```ts
const prices: number[] = [];
prices[0].toFixed(2);
```

```text
line 2: TS2532: Object is possibly 'undefined'.
```

**Apply.** Turn it on in new projects. In old projects, it brings many errors at once.

Another option, `exactOptionalPropertyTypes`, makes "missing" and "set to `undefined`" different:

```ts
interface Patch {
  name?: string;
}
const patch: Patch = { name: undefined };
```

```text
line 4: TS2375: Type '{ name: undefined; }' is not assignable to type 'Patch' with
  'exactOptionalPropertyTypes: true'. Consider adding 'undefined' to the types of
  the target's properties.
  Types of property 'name' are incompatible.
    Type 'undefined' is not assignable to type 'string'.
```

The command `tsc --init` turns both on. *Source: [the options](https://www.typescriptlang.org/tsconfig/noUncheckedIndexedAccess.html).*

### Making an old project strict

To move JavaScript to TypeScript, start with `allowJs`, so that both live together. Write new files in TypeScript, type the borders first, and then the files that change often. Measure the share of TypeScript files and the number of `any`, and watch both go the right way.

**Recommendation:** don't switch everything on at once. Turn on one option, fix or mark the errors with `// @ts-expect-error` and a reason, and fail the build for new ones. `@ts-expect-error` becomes an error itself once the line is correct, so the marks disappear over time.

### Check your understanding

**Check yourself 18.** With `strict` on, `users.find(u => u.id === 1).name` doesn't compile, but `users[0].name` does. Why?

[Answer](#answers-to-lesson-17)

## 18. Validation: check data from outside

The types in your program are only as true as the data that fills them. What if the server sends something else?

The places where data comes in are the **borders**: API answers, request bodies, files, message queues, environment variables, and `localStorage`. There, a type is only a wish.

### Experiment 13: a guard that lies

A **type guard** is a function that returns `value is Product`. The compiler believes its answer.

**Objective.** See whether the compiler checks the guard.

```ts
interface Product {
  name: string;
  price: number;
}

function isProduct(value: unknown): value is Product {
  return typeof value === 'object' && value !== null && 'name' in value;
}

const answer: unknown = JSON.parse('{ "name": "Helmet", "price": "20" }');
if (isProduct(answer)) {
  console.log(answer.price + answer.price);
}
```

**Predict.** The guard only asks whether `name` exists. Is there a compile error?

**Observe.**

```text
2020
```

**Explain.** The compiler trusts your function completely. It checked nothing about `price`, so the text `"20"` was added to itself.

**Apply.** A hand-written guard is a promise. Test it like code, because it is code.

### A schema checks, and gives you the type

With a validation library, you describe the data **once** as an object that exists at run time. The type comes from it. Here we use [Zod](https://zod.dev/):

```ts
import { z } from 'zod';

const Product = z.object({ name: z.string(), price: z.number() });
type Product = z.infer<typeof Product>;      // the type comes from the schema

const bad = Product.safeParse({ name: 'Helmet', price: '20' });
console.log(bad.success, bad.error?.issues[0].path, bad.error?.issues[0].message);

const good: Product = Product.parse({ name: 'Lock', price: 20, secret: 'x' });
console.log(good);
```

```text
false [ 'price' ] Invalid input: expected number, received string
{ name: 'Lock', price: 20 }
```

`typeof Product`, in a type position, means "the type of this value". `?.` reads a property only if the object is there. The bad price is found at the border, with the path of the field. The good answer lost its extra `secret`, because Zod drops unknown keys by default. That helps only if you use what `parse` returns, and not the original object. Lesson 10's leak can't happen this way.

```mermaid
flowchart LR
  A["Outside: unknown"] --> B["Check at the border"]
  B -->|good| C["Inside: typed"]
  B -->|bad| D["Error with the field"]
```

*Check once, where the data enters. Inside, trust the types.*

### Who writes the types?

For your own API, don't write them twice by hand. Generate them from the API description (OpenAPI), or share one package of schemas. Remember that a generated type is also only a claim: an old server or a cache may send the old shape.

### Check your understanding

**Check yourself 19.** Your team generates TypeScript types from the API description. Why can the frontend still crash after a release?

[Answer](#answers-to-lesson-18)

## 19. Unsound types: where the compiler is wrong

TypeScript accepts some programs that will fail. That's on purpose: a stricter rule would reject much normal JavaScript.

### Experiment 14: a cat in the dog list

**Objective.** See what happens when a list is widened.

```ts
interface Animal {
  name: string;
}
interface Dog extends Animal {
  bark(): string;
}

const dogs: Dog[] = [];
const animals: Animal[] = dogs;      // the same array, a wider type
animals.push({ name: 'Cat' });

try {
  console.log(dogs[0].bark());
} catch (error) {
  console.log((error as Error).message);
}
```

**Predict.** `animals` and `dogs` are the same array. The compiler accepts the `push` of a cat. What happens at the last line?

**Observe.**

```text
dogs[0].bark is not a function
```

**Explain.** An array of `Dog` is accepted where an array of `Animal` is expected. Reading is safe, but writing isn't. This is called **array covariance**, and TypeScript allows it.

### Method or property?

The way you write a function in an interface changes how it's checked:

```ts
interface Event2 { type: string }
interface Click extends Event2 { x: number }

interface AsProperty { handle: (event: Event2) => void }
interface AsMethod { handle(event: Event2): void }

const onClick = (event: Click) => console.log(event.x);

const first: AsMethod = { handle: onClick };
const second: AsProperty = { handle: onClick };
```

```text
line 10: TS2322: Type '(event: Click) => void' is not assignable to type '(event:
  Event2) => void'.
  Types of parameters 'event' and 'event' are incompatible.
    Property 'x' is missing in type 'Event2' but required in type 'Click'.
```

Only the **property** form is checked strictly. The method form accepts a handler that needs more than the caller will give. This is called **bivariance**, and it's why `strictFunctionTypes` doesn't help with methods. **Recommendation:** write callbacks as properties.

### The list of holes

| Hole | Lesson |
| --- | --- |
| `any`, and everything that returns it, such as `JSON.parse` | [14](#14-any-unknown-and-trust-me) |
| `as` and `!` | [14](#14-any-unknown-and-trust-me) |
| A type guard that checks too little | [18](#experiment-13-a-guard-that-lies) |
| A narrowed value that a function changes | [12](#experiment-11-the-check-that-was-true-once) |
| `list[0]` without `noUncheckedIndexedAccess` | [17](#experiment-12-the-empty-list) |
| Arrays and methods, as above | 19 |

*Source: [strictFunctionTypes](https://www.typescriptlang.org/tsconfig/strictFunctionTypes.html).*

### Check your understanding

**Check yourself 20.** A colleague says: "It compiles, so it can't throw a `TypeError`." Give two reasons why that's wrong.

[Answer](#answers-to-lesson-19)

## 20. Older code and new tools

### TypeScript 6 and 7

[TypeScript 7.0](https://devblogs.microsoft.com/typescript/announcing-typescript-7-0/), from July 2026, is a new compiler written in Go. Its authors report builds that are about 8 to 12 times faster. 7.1 came out in December 2026. The language is the same, but two costs of an upgrade stand out:

- Settings that 6.0 marked as old are now errors, such as `target: es5` and `baseUrl`.
- Tools that used the old programming interface of the compiler need time. `typescript-eslint` stays on 6.0, and [Angular 22.3 requires TypeScript 6.0](https://angular.dev/reference/versions).

So a team may run 7 for checking and 6 for some tools. Read the tool's requirements before you upgrade.

Also since 6.0, `types` is empty by default. So the global names of a package such as `@types/node` are there only if you list it.

### Things you meet in older code

| You see | Meaning |
| --- | --- |
| `enum` | A real object at run time. Many teams prefer a union of literals. |
| `namespace` | An old way of grouping. Use modules. |
| `@Component`, `@Injectable` | **Decorators**. Frameworks use them to add behaviour or information. |
| `*.d.ts` | A **declaration file**: types for JavaScript, without code |
| `// @ts-ignore` | Hides an error. Prefer `@ts-expect-error`. |

Types for a JavaScript library often come from a package named `@types/...`. They're written apart from the library, so they can be wrong or old.

### Check your understanding

**Check yourself 21.** After an upgrade, `process.env` gives "Cannot find name 'process'". Where do you look?

[Answer](#answers-to-lesson-20)


## 21. Problems from production

Five problems, written as you would meet them.

### Problem 1: the price is "205"

**What you see.** Some totals are absurd, for example 205 instead of 25. Only for data from one partner.

**The setup.** `JSON.parse` or `response.json()` fills a typed variable.

**What happens.** The partner sends `"20"`. The type says `number`, and nothing checks it ([experiment 9](#experiment-9-a-text-that-claims-to-be-a-number)).

**How to confirm it.** Log `typeof price` where the data arrives.

**The fix.** Validate at the border with a schema.

**The trade-off.** Checking costs time and code. Do it where data enters, and not between your own functions.

### Problem 2: a password hash in the response

**What you see.** A security review finds `passwordHash` in the answer of `GET /users/me`.

**The setup.** The handler returns a database row with the type `PublicUser`.

**What happens.** A type removes nothing ([experiment 10](#experiment-10-the-password-in-the-answer)).

**How to confirm it.** Call the endpoint and read the raw answer, and not the typed object.

**The fix.** Map the row to a new object with only the public fields, or use a response schema that drops the rest. Add a test on the exact keys.

**The trade-off.** A mapping is one more place to change when a field is added.

### Problem 3: the server keeps restarting

**What you see.** The process stops and restarts a few times a day. The log ends with an error from the mail server.

**The code.** `placeOrder` calls `sendMail()` without `await`.

**What happens.** The rejected promise is unhandled, and Node ends the program ([experiment 8](#experiment-8-the-forgotten-await)). All requests in progress are cut off.

**How to confirm it.** Search the log for the last lines before each restart.

**The fix.** Await the call inside `try` and `catch`, or add a `.catch` that logs. For work that may happen later, put a message on a queue.

**The trade-off.** With `await`, the customer waits for the mail server.

### Problem 4: everything freezes

**What you see.** For some seconds, no request is answered, not even the health check. The processor is busy.

**The code.** A report endpoint sorts and formats a very large list.

**What happens.** One thread runs your code. A long calculation stops the event loop ([experiment 5](#experiment-5-one-long-calculation)).

**How to confirm it.** Measure the delay of a timer, or use Node's event loop delay monitor.

**The fix.** Page the data, stream it, give the work to a worker thread, or move it to a background job.

**The trade-off.** A worker or a job is more moving parts.

### Problem 5: the page is slow

**What you see.** A product page takes 1.2 s, although each service answers in at most half a second.

**The code.** Three calls, each with its own `await`.

**What happens.** They run one after another ([lesson 7](#one-after-another-or-together)).

**How to confirm it.** Look at the timings in the network tab or in traces: the calls don't overlap.

**The fix.** `Promise.all` for calls that don't depend on each other.

**The trade-off.** One failure rejects all. Decide which data the page can live without, and catch those errors one by one. More calls at once also mean more load on the other services.

### From the sign to the cause

| What you see | Look here first |
| --- | --- |
| `'2020'` instead of `40` | Data from outside is a text ([lesson 9](#experiment-9-a-text-that-claims-to-be-a-number)) |
| "Cannot read properties of undefined" | `this` lost ([lesson 4](#4-this-which-object-does-a-function-use)), or a type assertion ([lesson 14](#14-any-unknown-and-trust-me)) |
| A value of `0` is replaced | `\|\|` instead of `??` ([experiment 1](#experiment-1-the-discount-of-zero)) |
| All callbacks show the last value | `var` in a loop ([experiment 2](#experiment-2-three-mails)) |
| The next line runs too early | A missing `await`, or `forEach` ([experiment 7](#experiment-7-the-loop-that-doesnt-wait)) |
| A method is missing on server data | It's a plain object ([lesson 5](#json-forgets-the-class)) |

## 22. Decisions about design

These are recommendations. They depend on your team and your application.

### Where do you check data?

At every border where you don't control the sender: public APIs, partners, queues, files and configuration. Between your own modules, the types are enough. Validate configuration at start, so that a wrong value stops the program and not a customer's order.

### How strict?

New projects: `strict`, `noUncheckedIndexedAccess`, and a linter rule against unhandled promises. Old projects: one option at a time (see [lesson 17](#making-an-old-project-strict)). Strictness costs time at the start, and saves debugging later.

### Sharing types between frontend and backend

A shared package of types is simple, when both are released together. When they are released at different times, an old client talks to a new server. Then changes must be **compatible**: add only optional request fields, don't rename, and remove a field only in a later release, when no client uses it. A description such as OpenAPI is the neutral contract when the server isn't written in TypeScript.

Even **adding a value** can break an old client. Say the server adds the status `refunded`:

```ts
type Status = 'new' | 'paid';

function label(status: Status): string {
  switch (status) {
    case 'new':
      return 'New order';
    case 'paid':
      return 'Paid';
    default: {
      const nothingLeft: never = status;
      return nothingLeft;
    }
  }
}

// last week's program, today's server
console.log(label(JSON.parse('"refunded"')));
```

```text
refunded
```

The `never` check works at build time only. At run time, the old program returns the raw value, or worse. So give every reader of outside data a fallback for unknown values, such as "Unknown status".

What happens to data that fails the check? Decide it in advance: reject the request with the field path, or set a queue message aside, and in both cases count it and alert when the number grows.

### `enum` or union of literals?

A union such as `'new' | 'paid'` disappears after the check, works with Node's type stripping, and matches JSON as it is. An `enum` gives names that exist at run time. **Recommendation:** unions, unless you need the object.

### Is a build step needed?

Node can run `.ts` files directly, which is pleasant for scripts and tools. It doesn't check types, and doesn't read `tsconfig.json`. For a service, keep a build that runs `tsc --noEmit` at least, and decide whether to ship JavaScript.

### When is TypeScript not worth it?

For a small script that one person runs once. For a team with a growing codebase, types pay for themselves in refactoring and code review. Types aren't tests: they check shapes, and not whether the price is right.

## 23. Preparing for the interview

This chapter helps you to **say** what you now understand. Answer aloud first. Then compare with the points.

Most questions here are for developers and senior developers. Staff and architect interviews rarely ask about language features. There, the questions are about borders: contracts between services, and how types help or mislead.

### What separates the levels

The question: **"How do you type data from an API?"**

- **A basic answer** writes an `interface` and casts.
- **A senior answer** says that types are erased, validates at the border with a schema, takes the type from the schema, and names the cost.
- **A staff answer** talks about versions: who owns the contract, how an old client and a new server get along, and what happens to bad data in production.

### Say it in one minute

**What is a closure?**

"A closure is a function together with the variables around it. It keeps access to them after the outer function has returned. It captures variables and not values, which is why a `var` in a loop gives all callbacks the last value. I use closures for private state and callbacks. The price is that everything the closure can reach stays in memory."

- Follow-up: why does `let` fix the loop? Each round has a new variable.

**How does the event loop work?**

- One thread runs the code. Slow work is done elsewhere and brings back callbacks.
- After the current code, all microtasks run, such as promise callbacks. Then one task, such as a timer.
- The failure: a long calculation blocks everything; an endless chain of microtasks does too.
- Follow-up: what prints first, a `setTimeout(0)` or a resolved promise? The promise.
- See [lesson 6](#6-the-event-loop-one-thread-two-queues).

**What does TypeScript guarantee at run time?**

- Nothing: the types are erased. It checks what the compiler can see.
- The holes: `any`, `as`, `!`, weak guards, changed narrowed values, arrays.
- So check data at the borders.
- Follow-up: then why use it? It catches mistakes before running, and makes changes safer.
- See [lesson 19](#19-unsound-types-where-the-compiler-is-wrong).

**`any`, `unknown` and `never`?**

- `any` turns checking off and spreads. `unknown` forces a check first. `never` means no value can be here, used for exhaustive checks.
- See lessons [13](#13-discriminated-unions-no-impossible-states) and [14](#14-any-unknown-and-trust-me).

**`Promise.all`, `allSettled`, and a `for` loop?**

- `all`: fails fast, others keep running. `allSettled`: every result. A loop with `await`: one after another, for order or to protect a service.
- See [lesson 7](#7-promises-and-await-results-for-later).

### Questions to practise

**1. What does this print?** *They test whether you know microtasks and tasks.*

```js
setTimeout(() => console.log('A'), 0);

Promise.resolve().then(() => {
  console.log('B');
  setTimeout(() => console.log('C'), 0);
  Promise.resolve().then(() => console.log('D'));
});

console.log('E');
```

- Answer first. It prints `E`, `B`, `D`, `A`, `C`.
- Current code first (`E`). Then all microtasks: `B`, and `D`, which was added while they ran. Then the timers in the order they were set: `A`, then `C`.
- See [lesson 6](#6-the-event-loop-one-thread-two-queues).

**2. Why did `this` become `undefined`?** *They want the rule, and not "use an arrow".*

- `this` depends on how the function is called. Passed as a value, it is called alone.
- Follow-up: three cures? `bind`, an arrow, a class field arrow. The last one makes a function per object.
- See [lesson 4](#4-this-which-object-does-a-function-use).

**3. `interface` or `type`?** *They look for the real differences and a calm choice.*

- Unions only with `type`. `interface` merges and reports conflicts at the declaration.
- See [lesson 10](#interface-or-type).

**4. How do you model the states of a page?** *They look for impossible states.*

- A discriminated union with a `never` check.
- Follow-up: what about a new state? The `never` check points at every switch that forgot it. Without the check, you only hear of it where the function must return a value.
- See [lesson 13](#13-discriminated-unions-no-impossible-states).

**5. Design a safe update function for a user.** *They want you to see the border.*

- A schema that keeps only the allowed fields and checks their values, with the type taken from the schema.
- `Pick` alone removes nothing at run time, and `Partial` checks no value.
- Follow-up: the client sends `role: "admin"`. What happens? The schema drops or rejects it. A type wouldn't.
- See [lessons 16](#16-utility-and-mapped-types-types-from-types) and [18](#18-validation-check-data-from-outside).

**6. When is a type parameter useless?** *They look for the idea behind generics.*

- When it appears in one place only, such as the return type. It should connect an input to an output.
- Follow-up: type a paginated answer. `Page<T>` with `items: T[]`.
- See [lesson 15](#15-generics-one-function-for-many-types).

**7. You checked for `null`. How can it still be `null`?** *They test narrowing and its limits.*

- A function changed the object after the check. Copy the value into a `const` first.
- Follow-up: what do `typeof` and truthiness miss? `typeof null` is `'object'`; `if (x)` drops `0` and `''`.
- See [lesson 12](#12-narrowing-from-many-possible-types-to-one).

**8. What does structural typing mean for security?** *They want you to connect types and run time.*

- A value fits if its shape fits, and it keeps its extra properties. So a database row typed as a public user still carries its secret fields.
- Follow-up: how do you stop that? Build a new object, or use a schema that drops unknown keys.
- See [lesson 10](#10-structural-typing-shapes-not-names).

**9. What does a JSON round trip lose?** *They test prototypes.*

- Methods and other functions, because JSON carries only data, and the class itself. Also `undefined` properties, and a `Date` becomes a text.
- Follow-up: how do you get them back? Create the class from the data, or use plain functions.
- See [lesson 5](#5-prototypes-and-classes-where-methods-live).

### Scenarios

**1. The flaky total.** *Senior.* Totals are wrong for some orders, only in production.

- Suspect data as text from one source. Confirm with `typeof` at the border. Fix with validation; add a test with a text value.
- Follow-up: where else? Every other border: queue, file, cache.

**2. A slow migration.** *Staff.* 200,000 lines of JavaScript must become TypeScript. What do you propose?

- Start with `allowJs`, new code in TypeScript, types at the borders first. Turn strictness on step by step, fail only on new errors ([lesson 17](#making-an-old-project-strict)).
- Don't stop features to convert everything. Name how you measure progress.
- Follow-up: which module first? The one that changes often and has many callers.

**3. Two teams, one contract.** *Architect.* A frontend and three services share data shapes. Releases are independent.

- A described contract, such as OpenAPI, with generated types on each side. Compatibility rules: only add, then remove later. A test in the pipeline that checks the old clients against the new server.
- Say what types can't do: they don't protect against an old server or a cache.

### From your own work

- Tell of a bug that a type would have caught, and one that it didn't.
- Tell of a time when strictness slowed you down. Was it worth it?
- Tell of a memory or timing problem in JavaScript, and how you found it.

## 24. Answers

Each answer first gives the result, and then the reason.

### Answers to lesson 1

1. Yes for the first: it changes a property of the shared object. No for the second: it only points the local parameter at a new object.

### Answers to lesson 2

2. `'51'`, because `+` with a string joins text. Convert where the data enters: reject an empty text first, because `Number('')` is `0`, then use `Number(value)` and reject what isn't a whole number.

### Answers to lesson 3

3. The new user. The handler captured the variable, and not the value it had when the handler was added.

### Answers to lesson 4

4. The field version works, because the arrow keeps the object's `this`. The method version loses it. The price is one new function per object, and it isn't on the prototype, so a subclass can't call it with `super`.

### Answers to lesson 5

5. `TypeError: product.label is not a function`. JSON gives a plain object. Either create a real `Product` from the data, or use a plain function `label(product)`.

### Answers to lesson 6

6. They all wait. `readFileSync` and parsing run on the only thread. Use the asynchronous read, and for heavy parsing a stream or a worker.

### Answers to lesson 7

7. After 50 ms. The stock call goes on for 2 s, and its result is ignored. To stop it, you need an `AbortController`.
8. All saves start at once. The database or the API runs out of connections or limits the calls, one failure rejects the whole line while the other saves go on, and you don't know which ones worked. Send them in groups, and use `allSettled`.

### Answers to lesson 8

9. Two requests interleave at the `await`. The second one overwrites `currentUser`, and the first request continues as the wrong user. Pass the user along, or use `AsyncLocalStorage`.

### Answers to lesson 9

10. Node only removes the types and never checks them. The build runs the compiler, which finds a type error that the tests never noticed.

### Answers to lesson 10

11. It compiles, because the row has a property `id` of type string. Later, the whole row may be logged or returned, with fields nobody expected.

### Answers to lesson 11

12. Nothing, and the value is `undefined`. A `Record` accepts any key, and reading gives the value type. `noUncheckedIndexedAccess` or `satisfies` would help.

### Answers to lesson 12

13. Zero. `!0` is true. Use `if (quantity === undefined) return;`.

### Answers to lesson 13

14. To read the value, the caller must check `ok`. A caller who ignores the whole result gets no error. With a thrown error, the signature says nothing. It's worse when every level must pass the error up by hand, and for errors that nobody can handle, such as a programming mistake.

### Answers to lesson 14

15. Nothing. `any` fits every type, so the annotation is only a claim.

### Answers to lesson 15

16. An empty array gives `undefined`. The type should be `T | undefined`. With `noUncheckedIndexedAccess`, the compiler would say so.

### Answers to lesson 16

17. None of them. The type allows `id` and any number for `price`. A server must validate, and allow only the fields that may change.

### Answers to lesson 17

18. `find` is typed as `User | undefined`. Indexed access is typed as `User`, unless `noUncheckedIndexedAccess` is on.

### Answers to lesson 18

19. The types describe the new server. A browser with the old page, a cached answer, or an instance that isn't updated yet may send or expect the old shape.

### Answers to lesson 19

20. Any two of: `any` from `JSON.parse`, a type assertion, `!`, a weak guard, an index into an empty list, a widened array, or `null` set by a function after a check.

### Answers to lesson 20

21. `types` is empty by default since 6.0. Add `"types": ["node"]` to `tsconfig.json`, and install `@types/node`.

## 25. Brush up

Everything on a few pages. Each point leads to its lesson.

### JavaScript

- **Values:** primitives are copied, objects are shared by reference. `const` protects the name, not the content. Spread copies one level only. ([Lesson 1](#1-values-and-references-two-names-one-object))
- **Equality:** `===` compares without **coercion**, the automatic conversion. `||` replaces every falsy value (`0`, `''` too), `??` only `null` and `undefined`. ([Lesson 2](#2-equality-and-coercion-equal-or-not))
- **Closure:** a function together with the variables around it, which it can use later. `var` has one variable per function, `let` one per loop round. What a closure uses stays in memory. ([Lesson 3](#3-closures-functions-remember))
- **Hoisting:** `var` is `undefined` before its line, function declarations are ready, `let` and `const` can't be touched yet (temporal dead zone). ([Lesson 3](#hoisting))
- **`this`:** decided by how the function is called. Passed alone, it's lost. Cure: `bind`, or an arrow, which takes `this` from where it's written. ([Lesson 4](#4-this-which-object-does-a-function-use))
- **Prototype chain:** a missing property is looked up in the object's prototype, then further up. Methods of a class live there. JSON gives plain objects without them. ([Lesson 5](#5-prototypes-and-classes-where-methods-live))
- **Event loop:** the current code, then all microtasks (promises, after `await`), then one task (timer, click). Long code blocks everything. ([Lesson 6](#6-the-event-loop-one-thread-two-queues))
- **Promises:** `await` pauses the function, not the thread. `all` fails at once and doesn't cancel; `allSettled` waits for all; `race` takes the first to settle, `any` the first to succeed. `forEach` ignores promises. By default, an unhandled rejection ends a Node process. ([Lesson 7](#7-promises-and-await-results-for-later))
- **`fetch`:** doesn't throw for 500, so check `ok`. Set a time limit. A timeout means "unknown". ([Lesson 7](#calling-an-api))
- **Modules:** run once. Imports are live and read-only. ([Lesson 8](#8-modules-share-code-between-files))

### TypeScript

- **Types are erased.** Node strips them and checks nothing; `tsc` checks. ([Lesson 9](#9-what-typescript-is-types-gone-at-run-time))
- **Structural typing:** the shape counts, not the name. Extra properties stay at run time. A fresh object literal is checked for excess properties. A brand keeps two equal shapes apart. ([Lesson 10](#10-structural-typing-shapes-not-names))
- **`interface` or `type`:** only `type` makes unions; two interfaces with one name merge. ([Lesson 10](#interface-or-type))
- **Inference:** a `const` primitive keeps a literal type; `let` and object properties widen. `satisfies` checks, and keeps the inferred type. ([Lesson 11](#11-type-inference-what-the-compiler-works-out))
- **Narrowing:** `typeof`, `in`, `instanceof` and comparisons make the type smaller. A function that changes the object can make it wrong. ([Lesson 12](#12-narrowing-from-many-possible-types-to-one))
- **Discriminated union:** cases told apart by a property such as `kind`. **`never`** is the type with no value: assigning to it in `default` finds forgotten cases. ([Lesson 13](#13-discriminated-unions-no-impossible-states))
- **`any`** turns checks off. **`unknown`** forces a check. **`as`** and **`!`** are claims that nobody checks. So is a type guard's answer. ([Lessons 14](#14-any-unknown-and-trust-me) and [18](#experiment-13-a-guard-that-lies))
- **Generics:** a type parameter should connect two places, such as input and result. In the return type alone, it's a cast. ([Lesson 15](#15-generics-one-function-for-many-types))
- **Utility types:** `Partial` all optional, `Pick` some properties, `Omit` all but some, `Record` keys to values. `Readonly` is shallow; `Omit` accepts wrong keys and merges union cases. ([Lesson 16](#16-utility-and-mapped-types-types-from-types))
- **Strictness:** `strict` (default since 6.0) refuses hidden `any` and makes you handle `null`. `noUncheckedIndexedAccess` isn't part of it. ([Lesson 17](#17-strict-mode-how-strict-should-you-be))
- **Borders:** check outside data with a schema, and take the type from it. ([Lesson 18](#18-validation-check-data-from-outside))

### Easy to mix up

| This | Is not this |
| --- | --- |
| Type check by `tsc` | Running with Node, which only strips types ([lesson 9](#node-runs-it-the-compiler-rejects-it)) |
| `value as T` | A check ([lesson 14](#telling-the-compiler-what-you-believe)) |
| `Readonly<T>` | A freeze: it is shallow, and only checked ([lesson 16](#16-utility-and-mapped-types-types-from-types)) |
| A failed `Promise.all` | Stopped work ([lesson 7](#when-one-of-them-fails)) |
| `discount \|\| 10` (replaces `0`) | `discount ?? 10` (keeps `0`) ([experiment 1](#experiment-1-the-discount-of-zero)) |
| Method form in an interface | Property with a function type, checked strictly ([lesson 19](#method-or-property)) |

### What happens if ...

- **... a server sends a text where you typed a number?** Nothing complains until the result is wrong. ([Lesson 18](#18-validation-check-data-from-outside))
- **... an `async` function inside `try` isn't awaited?** The `catch` doesn't run, and Node may stop. ([Experiment 8](#experiment-8-the-forgotten-await))
- **... a calculation takes a second?** Every timer and request waits. ([Experiment 5](#experiment-5-one-long-calculation))
- **... a method is passed to a timer?** `this` is lost. You get wrong output or a `TypeError`. ([Experiment 3](#experiment-3-the-timer-that-forgets-the-shop))
- **... the server adds a new status?** An old client needs a fallback; its `never` check can't help at run time. ([Chapter 22](#sharing-types-between-frontend-and-backend))

### Decisions

**Borders:** validate data you don't control. **Strictness:** on in new projects, step by step in old ones. **Contracts:** add only optional fields, remove later, and handle unknown values. **Enums:** prefer unions of literals. ([Chapter 22](#22-decisions-about-design))

## 26. Sources

- [MDN: structuredClone](https://developer.mozilla.org/en-US/docs/Web/API/Window/structuredClone), [equality](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Equality_comparisons_and_sameness), [closures](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Closures), [let](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/let), [this](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/this), [prototypes](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Inheritance_and_the_prototype_chain)
- [MDN: microtasks](https://developer.mozilla.org/en-US/docs/Web/API/HTML_DOM_API/Microtask_guide), [Promise.all](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise/all), [AbortController](https://developer.mozilla.org/en-US/docs/Web/API/AbortController), [modules](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Modules)
- [Node.js: event loop](https://nodejs.org/en/learn/asynchronous-work/event-loop-timers-and-nexttick), [type stripping](https://nodejs.org/api/typescript.html#type-stripping), [unhandled rejections](https://nodejs.org/api/cli.html#--unhandled-rejectionsmode)
- TypeScript handbook: [everyday types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html), [type compatibility](https://www.typescriptlang.org/docs/handbook/type-compatibility.html), [narrowing](https://www.typescriptlang.org/docs/handbook/2/narrowing.html), [generics](https://www.typescriptlang.org/docs/handbook/2/generics.html), [utility types](https://www.typescriptlang.org/docs/handbook/utility-types.html), [strictFunctionTypes](https://www.typescriptlang.org/tsconfig/strictFunctionTypes.html), [noUncheckedIndexedAccess](https://www.typescriptlang.org/tsconfig/noUncheckedIndexedAccess.html)
- Release posts: [6.0](https://devblogs.microsoft.com/typescript/announcing-typescript-6-0/), [7.0](https://devblogs.microsoft.com/typescript/announcing-typescript-7-0/); [Zod](https://zod.dev/); [Angular version table](https://angular.dev/reference/versions)

**How the examples were run.** Each program is a file on its own, run with Node.js 24.19 on Windows. TypeScript files were run by Node's type stripping. The compiler was TypeScript 7.1.2 with `--target es2025 --module nodenext --types node --moduleDetection force`; its other settings are the defaults, except where an option is named. For the files that show errors, the lines start with `line N:` instead of the file name and column. When a program crashed, the echoed code and the stack are left out. Experiments with times ran alone, and the numbers are rounded to 100 ms. The schema example uses Zod 4.6.

**What wasn't run.** Browser behaviour, including the window as `this` in a timer and the console message for unhandled rejections, comes from documentation. So do the statements about other tools and about TypeScript 7's speed.

**What is opinion.** The chapter on decisions, the interview priorities and everything marked as a recommendation. This guide was written with the help of Claude, an AI assistant.
