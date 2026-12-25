# Angular fundamentals

*Small lessons, one idea at a time: understand it, use it in real code, and explain it*

Last updated: 24 December 2026

This guide teaches the parts of Angular that every application uses: components, templates, dependency injection, routing, guards, HTTP, forms and tests. It starts with one button, and ends with decisions for a whole application. The example is a small online shop. You should be able to read simple TypeScript and HTML. If you last used Angular some years ago, [lesson 18](#18-older-angular-code-you-will-still-meet) shows what replaced what.

It describes Angular 22 (22.3, December 2026). RxJS and the inside of change detection are big topics of their own. This guide explains only as much of them as you need here.

**How sure is a statement?** A line that starts with *Source* leads to Angular's documentation. Printed output comes from real runs in a browser. **Recommendation** means engineering judgment, and good developers may disagree.

Before a result, you are asked to predict it. Take a moment to do it.

Coming back before an interview? Go to [Brush up](#23-brush-up). It takes about 15 minutes.

<!-- toc -->

- [1. Components: build the first one](#1-components-build-the-first-one)
- [2. Templates: show data and react to clicks](#2-templates-show-data-and-react-to-clicks)
- [3. Lists: @for and track](#3-lists-for-and-track)
  - [Experiment 1: the note that moves](#experiment-1-the-note-that-moves)
- [4. Pipes and directives: format and change](#4-pipes-and-directives-format-and-change)
- [5. Inputs and outputs: connect components](#5-inputs-and-outputs-connect-components)
- [6. Change detection: when does the page change?](#6-change-detection-when-does-the-page-change)
  - [Experiment 2: the lock that is half there](#experiment-2-the-lock-that-is-half-there)
- [7. Lifecycle: from the first moment to the last](#7-lifecycle-from-the-first-moment-to-the-last)
  - [Experiment 3: a title that stays behind](#experiment-3-a-title-that-stays-behind)
- [8. Services: share data between components](#8-services-share-data-between-components)
- [9. Dependency injection: which object do I get?](#9-dependency-injection-which-object-do-i-get)
  - [Experiment 4: the empty checkout](#experiment-4-the-empty-checkout)
- [10. Routing: an address for each page](#10-routing-an-address-for-each-page)
  - [Experiment 5: the second product](#experiment-5-the-second-product)
- [11. Guards: who may open a page?](#11-guards-who-may-open-a-page)
- [12. Lazy loading: fetch code when it's needed](#12-lazy-loading-fetch-code-when-its-needed)
  - [Experiment 6: a "no", and still a download](#experiment-6-a-no-and-still-a-download)
- [13. HttpClient: talk to the server](#13-httpclient-talk-to-the-server)
  - [Experiment 7: the order that was never sent](#experiment-7-the-order-that-was-never-sent)
- [14. Race conditions: answers that come too late](#14-race-conditions-answers-that-come-too-late)
  - [Experiment 8: the wrong product](#experiment-8-the-wrong-product)
- [15. Interceptors: one place for all requests](#15-interceptors-one-place-for-all-requests)
- [16. Forms: read and check what people type](#16-forms-read-and-check-what-people-type)
  - [Experiment 9: the missing country](#experiment-9-the-missing-country)
- [17. Testing: prove that a component works](#17-testing-prove-that-a-component-works)
- [18. Older Angular: code you will still meet](#18-older-angular-code-you-will-still-meet)
- [19. Problems from production](#19-problems-from-production)
  - [Problem 1: works by click, 404 by reload](#problem-1-works-by-click-404-by-reload)
  - [Problem 2: after the release, a link is dead](#problem-2-after-the-release-a-link-is-dead)
  - [Problem 3: the token goes to a stranger](#problem-3-the-token-goes-to-a-stranger)
  - [Problem 4: every order arrives twice](#problem-4-every-order-arrives-twice)
  - [Problem 5: the page that loads forever](#problem-5-the-page-that-loads-forever)
  - [From the sign to the cause](#from-the-sign-to-the-cause)
- [20. Decisions about design](#20-decisions-about-design)
- [21. Preparing for the interview](#21-preparing-for-the-interview)
  - [What separates the levels](#what-separates-the-levels)
  - [Say it in one minute](#say-it-in-one-minute)
  - [Questions to practise](#questions-to-practise)
  - [Scenarios](#scenarios)
- [22. Answers](#22-answers)
- [23. Brush up](#23-brush-up)
  - [Easy to mix up](#easy-to-mix-up)
  - [What happens if ...](#what-happens-if-)
- [24. Sources](#24-sources)

<!-- /toc -->

## 1. Components: build the first one

A shop page shows how many things are in the cart. A click on a button adds one.

### The problem

In plain JavaScript, we change the number, and then we must also find the right element and change its text. If the number appears in three places, we change three texts. Sooner or later, somebody forgets one, and the page shows two different numbers.

### The solution

Say once what the page looks like for a given number. Let the framework do the changing:

```ts
import { Component, signal } from '@angular/core';
import { bootstrapApplication } from '@angular/platform-browser';

@Component({
  selector: 'app-root',
  template: `
    <p>In the cart: {{ count() }}</p>
    <button (click)="add()">Add a helmet</button>
  `,
})
class App {
  readonly count = signal(0);

  add() {
    this.count.update((n) => n + 1);
  }
}

bootstrapApplication(App);
```

```text
page: In the cart: 0
> click Add a helmet
page: In the cart: 1
```

There is no line that writes into the page. We only change `count`.

### What happens

1. `bootstrapApplication(App)` starts Angular. It looks for the element `<app-root>` in `index.html` and creates an `App` there.
2. `signal(0)` makes a box with a value inside. `count()` reads the value.
3. The template reads `count()`, so Angular remembers: this template depends on this box.
4. A click calls `add()`. `update` puts a new value into the box.
5. The box tells Angular that it changed. A moment later, Angular updates the text.

Think of a **spreadsheet**. A signal is a cell with a number. The template is a cell with a formula. You change the number, and never touch the result.

### The definition

**A component is a class with a template. The class holds the state and the behaviour. The template describes the page for that state.** The `selector` is the name of its HTML element.

The templates aren't read by the browser. Angular's compiler turns them into JavaScript when you build, and it checks them at the same time. We'll use that in the next lesson.

### Check your understanding

**Check yourself 1.** Somebody opens the browser's developer tools and changes the text on the page to "In the cart: 50". What is `count()` now, and what does the page show after the next click?

[Answer](#answers-to-lesson-1)

## 2. Templates: show data and react to clicks

A template is HTML with a few additions. Each one says in which direction the data goes:

| You write | Meaning | Direction |
| --- | --- | --- |
| `{{ name() }}` | Show a value as text | Class to page |
| `[disabled]="busy()"` | Set a property of the element | Class to page |
| `(click)="add()"` | Run code when something happens | Page to class |
| `[(ngModel)]="search"` | Both at once: show it, and write changes back | Both |

`[ ]` goes in, `( )` comes out. The last one needs `FormsModule`.

Conditions and lists are blocks that start with `@`:

```html
@if (items().length > 0) {
  <p>{{ items().length }} things in your cart</p>
} @else {
  <p>Your cart is empty.</p>
}
```

`@if` really creates and removes elements. A component inside it is destroyed when the condition becomes false. Hiding something with CSS keeps it alive.

*Source: [control flow](https://angular.dev/guide/templates/control-flow).*

### The compiler reads the template

What if you misspell a name, or give a number where a text is needed? Here `ProductCard` has one input, `name`, a required text:

```html
<app-product-card />
<app-product-card [name]="5" />
<app-product-card name="Lock" [price]="20" />
<app-badge />
{{ totl() }}
```

All five lines are wrong, and the build stops at each of them:

```text
NG8008: Required input 'name' from component ProductCard must be specified.
TS2322: Type 'number' is not assignable to type 'string'.
NG8002: Can't bind to 'price' since it isn't a known property of 'app-product-card'.
NG8001: 'app-badge' is not a known element
TS2551: Property 'totl' does not exist on type 'App'. Did you mean 'total'?
```

The fourth one, `NG8001`, is the one you'll see most. A component can use only what stands in its own `imports`. If you forget it there, Angular doesn't know the element. Such a component, which names itself what it needs, is called **standalone**. It's the normal case today.

### What about HTML from a user?

A customer writes a review with HTML in it. Is that dangerous?

```ts
@Component({
  selector: 'app-root',
  template: `
    <p id="text">{{ review }}</p>
    <p id="html" [innerHTML]="review"></p>
  `,
})
class App {
  review = '<b>Great!</b><img src="x" onerror="alert(1)">';
}
```

```text
warn: WARNING: sanitizing HTML stripped some content, see
  https://angular.dev/best-practices/security#preventing-cross-site-scripting-xss
page: <b>Great!</b><img src="x" onerror="alert(1)">
page: Great!
html: <b>Great!</b><img src="x">
```

With `{{ }}`, the text stays text. The page shows the angle brackets, and nothing runs. With `[innerHTML]`, Angular **sanitizes** the HTML: it keeps `<b>` and removes `onerror`. So both ways are safe by default against **cross-site scripting (XSS)**, where a stranger's code runs in your page.

You lose this protection if you call a method that starts with `bypassSecurityTrust`, or write into an element yourself with `nativeElement.innerHTML`. Search for both in every code review.

*Source: [Angular's security guide](https://angular.dev/best-practices/security).*

### Check your understanding

**Check yourself 2.** A component shows a video player inside `@if (open())`. A colleague replaces this with `[hidden]="!open()"`. The page looks the same. What changes for the player when `open` becomes false?

[Answer](#answers-to-lesson-2)

## 3. Lists: `@for` and `track`

```html
@for (item of items(); track item.id) {
  <p>{{ item.name }}</p>
} @empty {
  <p>Your cart is empty.</p>
}
```

`track` isn't optional. Without it, the template doesn't compile. Why does Angular insist?

When the list changes, Angular doesn't want to build all rows again. It wants to keep the old ones and change only the differences. For that it must know which row belongs to which item. `track` is the answer to one question: **"How do I recognise the same item again?"**

### Experiment 1: the note that moves

**Objective.** See what a wrong `track` does.

The cart has three rows, and each has a field for a note. We show the same list twice: once with `track $index`, the position, and once with `track item.id`.

```ts
@Component({
  selector: 'app-root',
  template: `
    @for (item of items(); track $index) {
      <p class="a">{{ item.name }} <input placeholder="Note" /></p>
    }
    @for (item of items(); track item.id) {
      <p class="b">{{ item.name }} <input placeholder="Note" /></p>
    }
    <button (click)="removeFirst()">Remove the first</button>
  `,
})
class App {
  readonly items = signal([
    { id: 1, name: 'Helmet' },
    { id: 2, name: 'Lock' },
    { id: 3, name: 'Bell' },
  ]);

  removeFirst() {
    this.items.update((list) => list.slice(1));
  }
}
```

We type "as a gift" beside the lock, in both lists. Then we remove the helmet.

**Predict.** Where is the note afterwards, in each list?

**Observe.** In the brackets is the text in the field:

```text
track $index
  Helmet  []
  Lock    [as a gift]
  Bell    []
track item.id
  Helmet  []
  Lock    [as a gift]
  Bell    []
> click Remove the first
--- after Remove the first
track $index
  Lock    []
  Bell    [as a gift]
track item.id
  Lock    [as a gift]
  Bell    []
```

**Explain.** With `$index`, we told Angular: "Position 1 is always the same thing." After the click, there are only two positions, so Angular removes the **last** row and changes the names in the others. The note belongs to the row, and the row stayed at its position. Now the bell is a gift.

With `item.id`, Angular knows that the helmet is gone. It removes that row. The others keep their fields.

**Apply.** Track by an ID from your data. `$index` is fine only for a list that never changes. This isn't about speed alone: a wrong `track` can give one customer's text to another row.

*Source: [why `track` is important](https://angular.dev/guide/templates/control-flow#why-is-track-in-for-blocks-important).*

### Check your understanding

**Check yourself 3.** Every ten seconds, the server sends the complete list again, as new objects with the same IDs. A colleague writes `track item`. What happens to the rows and to the notes?

[Answer](#answers-to-lesson-3)

## 4. Pipes and directives: format and change

Two small tools keep components simple.

- A **pipe** changes how a value is shown: `{{ price | currency: 'EUR' }}`.
- A **directive** adds behaviour to an element that already exists. It's a component without a template.

```ts
@Pipe({ name: 'stock' })
class StockPipe implements PipeTransform {
  transform(count: number) {
    return count > 0 ? `${count} left` : 'Sold out';
  }
}

@Directive({
  selector: '[appSale]',
  host: { '[class.sale]': 'appSale()' },
})
class Sale {
  readonly appSale = input.required<boolean>();
}
```

With `<p [appSale]="true">{{ 0 | stock }}</p>`, the page shows "Sold out", and the element gets the class `sale`.

A pipe is **pure** by default. Angular calls it again only when it gets a new value. For a list, that means a new list: if you `push` into the old one, the pipe isn't asked again. Lesson 6 shows this trap in more detail.

*Source: [pipes](https://angular.dev/guide/templates/pipes), [directives](https://angular.dev/guide/directives).*

### Check your understanding

**Check yourself 4.** You need the same red frame and the same tooltip on buttons, links and images. Component, pipe or directive?

[Answer](#answers-to-lesson-4)

## 5. Inputs and outputs: connect components

The product card has a button "Buy". The cart lives in the page around it. How does the card tell the page?

### The problem

The card could change the cart directly. Then it works only in this page. In the list of favourites, "Buy" should perhaps ask for a size first.

### The solution

The card says **what happened**. The page decides **what to do**:

```ts
@Component({
  selector: 'app-product-card',
  template: `
    <h2>{{ name() }}</h2>
    <button (click)="bought.emit(name())">Buy</button>
  `,
})
class ProductCard {
  readonly name = input.required<string>();     // comes in
  readonly bought = output<string>();           // goes out
}

@Component({
  selector: 'app-root',
  imports: [ProductCard],
  template: `
    <app-product-card name="Helmet" (bought)="add($event)" />
    <app-product-card name="Lock" (bought)="add($event)" />
    <p>Cart: {{ cart().join(', ') }}</p>
  `,
})
class App {
  readonly cart = signal<string[]>([]);

  add(name: string) {
    this.cart.update((list) => [...list, name]);
  }
}
```

After a click on both buttons:

```text
page: Helmet
page: Lock
page: Cart: Helmet, Lock
```

### What happens

- `input` is data from the parent. For the card, it's read-only.
- `output` is an event to the parent. `$event` is the value that was sent.

**Data goes down, events go up.** So there's one owner for each piece of state, and you know where to look when it's wrong.

With `input.required`, the compiler stops you if you forget the value. We saw that as `NG8008` in lesson 2.

### When both must write

For a small control, such as a number with a plus button, input and output always come as a pair. `model` is the short form:

```ts
@Component({
  selector: 'app-stepper',
  template: `<button (click)="count.set(count() + 1)">More</button>`,
})
class Stepper {
  readonly count = model(1);
}
```

The parent writes `<app-stepper [(count)]="helmets" />`, and `helmets` is a signal. The stepper writes, and the parent has the new number at once. Use it for controls. For business data, an event with a clear name says more.

### Giving a piece of page

Sometimes the parent wants to pass not a value, but HTML: `<app-panel><p>On its way.</p></app-panel>`. The panel marks the place for it with `<ng-content />` in its own template. This is **content projection**.

### Check your understanding

**Check yourself 5.** The page shows a list, and each row has a card, and each card has a "Buy" button inside a price box. The event must go up three levels. Each level only passes it on. What would you do instead?

[Answer](#answers-to-lesson-5)

## 6. Change detection: when does the page change?

In the spreadsheet, the result changes because the cell says: "I have a new value." What if we change something and nobody says it?

### Experiment 2: the lock that is half there

**Objective.** See what happens when we change a list from the inside.

`Badge` is a small component. It gets the list as an input and shows its length.

```ts
@Component({
  selector: 'app-root',
  imports: [Badge],
  template: `
    <p>Page: {{ items().length }}</p>
    <p>Computed: {{ count() }}</p>
    <app-badge [items]="items()" />
    <button (click)="push()">Push</button>
    <button (click)="replace()">Replace</button>
  `,
})
class App {
  readonly items = signal(['Helmet']);
  readonly count = computed(() => this.items().length);

  push() {
    this.items().push('Lock');                        // same array
  }

  replace() {
    this.items.update((list) => [...list, 'Bell']);   // new array
  }
}
```

`computed` is a cell with a formula. It calculates its value from other signals, and keeps it until one of them changes.

**Predict.** We click "Push". Three places show the number of items: the page, the computed value and the badge. Which of them show 2?

**Observe.**

```text
page: Page: 1
page: Computed: 1
page: Badge: 1
> click Push
page: Page: 2
page: Computed: 1
page: Badge: 1
> click Replace
page: Page: 3
page: Computed: 3
page: Badge: 3
```

**Explain.** After "Push", the page says 2, and the others still say 1.

- `push` changed the inside of the list. The signal still holds the same list, so it told nobody.
- `computed` had no reason to calculate again. It gave its old answer.
- The badge got the same list as before. So for Angular, its input didn't change, and it wasn't checked.
- And the page itself? A click handler in a template always tells Angular to check that component again. This checking is called **change detection**. It read the list, and by luck saw two items.

This last point makes the mistake dangerous. You test it, you see the right number in one place, and you release it.

**Apply.** Treat everything in a signal as unchangeable. Make a new list or object: `update((list) => [...list, item])`. "Replace" shows that all three agree again.

### A plain field is worse

A normal field without a signal can't say anything at all. The page shows both of these:

```ts
class App {
  field = 'sending';
  readonly status = signal('sending');

  constructor() {
    setTimeout(() => (this.field = 'sent'), 500);
    setTimeout(() => this.status.set('sent'), 1200);
  }
}
```

```text
page: Field: sending
page: Signal: sending
--- after the first timer
page: Field: sending
page: Signal: sending
--- after the second timer
page: Field: sent
page: Signal: sent
```

After the first timer, the field was already "sent", and the page didn't know. It showed the new text only when something else, here the signal, made Angular look at the component.

For years, this worked. A library named Zone.js watched every timer, click and answer from a server, and Angular then checked the page. Since version 21, new projects run without it (**zoneless**). Since version 22, components also use the strategy **OnPush** by default: Angular checks a component only when it has a reason.

The reasons are: a signal that its template reads has changed, an input has a new value, an event was handled in it or below it, or somebody called `markForCheck`, as the `async` pipe does.

*Source: [zoneless](https://angular.dev/guide/zoneless), [OnPush](https://angular.dev/best-practices/skipping-subtrees).*

<!-- pending cross-reference: change detection and signals, Angular -->

### Check your understanding

**Check yourself 6.** `total` is a `signal`, and the code sets it after each change of the cart. Six months later, the total is sometimes wrong. What is the likely reason, and what is the better design?

[Answer](#answers-to-lesson-6)

## 7. Lifecycle: from the first moment to the last

A component is created, gets its inputs, is shown, and one day is destroyed. When may your code run?

### Experiment 3: a title that stays behind

**Objective.** See which moments happen once.

```ts
@Component({
  selector: 'app-product',
  template: `
    <p>Set once: {{ title }}</p>
    <p>Computed: {{ label() }}</p>
  `,
})
class Product {
  readonly name = input.required<string>();
  readonly label = computed(() => `Buy: ${this.name()}`);
  title = '';

  constructor() {
    console.log('constructor');
  }

  ngOnInit() {
    this.title = `Buy: ${this.name()}`;
    console.log(`ngOnInit: ${this.name()}`);
  }

  ngOnDestroy() {
    console.log('ngOnDestroy');
  }
}
```

The parent passes the name from a signal, and shows the product inside `@if (open())`.

**Predict.** The page first shows a helmet. Then the parent changes the name to "Lock". `ngOnInit` sets `title`. What do the two lines show after the change?

**Observe.**

```text
console: constructor
console: ngOnInit: Helmet
page: Set once: Buy: Helmet
page: Computed: Buy: Helmet
> click Show the lock
page: Set once: Buy: Helmet
page: Computed: Buy: Lock
> click Close
console: ngOnDestroy
```

**Explain.**

1. **The constructor** runs first. The inputs aren't there yet.
2. **`ngOnInit`** runs once, when the inputs have their first values.
3. The parent changes the name. The component **stays the same object**, and only its input changes. So `ngOnInit` doesn't run again, and `title` is old. `label` is a `computed`, and it follows.
4. **`ngOnDestroy`** runs when `@if` removes the component.

**Apply.** Don't copy an input into a field. Calculate from it with `computed`.

### Too early

What if you read an input in the constructor? If it's required, the compiler stops you:

```text
error NG8118: `name` is a required `input` and does not have a value in this
  context.
```

But the compiler doesn't look into methods that the constructor calls. There, you get the error `NG0950` at run time.

### Who cleans up?

A component that starts something must stop it. Angular destroys the component, but it knows nothing about your timer:

```ts
@Component({ selector: 'app-tidy', template: `` })
class Tidy {
  constructor() {
    const timer = setInterval(() => console.log('tidy: where is it?'), 300);
    inject(DestroyRef).onDestroy(() => clearInterval(timer));
  }
}
```

We put it into a box beside a careless twin that has no last line. Then we close the box:

```text
console: careless: where is it?
console: tidy: where is it?
> click Close
console: careless: where is it?
console: careless: where is it?
```

The careless one goes on until the browser tab is closed. If a customer opens the box ten times, ten timers run.

`DestroyRef` puts the cleaning next to the starting. `ngOnDestroy` does the same job as a method. For a subscription to a stream, use `takeUntilDestroyed()`.

Two more hooks: `ngOnChanges` runs each time an input gets a new value. `afterNextRender` is the place to touch the real page, for example to draw a chart, because the elements exist then. You get hold of an element or a child component with `viewChild`. Before the first drawing, it's empty.

*Source: [component lifecycle](https://angular.dev/guide/components/lifecycle).*

### Check your understanding

**Check yourself 7.** A component loads its product in `ngOnInit`, with `this.id()`. The customer clicks on "next product", and the parent passes a new `id`. What does the page show?

[Answer](#answers-to-lesson-7)

## 8. Services: share data between components

The header shows the number of items in the cart, and the product page adds items. Neither is the parent of the other. Who owns the cart?

A class of its own. It isn't a component, because it has nothing to show:

```ts
import { computed, Service, signal } from '@angular/core';

@Service()
export class Cart {
  private readonly _items = signal<readonly string[]>([]);

  readonly items = this._items.asReadonly();              // others may look
  readonly count = computed(() => this._items().length);  // follows the items

  add(name: string) {
    this._items.update((list) => [...list, name]);
  }
}
```

Everybody who needs it asks for it. The header has the field `readonly cart = inject(Cart);`, and its template shows `{{ cart.count() }}`.

`inject(Cart)` doesn't mean `new Cart()`. It asks Angular's **injector**: "Give me the cart." The injector keeps the objects that it has made. The first time, it creates a cart. After that, everybody gets the same one.

This is **dependency injection**. The class says what it needs, and somebody else decides where it comes from.

`@Service()` is new in Angular 22. It's the short form of `@Injectable({ providedIn: 'root' })`, which you'll see in most existing code. Both mean: one object for the whole application. *Source: [services](https://angular.dev/guide/di/creating-and-using-services).*

`_items` is private, and `items` has no `set`. The word `readonly` before `string[]` also stops `cart.items().push(...)`. `asReadonly()` alone doesn't. So others change the cart only through `add`. So there's one place for the rules.

### Check your understanding

**Check yourself 8.** The customer fills the cart and then presses F5 to reload the page. What is in the cart, and why?

[Answer](#answers-to-lesson-8)

## 9. Dependency injection: which object do I get?

"One object for the whole application" has an exception, and it has surprised many teams.

### Experiment 4: the empty checkout

**Objective.** See how many carts exist.

Each `Cart` gets a number when it's created. The page and the header have `inject(Cart)`. The checkout has it, too, and one more line:

```ts
@Component({
  selector: 'app-checkout',
  providers: [Cart],                              // the suspicious line
  template: `
    <p>Checkout: Cart #{{ cart.id }}, items: {{ cart.items().length }}</p>
  `,
})
class Checkout {
  readonly cart = inject(Cart);
}
```

**Predict.** We add a helmet and click "Pay". What does the checkout show?

**Observe.**

```text
> click Add
> click Pay
page: Header: Cart #1, items: 1
page: Checkout: Cart #2, items: 0
> click Back
console: Cart #2 destroyed
```

**Explain.** There are two carts. The line `providers: [Cart]` in the checkout says: "Here, make a new one." There is no error and no warning. The customer only sees an empty checkout.

When the checkout closes, its cart is destroyed with it.

### How Angular searches

`Checkout` asks for a `Cart`. This is what happens:

1. Angular looks at the checkout itself: does it have a provider for `Cart`? If yes, that's the answer.
2. If not, it asks the parent component, then the parent's parent, up to `App`.
3. Then, for a component that a route shows, it asks the injector of this route, if it has `providers`.
4. Then it asks the **root** injector. `@Service()` lives here.
5. If nobody knows a `Cart`, there's an error: `NG0201`, no provider.

```mermaid
flowchart LR
    C["Checkout<br/>has Cart #35;2"] -.->|never asked| A
    H["Header<br/>has none"] --> A
    A["App<br/>has none"] --> Root["Root<br/>has Cart #35;1"]
```

*The search goes up and stops at the first answer. The header finds cart 1. The checkout never gets there.*

**The place of the provider decides how many objects exist and how long they live.**

| Provided in | How many | Lives until |
| --- | --- | --- |
| Root: `@Service()` | One for the application | The page is closed or reloaded |
| `providers` of a route | One for this route and its children | The application ends, if you don't enable automatic cleanup |
| `providers` of a component | One for **each** instance of the component | That instance is destroyed |

A provider in a component isn't always a mistake. A form with several steps can keep its draft in a service of its own. Open two of them, and each has its own draft.

*Source: [hierarchical injectors](https://angular.dev/guide/di/hierarchical-dependency-injection), [route injectors](https://angular.dev/guide/routing/customizing-route-behavior#automatic-cleanup-of-unused-route-injectors).*

### Something else than a class

What about a text, such as the address of the API? It isn't a class, so we need a key for it: an **`InjectionToken`**. And how do we use other prices in winter, without changing the code that asks?

```ts
const API_URL = new InjectionToken<string>('API_URL');

bootstrapApplication(App, {
  providers: [
    { provide: API_URL, useValue: '/api' },
    { provide: Prices, useClass: WinterPrices },
  ],
});
```

Now `inject(API_URL)` gives the text, and `inject(Prices)` gives a `WinterPrices`. Read `{ provide: A, useClass: B }` as "whoever asks for A gets a B".

### Too late

`inject` works only while Angular is creating something: in a constructor, in a field, in a factory, or in a function that Angular calls for this purpose, such as a guard. This is the **injection context**. In a click handler, it's too late, and you get the error `NG0203`. So ask in a field, and use the field later.

### Check your understanding

**Check yourself 9.** A list has 20 rows. The row component has `providers: [RowState]`, and there's a small icon component inside each row that injects `RowState`. How many `RowState` objects are there, and which one does an icon get?

[Answer](#answers-to-lesson-9)


## 10. Routing: an address for each page

The shop has a list, a page for each product, and a checkout. A customer wants to send the link of a product to a friend.

### The solution

We connect addresses with components. Everything happens in the browser: Angular changes the address and swaps the component, and the server isn't asked for a new page.

```ts
@Component({
  selector: 'app-product-page',
  template: `
    <p>Snapshot: {{ first }}</p>
    <p>Input: {{ id() }}</p>
  `,
})
class ProductPage {
  readonly first = inject(ActivatedRoute).snapshot.paramMap.get('id');
  readonly id = input.required<string>();         // filled by the router

  constructor() {
    console.log('ProductPage created');
  }
}

const routes: Routes = [{ path: 'products/:id', component: ProductPage }];
```

The application adds `provideRouter(routes, withComponentInputBinding())` to its providers. Its template has links and a place for the page:

```html
<a routerLink="/products/1">Helmet</a>
<a routerLink="/products/2">Lock</a>
<router-outlet />
```

- `<router-outlet />` is the place where the page appears.
- `routerLink` changes the address without loading everything again. A normal `href` starts the whole application from zero, and the cart in memory is lost.
- `:id` is a part that can be anything. With `withComponentInputBinding()`, the router puts it into the input with the same name.

The router takes the **first** route that fits. So a route for "everything else", `path: '**'`, belongs at the end.

### Experiment 5: the second product

**Objective.** See what the router does when only the ID changes.

The page shows the ID in two ways: from a **snapshot**, read once at the start, and from the input.

**Predict.** We click "Helmet" and then "Lock". What do the two lines show?

**Observe.**

```text
> click Helmet
console: ProductPage created
page: Snapshot: 1
page: Input: 1
> click Lock
page: Snapshot: 1
page: Input: 2
```

**Explain.** "ProductPage created" appears only once. The route is still `products/:id`, so the router keeps the component and changes only the parameter. The snapshot was read when the component was created, and nobody reads it again. It's the same story as `ngOnInit` in [lesson 7](#7-lifecycle-from-the-first-moment-to-the-last).

**Apply.** If an address can change while the page stays open, use the input, or the stream `ActivatedRoute.paramMap`. A snapshot is right only for something that can't change on this page.

*Source: [reading route state](https://angular.dev/guide/routing/read-route-state).*

### Check your understanding

**Check yourself 10.** The routes are `products/:id` first and `products/new` second. What does the customer see at `/products/new`?

[Answer](#answers-to-lesson-10)

## 11. Guards: who may open a page?

Only signed-in customers may see their orders. A visitor should go to the login page, and afterwards come back to the orders.

### The solution

A **guard** is a function that the router asks before it opens a route:

```ts
const signedInGuard: CanActivateFn = (route, state) => {
  const session = inject(Session);
  const router = inject(Router);
  if (session.signedIn()) return true;
  return router.createUrlTree(['/login'], {
    queryParams: { returnUrl: state.url },
  });
};
```

The route names it: `{ path: 'orders', component: Orders, canActivate: [signedInGuard] }`.

It can answer `true` for yes, `false` for no, or with another address. Always prefer the address. With `false`, the customer clicks and nothing happens. After the login, the login page goes back with `router.navigateByUrl(returnUrl)`:

```text
> click Orders
url: /login?returnUrl=%2Forders
> click Sign in
url: /orders
page: Your orders
```

The guard was asked twice, once for each try. It doesn't remember its first answer.

**And after F5?** A reload empties the memory, so `signedIn` is false again, and a signed-in customer lands on the login page. A guard may also answer **later**, with a `Promise` or an `Observable`. So let it ask the server who this is, and the router waits for the answer.

If a route has several guards, all are started at once. They don't wait for each other. So a guard that checks the role can't rely on another one that loads the user. The first guard in the list that doesn't say yes decides. *Source: [route guards](https://angular.dev/guide/routing/route-guards#applying-guards-to-routes).*

### A guard protects nothing

This is the most important sentence about guards. The code runs in the customer's browser, and the customer can change it. They can also call your API directly, without Angular. A guard is for comfort: nobody lands on a page that can't work for them.

**The server must check every request.** The guard only saves the customer a detour.

### Other kinds

| Guard | Asks | Example |
| --- | --- | --- |
| `canActivate` | May this route be opened? | Signed in? |
| `canActivateChild` | May a child of this route be opened? | A whole admin area |
| `canDeactivate` | May this page be left? | "Your changes aren't saved. Leave?" |
| `canMatch` | Does this route exist for this user at all? | A new page for some customers |

With `canMatch`, a "no" means: go on and try the next route. So the same address can lead to two different pages.

<!-- pending cross-reference: authentication and authorization, .NET -->

### Check your understanding

**Check yourself 11.** A tester signs in as a normal customer. The admin guard sends them away from `/admin`. They report: "Access control works." What's missing in this test?

[Answer](#answers-to-lesson-11)

## 12. Lazy loading: fetch code when it's needed

Most visitors look at products and leave. Why should they download the checkout?

### The solution

Let the route say where the code is, and not what it is:

```ts
// before: the checkout is part of the first download
{ path: 'checkout', component: Checkout }

// after: it's downloaded when somebody goes there
{
  path: 'checkout',
  loadComponent: () => import('./checkout').then((m) => m.Checkout),
}
```

We built the same small shop both ways. With everything together, the first download has 253.10 kB. With `loadComponent`:

```text
Initial chunk files | Names         |  Raw size | Estimated transfer size
chunk-BDAY43ST.js   | -             | 128.80 kB |                38.19 kB
main-2HZ2IGAN.js    | main          |  84.41 kB |                21.54 kB
                    | Initial total | 213.21 kB |                59.73 kB
Lazy chunk files    | Names         |  Raw size | Estimated transfer size
chunk-C2AT67JB.js   | checkout      |  41.58 kB |                 9.37 kB
```

The first download is now 40 kB smaller, because the forms library is used only by the checkout and moved out with it. This is **lazy loading**.

There's a trap: one normal `import` of the checkout anywhere in the first part, and it's back in the first download. So look at this table after a build. The CLI can also stop the build at a size limit (`budgets` in `angular.json`).

`loadChildren` does the same for a file with many routes. For a heavy part **inside** a page, there's `@defer`.

**The price:** the wait moves to the first click. The router can load the files ahead, after the start (**preloading**). Then some customers download what they never use. Preloading doesn't ask the guards, so leave closed areas out of it.

*Source: [loading strategies](https://angular.dev/guide/routing/loading-strategies), [`@defer`](https://angular.dev/guide/templates/defer).*

### Experiment 6: a "no", and still a download

**Objective.** See whether a guard also stops the download.

`no` makes a guard that always refuses. `load` writes a line and then imports the file:

```ts
const routes: Routes = [
  {
    path: 'a',
    canActivate: [no('canActivate')],
    loadComponent: () => load('the page').then((m) => m.AdminPage),
  },
  {
    path: 'b',
    canActivate: [no('canActivate')],
    loadChildren: () => load('the routes').then((m) => m.adminRoutes),
  },
  {
    path: 'c',
    canMatch: [no('canMatch')],
    loadChildren: () => load('the routes').then((m) => m.adminRoutes),
  },
  { path: '**', children: [] },
];
```

**Predict.** We click A, B and C. In which cases is something downloaded, although the guard says no?

**Observe.**

```text
> click A
console: canActivate says no
> click B
console: loading the routes
console: canActivate says no
> click C
console: canMatch says no
```

**Explain.** To find the page for an address, the router must first know the routes. In case B, it must load them from another file **before** it can ask `canActivate`. In case A, the page is fetched only after a "yes". In case C, `canMatch` is asked before the file is needed.

**Apply.** Use `canMatch` if users without access shouldn't download an area. But the files are public, so never put a secret in your code.

### Check your understanding

**Check yourself 12.** You make the checkout lazy. The table shows that the first download is exactly as big as before. What do you look for?

[Answer](#answers-to-lesson-12)

## 13. HttpClient: talk to the server

`HttpClient` sends requests. It returns an **`Observable`**, a stream of values that will come. You need one fact about it today, and it's the one that everybody meets first.

### Experiment 7: the order that was never sent

**Objective.** See who starts a request.

```ts
@Component({
  selector: 'app-root',
  template: `
    <button (click)="none()">None</button>
    <button (click)="twice()">Twice</button>
  `,
})
class App {
  private readonly http = inject(HttpClient);

  none() {
    this.http.post('/api/orders', { product: 1 });
  }

  twice() {
    const order$ = this.http.post('/api/orders', { product: 1 });
    order$.subscribe();
    order$.subscribe();
  }
}
```

**Predict.** We click "None" and then "Twice". How many orders does the server get for each click?

**Observe.** These are the lines of the server:

```text
> click None
> click Twice
server: POST /api/orders
server: POST /api/orders
```

**Explain.** `http.post(...)` sends nothing. It only describes the request. `subscribe` sends it, and **every** `subscribe` sends it again. Such a stream is called **cold**.

That's different from `fetch` and from a C# `Task`, which are running when you get them.

**Apply.** If "Save" does nothing and there's no error, look for the missing `subscribe`. If the server gets everything twice, look for two.

*Source: [HttpClient observables](https://angular.dev/guide/http/making-requests#http-observables).*

### Reading data for a page

A page needs more than the data. It needs to know: is it still loading? Did it fail? Is the list empty? For reading, Angular has `httpResource`, stable since version 22. It knows all these states:

```ts
@Component({
  selector: 'app-root',
  template: `
    @if (products.isLoading()) {
      <p>Loading ...</p>
    } @else if (products.error()) {
      <p>That didn't work.</p>
      <button (click)="products.reload()">Try again</button>
    } @else {
      @for (product of products.value(); track product.id) {
        <p>{{ product.name }}</p>
      } @empty {
        <p>No products found.</p>
      }
    }
    <button (click)="search.set('zzz')">Search zzz</button>
    <button (click)="search.set('error')">Search error</button>
  `,
})
class App {
  readonly search = signal('');
  readonly products = httpResource<Product[]>(() => ({
    url: '/api/products',
    params: { search: this.search() },
  }));
}
```

```text
server: GET /api/products?search=
page: Loading ...
page: Helmet
page: Lock
> click Search zzz
server: GET /api/products?search=zzz
page: No products found.
> click Search error
server: GET /api/products?search=error
error: Failed to load resource: the server responded with a status of 500
  (Internal Server Error)
page: That didn't work.
```

Look at `url` and `params`: they read a signal. When `search` changes, the resource sends a new request by itself. It also starts by itself, without `subscribe`.

Use `httpResource` for reading only. For orders and changes, call `HttpClient`, because a new value in a signal must never send an order. One warning: `value()` throws an error if the request failed. Ask `error()` or `hasValue()` first. *Source: [httpResource](https://angular.dev/guide/http/http-resource).*

### The type is a promise, not a check

We ask with `http.get<Product>(...)`, where `price` is a `number`, and calculate `price + price`. But the server sends the price as a text, `"20"`. The page shows:

```text
page: Two cost 2020
```

`get<Product>` doesn't check anything. It only tells the compiler what **you** believe. At run time, the types are gone.

For your own API, generate the types from its description, for example from OpenAPI. For somebody else's API, check the answer when it arrives. `httpResource` has the option `parse` for this.

### When it fails

An error has a `status`. **0 means that there was no answer you can read**: no network, a timeout, or the browser refused it because of the server's CORS rules. 4xx and 5xx come from the server.

If you call `subscribe` yourself, also handle `error`. Otherwise "Loading ..." stays forever. We'll see this in [problem 5](#problem-5-the-page-that-loads-forever).

Repeat a failed `GET` if you like, because asking twice does no harm. Never repeat a `POST` blindly: maybe the order arrived, and only the answer got lost.

### Check your understanding

**Check yourself 13.** `save()` returns `this.http.put(...)`. The component calls `this.products.save(product);` and shows "Saved!". The customer reloads the page, and the change is gone. Name two mistakes.

[Answer](#answers-to-lesson-13)

## 14. Race conditions: answers that come too late

A customer clicks on the helmet, and right after that on the lock.

### Experiment 8: the wrong product

**Objective.** See which answer wins.

Our server needs 600 ms for the helmet, and only 100 ms for the lock.

```ts
class App {
  private readonly http = inject(HttpClient);
  readonly id = signal(0);
  readonly product = signal<Product | undefined>(undefined);

  show(id: number) {
    this.id.set(id);
    this.http
      .get<Product>(`/api/products/${id}`)
      .subscribe((product) => this.product.set(product));
  }
}
```

**Predict.** Which product does the page show after one second?

**Observe.**

```text
> click Helmet
server: GET /api/products/1
> click Lock
server: GET /api/products/2
page: Chosen: 2
page: Shown: Helmet
```

**Explain.** Two requests are on their way. The lock arrives first and is shown. Then the slow helmet arrives and overwrites it. The last **answer** wins, and not the last click. This is a **race condition**. It hides well, because on your computer all answers are fast and arrive in order.

Now the same with a resource:

```ts
class App {
  readonly id = signal(0);
  readonly product = httpResource<Product>(() =>
    this.id() > 0 ? `/api/products/${this.id()}` : undefined,
  );
}
```

```text
> click Helmet
server: GET /api/products/1
> click Lock
server: /api/products/1 was cancelled by the browser
server: GET /api/products/2
page: Chosen: 2
page: Shown: Lock
```

When the ID changes, the resource cancels the old request. So only the last click counts.

In code without resources, `switchMap` cancels in the same way:

```ts
class App {
  private readonly http = inject(HttpClient);
  readonly id = signal(0);

  readonly product = toSignal(
    toObservable(this.id).pipe(
      filter((id) => id > 0),
      switchMap((id) => this.http.get<Product>(`/api/products/${id}`)),
    ),
  );
}
```

There's one difference. If a request fails, this stream **ends**, and later clicks send nothing. So catch the error inside `switchMap`, on the request: `this.http.get(...).pipe(catchError(() => of(undefined)))`. The resource goes on by itself.

For an order, cancelling would be wrong. The request may already have reached the server, and you can't take it back this way.

**Apply.** Test it: open the developer tools, slow the network down, and click quickly.

<!-- pending cross-reference: RxJS in Angular, choosing an operator -->

### Check your understanding

**Check yourself 14.** A search field sends a request for every letter. A colleague adds a wait of 300 ms after the last letter (**debounce**). Is the race solved?

[Answer](#answers-to-lesson-14)

## 15. Interceptors: one place for all requests

Every request needs the customer's token. There are 80 calls in 20 services.

### The solution

An **interceptor** is a function that every request of `HttpClient` passes through. If you know middleware in ASP.NET Core, it's the same idea on the way out. The answer is a stream, and `pipe` adds steps to it, called **operators**. `catchError` is a step that runs when the request fails:

```ts
const authInterceptor: HttpInterceptorFn = (request, next) => {
  const session = inject(Session);
  if (!request.url.startsWith('/api/')) return next(request);   // not our API

  const signed = request.clone({
    setHeaders: { Authorization: `Bearer ${session.token()}` },
  });
  return next(signed).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) session.token.set('');          // signed out
      return throwError(() => error);                           // pass it on
    }),
  );
};
```

Add it once: `provideHttpClient(withInterceptors([authInterceptor]))`.

- A request can't be changed. `clone` makes a copy with the new header.
- `next` passes the request on. What it returns is the way back, so you can also see the answer.
- **The line with `startsWith` matters.** Without it, your customer's token goes to every other server that you call. [Problem 3](#problem-3-the-token-goes-to-a-stranger) shows it.
- `throwError` passes the error on. If you leave it out, the page thinks that all is well.

For an exception, a request can carry a note to the interceptor in its `HttpContext`, such as "no token here".

### In which order?

With `withInterceptors([first, second])`:

```text
> click Load
console: first: request
console: second: request
server: GET /api/products/2
console: second: response
console: first: response
```

The request goes through the list from first to last, and the answer comes back from last to first. So if you want to measure the time including everything, the measuring interceptor must be first.

### What belongs here, and what doesn't?

Good: the token, a correlation ID, logging, one reaction to 401. Bad: a red message for every error. The interceptor doesn't know whether the page can go on without this data. Let it handle what's the same for **all** calls, and let the page decide the rest.

*Source: [interceptors](https://angular.dev/guide/http/interceptors).*

### Check your understanding

**Check yourself 15.** On a 401, an interceptor gets a new token and then repeats the request. A page starts five requests at the same time, and the token has just expired. What happens?

[Answer](#answers-to-lesson-15)

## 16. Forms: read and check what people type

The checkout asks for an email address. We must check it, show a message at the right moment, and send it once.

### A reactive form

The form is an object in the class. The template only connects the fields to it:

```ts
@Component({
  selector: 'app-root',
  imports: [ReactiveFormsModule],
  template: `
    <form [formGroup]="form" (ngSubmit)="order()">
      <input formControlName="email" />
      @if (email.touched && email.hasError('required')) {
        <p>Please enter your email.</p>
      }
      @if (email.touched && email.hasError('email')) {
        <p>This isn't an email address.</p>
      }
      <input formControlName="country" />
      <button>Order</button>
    </form>
  `,
})
class App {
  private readonly http = inject(HttpClient);

  readonly form = inject(FormBuilder).nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    country: [{ value: 'Germany', disabled: true }],
  });
  readonly email = this.form.controls.email;

  order() {
    this.form.markAllAsTouched();
    if (this.form.invalid) return;

    console.log('value', JSON.stringify(this.form.value));
    console.log('getRawValue', JSON.stringify(this.form.getRawValue()));
    this.http.post('/api/slow-orders', this.form.getRawValue()).subscribe();
  }
}
```

Each field knows more than its value:

| State | Means |
| --- | --- |
| `valid` / `invalid` | The rules are kept, or not |
| `touched` | The customer was in the field and left it |
| `dirty` | The customer changed the value |

We show a message only when the field is `touched`. Nobody likes to read "Please enter your email" before they had a chance to type.

And we don't disable the button when the form is invalid. A grey button doesn't say what's wrong. Let the customer click. Then `markAllAsTouched` shows every message.

### Experiment 9: the missing country

**Objective.** See what really arrives at the server.

The country is fixed for now, so the field is disabled.

**Predict.** We click "Order" with an empty form. Then we type an address and click "Order" twice, quickly. What's in `value`? And how many orders does the server get?

**Observe.**

```text
> click Order
page: Please enter your email.
> click Order
console: value {"email":"anna@example.com"}
console: getRawValue {"email":"anna@example.com","country":"Germany"}
server: POST /api/slow-orders
> click Order
console: value {"email":"anna@example.com"}
console: getRawValue {"email":"anna@example.com","country":"Germany"}
server: POST /api/slow-orders
```

**Explain.** There are two surprises:

- **`value` has no country.** A disabled field isn't part of it. `getRawValue()` has everything.
- **Two orders.** The second click came before the first answer, and nothing stopped it.

**Apply.** Use `getRawValue()` if disabled fields count. Keep a signal `sending`, and ignore a click while it's true. And still the server must recognise a repeated order. A customer who sees no answer may reload the page and order again.

### A rule of your own

Two fields must match. That's a rule for the whole form: a function that returns `null` when all is well.

```ts
function sameEmail(group: AbstractControl): ValidationErrors | null {
  const { email, repeat } = group.value;
  return email === repeat ? null : { different: true };     // null: all is well
}
```

Add it to the group with `{ validators: sameEmail }`, and ask `form.hasError('different')` in the template. An error from the server, such as "already used", goes to its field with `email.setErrors({ taken: true })`. The next keystroke removes it.

### The value that the page doesn't see

A reactive form isn't a signal. The template shows `{{ form.value.city }}`, and later our code calls `city.setValue('Hamburg')`:

```text
field: Hamburg
page: Deliver to: Berlin
```

The field is new, and the text is old. Keep what you show in a signal, or call `markForCheck`. *Source: [reactive forms without Zone.js](https://angular.dev/guide/zoneless#reactive-forms-in-zoneless-applications).*

### A signal form

This newer way is stable since version 22. The data lives in a signal of your own:

```ts
class App {
  private readonly http = inject(HttpClient);
  readonly model = signal({ email: '', country: 'Germany' });

  readonly form = form(
    this.model,
    (path) => {
      required(path.email, { message: 'Please enter your email.' });
      email(path.email, { message: "This isn't an email address." });
      disabled(path.country);
    },
    { submission: { action: () => this.order() } },
  );

  private async order() {
    console.log('model', JSON.stringify(this.model()));
    await firstValueFrom(this.http.post('/api/slow-orders', this.model()));
  }
}
```

In the template, `<form [formRoot]="form">` and `<input [formField]="form.email" />` connect the fields.

The same clicks as before:

```text
> click Order
page: Please enter your email.
> click Order
console: model {"email":"anna@example.com","country":"Germany"}
server: POST /api/slow-orders
> click Order
```

This time there's one order. While the action is running, a second click does nothing. And the country is in the model, because the data is yours and disabling a field doesn't remove it. If the server refuses, return an error from the action, with the field that it belongs to.

### Which one?

| | Template-driven | Reactive | Signal |
| --- | --- | --- | --- |
| The rules are in | The template | The class, at each control | The class, in one place |
| The data is in | Your own fields | The form controls | Your signal |
| Take it for | One or two simple fields | Existing applications | New applications with signals |

**Recommendation:** stay with one kind in one application, and don't rewrite a form that works. Whatever you choose, **the server checks everything again**. The rules in the browser only help the customer.

*Source: [comparison of the form approaches](https://angular.dev/guide/forms/signals/comparison), [form submission](https://angular.dev/guide/forms/signals/form-submission).*

### Check your understanding

**Check yourself 16.** The server answers: "This email is already used." Which check in the browser could have prevented this, and where do you show the message?

[Answer](#answers-to-lesson-16)

## 17. Testing: prove that a component works

What should a test of the product page check? Not that a method was called. It should check what the customer sees and what the server gets.

This page loads a product and can put it into the cart:

```ts
import { httpResource } from '@angular/common/http';
import { Component, inject, input } from '@angular/core';
import { Cart } from './cart';

@Component({
  selector: 'app-product-page',
  template: `
    @if (product.hasValue()) {
      <h1>{{ product.value().name }}</h1>
      <button (click)="cart.add(product.value().name)">Buy</button>
    } @else if (product.error()) {
      <p role="alert">We can't show this product.</p>
    }
  `,
})
export class ProductPage {
  readonly cart = inject(Cart);
  readonly id = input.required<string>();
  readonly product = httpResource<{ name: string }>(
    () => `/api/products/${this.id()}`,
  );
}
```

`TestBed` is a small injector for tests. The test plays the server, and no real request is sent:

```ts
function open() {
  TestBed.configureTestingModule({ providers: [provideHttpClientTesting()] });
  const fixture = TestBed.createComponent(ProductPage);
  fixture.componentRef.setInput('id', '7');
  TestBed.tick();                                       // start the request
  const server = TestBed.inject(HttpTestingController);
  const page: HTMLElement = fixture.nativeElement;
  return { fixture, page, request: server.expectOne('/api/products/7') };
}

it('puts the product into the cart', async () => {
  const { fixture, page, request } = open();

  request.flush({ name: 'Helmet' });                    // the answer of the server
  await fixture.whenStable();                           // let the page catch up
  page.querySelector('button')!.click();

  expect(page.querySelector('h1')!.textContent).toBe('Helmet');
  expect(TestBed.inject(Cart).items()).toEqual(['Helmet']);
});
```

And the page must say so when the server fails:

```ts
it('says so when the server fails', async () => {
  const { fixture, page, request } = open();

  request.flush('', { status: 500, statusText: 'Broken' });
  await fixture.whenStable();

  expect(page.textContent).toContain("can't show");
});
```

Each test has three steps: open the page, let the server answer, and look at the page. The test doesn't know how `ProductPage` works inside. You can replace `httpResource` with something else, and it still has to pass.

### The test that is too fast

A component `Counter` shows the signal `count`, which is 0. This test changes it and looks:

```ts
fixture.componentInstance.count.set(1);

expect(fixture.nativeElement.textContent).toBe('1');
```

```text
FAIL shop src/shop/too-early.spec.ts > shows the new number
AssertionError: expected '0' to be '1' // Object.is equality
Expected: "1"
Received: "0"
```

The code is right, and the test fails. Angular doesn't update the page inside `set`. It does so a moment later. In a test, you wait for it with `await fixture.whenStable()`, before you look.

### What to test?

- **Services with rules:** many small, fast tests.
- **Components with decisions:** what is shown for loading, error, empty and data? What happens on a click?
- **Guards and interceptors:** few lines, but expensive mistakes.
- **Not worth it:** that Angular can show a value.
- **A few end-to-end tests** in a real browser for the ways that earn money, such as "find, buy, pay". Unit tests run in `jsdom`, which imitates a browser and draws nothing.

New projects use **Vitest**. Older ones use Karma with Jasmine, which is still supported.

*Source: [testing](https://angular.dev/guide/testing), [testing requests](https://angular.dev/guide/http/testing).*

### Check your understanding

**Check yourself 17.** A test replaces `Cart` with a fake whose `add` does nothing, clicks "Buy", and checks that `add` was called. What can break without this test noticing?

[Answer](#answers-to-lesson-17)

## 18. Older Angular: code you will still meet

This table says what you're looking at:

| You see | Today | Since |
| --- | --- | --- |
| `NgModule` with `declarations` | Standalone components with their own `imports` | Default in 19 |
| `*ngIf`, `*ngFor` | `@if`, `@for`. The old ones are deprecated. | 17, deprecated in 20 |
| `@Input()`, `@Output()` | `input()`, `output()`. The old ones are still supported. | Stable in 19 |
| `constructor(cart: Cart)` | `inject(Cart)`. Both work. | 14 |
| `@Injectable({ providedIn: 'root' })` | `@Service()`, if you use `inject`. Both work. | 22 |
| `HttpClientModule` | Nothing. To configure it: `provideHttpClient()` | 21 |
| Interceptors as classes | Functions | 15 |
| Zone.js watches everything | Zoneless, with signals | Default for new projects in 21 |
| No `changeDetection` in a component | Meant "check always" before 22. Now it's `OnPush`. | 22 |

*Sources: [NgModules](https://angular.dev/guide/ngmodules/overview), [inputs](https://angular.dev/guide/components/inputs), [services](https://angular.dev/guide/di/creating-and-using-services), [HTTP setup](https://angular.dev/guide/http/setup), [Angular's changelog](https://github.com/angular/angular/blob/main/CHANGELOG.md).*

An `NgModule` was one list of imports for a group of components. It was hard to see what a single one needed, and hard to load it alone. Now each has its own list. Both can live in one application, and each kind can import the other.

### How do you move an old application?

Step by step. `ng update` moves one major version at a time and changes much code by itself. For version 22, it writes `ChangeDetectionStrategy.Eager` into old components, so that they behave as before.

Since version 22, there's one major version a year, and each is supported for about two years. *Source: [releases](https://angular.dev/reference/releases).*

### Check your understanding

**Check yourself 18.** You copy a component from an old project into a new Angular 22 project. It sets a plain field after a server answer. It compiles, and the page stays empty. Why, and what's the repair?

[Answer](#answers-to-lesson-18)


## 19. Problems from production

Five problems, written as you would meet them.

### Problem 1: works by click, 404 by reload

**What you see.** Every link in the application works. A customer reloads `/products/2`, or opens it from an email, and gets "404 Not Found" from the web server.

**What happens.** With a click, the router changes the address inside the browser. The server hears nothing about it. With a reload, the browser asks the **server** for `/products/2`, and there's no such file.

**How to confirm it.** Look at the network tab. The very first request, for the page itself, has the status 404.

**The fix.** The server must answer with `index.html` for every address that isn't a file. Angular starts, reads the address and shows the right page. *Source: [deployment](https://angular.dev/tools/cli/deployment#routed-apps-must-fall-back-to-indexhtml).*

**The trade-off.** Now the server answers 200 for addresses that don't exist, so show your own "not found" page in the route `**`. And don't use the fallback for `/api`. Otherwise a wrong API address gives HTML, and the error message is confusing.

### Problem 2: after the release, a link is dead

**What you see.** Some customers click on "Checkout", and nothing happens. After a reload, everything is fine. It starts with each release and ends an hour later.

**The code.** The checkout is lazy:

```ts
const oldFile = '/chunk-OLD.js';            // deleted by the new release

const routes: Routes = [
  {
    path: 'checkout',
    loadComponent: () => import(oldFile).then((m) => m.Checkout),
  },
];
```

```text
> click Checkout
error: Failed to load resource: the server responded with a status of 404 (Not
  Found)
error: Failed to fetch dynamically imported module: /chunk-OLD.js
page: (nothing)
```

**What happens.** The customer opened the shop **before** the release. Their page knows the old file names. Each build gives changed files new names, and the release deleted the old ones.

**How to confirm it.** Failed requests for `.js` files in the server's log, which begin with a release.

**The fix.** Keep the files of the last releases on the server for some days. And if loading fails anyway, open the address again with a real page load:

```ts
provideRouter(
  routes,
  withNavigationErrorHandler((failed) => {
    if (String(failed.error).includes('dynamically imported module')) {
      location.assign(failed.url);        // gets the new index.html
    }
  }),
)
```

We tested the handler with a line in the console instead of the reload. The text of the error comes from the browser. Where it doesn't contain these words, nothing happens, so try it in the browsers of your customers. And remember the reload in `sessionStorage`, so that it happens only once. Otherwise a file that is really missing gives an endless loop.

**The trade-off.** A reload loses what's only in memory, such as a half-filled form. And make sure that `index.html` isn't cached.

**The other half** is the API. A page from yesterday also talks to today's API. So the API must serve the previous version for a while: first add the new, and remove the old in a later release.

### Problem 3: the token goes to a stranger

**What you see.** A security check finds your customers' tokens in the log of a company that only delivers exchange rates.

**The code.** An interceptor adds the token to every request. For a test, we let a careless one write it into the header `X-Careless`. The one from [lesson 15](#15-interceptors-one-place-for-all-requests), which looks at the address, was active, too:

```text
> click Ours
server: GET /api/orders Authorization: Bearer abc X-Careless: Bearer abc
> click Theirs
other server: GET /api/rates Authorization: none, X-Careless: Bearer abc
```

**What happens.** An interceptor sees **every** request of `HttpClient`, and not only those to your API. The other server got the careless token. It didn't get the other one.

**The fix.** Add the token only for addresses that you allow. Never write a list of those that you exclude: the next one will be forgotten. Then make the leaked tokens invalid.

### Problem 4: every order arrives twice

**What you see.** Some orders exist twice, a fraction of a second apart.

**What happens.** There are three usual reasons:

- A double click ([experiment 9](#experiment-9-the-missing-country)).
- Two subscriptions to the same request ([experiment 7](#experiment-7-the-order-that-was-never-sent)). The `async` pipe counts, too: if it stands twice in a template for one request, there are two requests.
- Something repeats the `POST` after a timeout: an interceptor, or the customer.

**How to confirm it.** Click once and look at the network tab. Two requests mean that your code sends twice. One request means that it was a second click or a repetition.

**The fix.** Block the second click while the first is running. And give each order an ID **before** the first try, and send it along (an **idempotency key**). The server stores it with the order, with a unique index, and answers a repetition with the first result. Keep the ID in `sessionStorage` until the order is confirmed. Otherwise a reload makes a new ID, and so a new order. Only this second part is safe, because the server is the only one that sees all tries.

### Problem 5: the page that loads forever

**What you see.** On some days, a page loads and never ends. There's no message.

The template asks `@if (products())`, and otherwise shows "Loading ...".

```text
error: Failed to load resource: the server responded with a status of 500
  (Internal Server Error)
error: HttpErrorResponse
page: Loading ...
```

**What happens.** The server answered with an error. This page knows only two states: "I have the list" and "I don't have it yet". The third one, "it failed", looks like the second.

**The fix.** Give every page that loads something four states: loading, error, empty and data. `httpResource` has them ([lesson 13](#13-httpclient-talk-to-the-server)). With `subscribe`, handle `error`. And you'll never hear of errors in a browser if you don't collect them. Provide your own `ErrorHandler`, and let it send them to your monitoring. Add `provideBrowserGlobalErrorListeners()`, as new projects do. Without it, our handler got an error from a click, but not this one from `subscribe`. *Source: [unhandled errors](https://angular.dev/best-practices/error-handling).*

### From the sign to the cause

| What you see | Look here first |
| --- | --- |
| The number is right in one place and old in another | A list changed from the inside ([experiment 2](#experiment-2-the-lock-that-is-half-there)) |
| The page shows new data only after another click | A plain field instead of a signal ([lesson 6](#a-plain-field-is-worse)) |
| The address is new, and the page is old | A snapshot, `ngOnInit` or a copied input ([experiment 5](#experiment-5-the-second-product)) |
| State is suddenly empty | A second object, from `providers` in a component ([experiment 4](#experiment-4-the-empty-checkout)) |
| Text or focus jumps to another row | `track $index` ([experiment 1](#experiment-1-the-note-that-moves)) |
| Sometimes the wrong product after quick clicks | Late answers ([experiment 8](#experiment-8-the-wrong-product)) |
| "Save" does nothing | A missing `subscribe` ([experiment 7](#experiment-7-the-order-that-was-never-sent)) |
| The field is right, and the text beside it is old | A value set by code in a reactive form ([lesson 16](#the-value-that-the-page-doesnt-see)) |
| `NG0203` | `inject` called too late ([lesson 9](#too-late)) |
| `NG0201` | Nobody provides it ([lesson 9](#how-angular-searches)) |

## 20. Decisions about design

These are recommendations. They depend on your team and your application.

### Where does state live?

Ask who needs it, and how long. Take the first line that fits:

1. **It should survive a reload, or be in a link:** in the address.
2. **Only one component needs it,** such as "is this box open?": a signal in the component.
3. **It can be calculated:** `computed`, and don't store it.
4. **It's a copy of data on the server:** load it where it's needed. If you keep it, decide when it's too old.
5. **Several pages share it:** a service in root.
6. **One area uses it, with several instances:** a service in the `providers` of a component.

Do you need a library for state, such as NgRx? Not for sharing alone. It pays when many people change the same complicated state, and you must be able to say who changed what. The price is more code for each small step.

### Which component does what?

Separate two kinds. A **page component** (also called smart or container) knows services, addresses and loading. A **display component** (presentational) knows only inputs and outputs. The second kind is easy to test and to use again. But don't cut everything into tiny pieces: if a component needs ten inputs and only one page uses it, you moved the code, and didn't simplify it.

### How are the folders cut?

By topic, and not by technique: `orders/` with its page, service and tests, and not one folder `components/` for all. What changes together lies together. Let a topic use another one only through a few public files, and check that with a lint rule. Each topic is also a natural border for lazy loading. *Source: [style guide](https://angular.dev/style-guide#organize-your-project-by-feature-areas).*

### One application or several?

With ten teams, somebody suggests **micro frontends**: each team delivers its own part of the page on its own, for example with Module Federation. First ask what really hurts. If it's unclear borders, folders and rules in one repository (a **monorepo**) solve it more cheaply. If teams must be able to release on different days, then separate applications can be right. The price: more to download, different versions of Angular on one page, a **design system** that drifts apart, and errors that belong to nobody.

### When is Angular the wrong choice?

Angular gives you the router, forms, HTTP, injection and tests from one source, with a planned update path. That suits big applications that live for years, and several teams that should work in the same way. For a page with text and one form, it's too much. If people must find the page in a search engine, or the first picture must be fast on a slow phone, also plan **server-side rendering**. It costs a server that runs JavaScript, and code that works without a browser. The page then becomes alive in the browser, which is called **hydration**.

An existing application is a different question. Leaving Angular means writing it again while the old one goes on, and the customer sees nothing new. That pays only if you can't find people, or if it blocks the business. Two frameworks in one company are fine as long as each has a team.

## 21. Preparing for the interview

This chapter helps you to **say** what you now understand. Answer aloud first. Then compare with the points.

Most questions about this topic are asked at the senior level. At the staff level, they turn to borders, releases and several teams. For a principal or architect, the framework is one decision among others: how long will it live, who maintains it, and what does a change cost?

### What separates the levels

The question: **"How do you share state between components?"**

- **A basic answer** names a service and `BehaviorSubject` or a signal.
- **A senior answer** asks who needs the state and how long. It keeps the state private, offers methods to change it, and names the trap of a second instance.
- **A staff answer** asks first whether it's state at all or only a copy of server data. It says who owns it when three teams use it, and what happens after a reload and in a second browser tab. Beyond that, the question doesn't get bigger.

### Say it in one minute

Practise these five until they come easily. The points are an outline, so use your own words. Here is how such an answer can sound.

**How does dependency injection work in Angular?**

> "Angular's injector gives a class what it asks for, so the class doesn't create it. There isn't one injector but a tree: components, then routes, then root. The search starts at the component and goes up, and the first provider wins. So the place of the provider decides how many objects there are and how long they live. In root, there's one for the application. In a component's providers, there's one for each instance, and it's destroyed with it. The typical mistake is to add a shared service to a component's providers. There's no error, but suddenly there are two carts, and the checkout is empty. The price: a missing provider shows itself only when the program runs. In tests, the same mechanism lets me put a fake in."

It names the purpose, the mechanism, the failure, the price and a use. Try the same order for the others.

- **Follow-up: how is this different from ASP.NET Core?** There, a scope is usually one request, and you choose a lifetime at registration. In Angular, there are no requests. The place in the tree plays that role.
- See [lesson 9](#9-dependency-injection-which-object-do-i-get).

**How does change detection work: how does Angular know that it must update the page?**

- The template reads signals, and Angular remembers which. A new value marks the component, and Angular updates it a moment later.
- With `OnPush`, the default since 22, it checks a component only for a reason: a signal, a new input, an event, or `markForCheck`.
- The failure: changing a list from the inside. The signal says nothing, and `computed` and children stay old.
- Before that, Zone.js watched all timers, events and requests, and Angular checked much more than it had to. The price of the new way is discipline: a plain field tells nobody.
- **Follow-up: why did the page itself show the new number?** The click was handled in it, so it was checked anyway. That hides the mistake.
- See [lesson 6](#6-change-detection-when-does-the-page-change).

**What happens between a click on a link and the new page?**

- The router finds the first route that fits. It asks `canMatch`, and then loads files with routes if it must.
- Then the other guards: may we leave, may we enter? A guard can answer with a different address.
- Then the page's code is loaded, if it's lazy, and the component is created. If only a parameter changed, the old component stays.
- The failure: code that runs only at creation shows the old product.
- **Follow-up: does a guard stop the download?** `canActivate` stops a lazy page, but not a lazy file with routes. `canMatch` stops both. Preloading asks neither.
- See [lesson 11](#11-guards-who-may-open-a-page) and [experiment 6](#experiment-6-a-no-and-still-a-download).

**How do you load data for a page?**

- Four states: loading, error, empty, data.
- For reading, `httpResource`: it follows a signal, and cancels the old request. For changes, `HttpClient`, sent by `subscribe`.
- The failures: no `subscribe` and nothing is sent, two and it's sent twice, or a late answer overwrites a new one.
- The type in `get<Product>` isn't checked at run time.
- **Follow-up: where do you handle errors?** What's the same everywhere, such as 401, in an interceptor. What the page shows, in the page.
- See [lesson 13](#13-httpclient-talk-to-the-server) and [lesson 14](#14-race-conditions-answers-that-come-too-late).

**Reactive forms or signal forms?**

- Both keep the rules in the class. In a reactive form, the data lives in the controls. In a signal form, it lives in your own signal.
- Reactive: proven, and in most existing code. A disabled field is missing in `value`.
- Signal: stable since 22, the page follows every change, and a second submit is ignored while the first is running.
- The price of changing: two ways in one application. So use it for new areas, and don't rewrite.
- **Follow-up: how do you show an error that only the server knows?** Reactive: `setErrors` on the field. Signal: return it from the action.
- **Second follow-up: is a double order impossible now?** No. A request repeated after a timeout, or a customer who reloads and orders again, still gives two. The server needs an idempotency key, and the browser must keep it over a reload.
- See [lesson 16](#16-forms-read-and-check-what-people-type).

### Questions to practise

**1. What is the difference between the constructor and `ngOnInit`?** *They test whether you know the order, and not only the names.*

- In the constructor, the inputs aren't set yet. It's the place for `inject`.
- `ngOnInit` runs once, after the first inputs. It doesn't run again when an input changes.
- **Follow-up: so where do you load data that depends on an input?** In a resource that reads the input, so that it follows each change.
- See [lesson 7](#7-lifecycle-from-the-first-moment-to-the-last).

**2. Is a guard security?** *They want one clear word, and then the reason.*

- No. It runs in the customer's browser. The server must check every request.
- It's still useful: nobody lands on a page that can't work.
- **Follow-up: what if somebody must not even see the code of the admin area?** Then don't deliver it from a public server. A guard or `canMatch` only avoids the download.
- See [lesson 11](#a-guard-protects-nothing).

**3. Why does `@for` need `track`?** *They look for more than "speed".*

- It tells Angular which row belongs to which item, so that rows can be kept.
- With the index, the state of a row, such as text and focus, stays at the position when the items move.
- **Follow-up: and by the object itself?** If the server sends new objects each time, no row is recognised, and all are built again.
- See [lesson 3](#3-lists-for-and-track).

**4. Is Angular safe against XSS?** *They want the default and its limits.*

- By default, yes for template bindings: text is escaped, and HTML is sanitized.
- Not if you use `bypassSecurityTrust...`, write to elements directly, or let a library do it.
- **Follow-up: and if it happens anyway?** A Content Security Policy limits what foreign code can do. And the token: in the browser's storage, foreign code can read it. In an `HttpOnly` cookie, it can't, but then you need protection against forged requests (CSRF).
- See [lesson 2](#what-about-html-from-a-user).

**5. When do you write an interceptor, and when not?** *They look for borders.*

- For what every request needs: token, correlation ID, logging, one reaction to 401.
- Not for messages, and not for things that only one page needs.
- **Follow-up: how do you make an exception for one request?** Set a value in its `HttpContext`, and let the interceptor read it. *Source: [context tokens](https://angular.dev/guide/http/interceptors#request-and-response-metadata).*
- See [lesson 15](#15-interceptors-one-place-for-all-requests).

**6. What do you test in an Angular application, and what not?** *They want to hear priorities, and not a percentage.*

- Services with rules, components with decisions, guards and interceptors. Not that Angular can show a value.
- From the outside: answer for the server, look at the page, click. A few end-to-end tests for the ways that earn money.
- **Follow-up: your test is green, and the feature is broken. How?** It checked a call on a fake, and not the result. That's the question at the end of lesson 17.
- See [lesson 17](#17-testing-prove-that-a-component-works).

### Scenarios

**1. The slow start.** *Senior.* The first page needs eight seconds on a phone. What do you do?

- Measure first: is it the download, the work in the browser, or the API? The network and performance tabs show it.
- If it's the download: look at the table after the build. Which big part does the first page not need?
- Make routes lazy, and use `@defer` for heavy parts of a page. Check that no normal `import` brings them back.
- Set a size limit in the build, so that it stays fixed.
- If a picture or text must appear sooner than JavaScript can run, think about server-side rendering, and name its price.
- See [lesson 12](#12-lazy-loading-fetch-code-when-its-needed).

**2. The wrong customer.** *Senior.* Support reports: "I clicked on customer B, and I saw the address of customer A." It happens rarely, and nobody can repeat it. Where do you look?

- Two suspects: a late answer that overwrites a new one, or a component that stays while the ID changes.
- Tell them apart: slow the network down and click quickly. If it happens then, it's the race. If it happens on every change of the ID, it's the snapshot.
- Fix: a resource that depends on the ID, or `switchMap`.
- Write a test in which the first answer comes last.
- Say why it matters: this isn't a cosmetic error. Personal data was shown to the wrong place, and somebody may have changed the wrong customer.
- See [lesson 14](#14-race-conditions-answers-that-come-too-late) and [experiment 5](#experiment-5-the-second-product).

**3. The old application.** *Staff.* You take over an application with Angular 14, 300 components, modules everywhere and few tests. The company wants "Angular 22 by summer". What do you propose?

- Ask why: security, hiring, or speed? Versions up to 20 get [no more updates](https://angular.dev/reference/releases#actively-supported-versions), so waiting has a price, too.
- First a few browser tests for the most important ways. Without them, nobody knows whether an update broke something.
- Then one major version at a time, each released on its own. Look early at the libraries, because one without an update can stop everything.
- Separate the update from the modernising. New syntax isn't needed for the new version.
- After that, new code in the new style, and old code when you must touch it anyway.
- **A good answer also says what you don't do:** stop all features for half a year and write everything again.
- **Follow-up: which change is the most dangerous?** The way in which the page is updated. Code that relied on Zone.js stays quiet and shows old data. `ng update` keeps the old behaviour for existing components, so change it one by one, with tests.
- See [lesson 18](#18-older-angular-code-you-will-still-meet).

**4. Four teams, one shop.** *Principal or architect.* Four teams work in one Angular application. Every release waits for the slowest team. The teams ask for micro frontends. How do you decide?

- Find out what they wait for: a test phase, a shared release day, or errors of others? Most of this can be solved in one application, with automatic tests, feature flags for unfinished work and releases every day.
- Look at the borders. If the teams change the same files each week, four applications won't help. The dependency then only moves into production.
- If the areas are really separate, such as shop and warehouse, make separate applications behind different addresses. That's simpler than mixing them on one page.
- Name the price of mixing: bigger downloads, version conflicts, a shared design and sign-in that somebody must own.
- **A good decision:** clear borders and lazy areas in one application now, one team responsible for the common part, and a date on which you look at the numbers again, such as the time from a finished change to its release.
- See [chapter 20](#20-decisions-about-design).

### From your own work

- Tell of a page that showed old or wrong data. How did you find the cause?
- Tell of a large frontend that you updated or cleaned up. What did you leave alone, and why?
- Tell of a decision about state or structure that you would make differently today.
- Tell of a frontend problem whose real solution was on the server.

## 22. Answers

Each answer first gives the result, and then the reason.

### Answers to lesson 1

1. `count()` is still 0. The direction is from the class to the page. After the next click, the page shows 1, because Angular writes the text again from the signal.

### Answers to lesson 2

2. The player goes on. With `@if`, it's destroyed, and its cleaning code runs. With `[hidden]`, it's only invisible, so the sound continues, and so do its timers and requests.

### Answers to lesson 3

3. All rows are built again every ten seconds, and the notes are gone. The objects are new, so none is recognised. `track item.id` would keep the rows.

### Answers to lesson 4

4. A directive. It adds behaviour to elements that exist, and works on all three. A pipe only changes a value, and a component would replace the element.

### Answers to lesson 5

5. Let the card call a service, such as `Cart` in [lesson 8](#8-services-share-data-between-components). The levels between don't need to know. For one level, an output is still the simplest.

### Answers to lesson 6

6. Somebody added a new way to change the cart and forgot the total. Use `computed`, and nobody can forget it.

### Answers to lesson 7

7. The old product. `ngOnInit` runs once, and the component stays the same. Load with a resource that reads `id()`, and each new value starts a new request.

### Answers to lesson 8

8. Nothing. A reload starts the application again, with new objects. A second tab is also an application of its own, with its own empty cart. What must survive or be shared has to be stored: on the server, or in the browser's storage.

### Answers to lesson 9

9. There are 20, one for each row. The icon has no provider of its own, so the search goes up and stops at its own row. It gets the state of the row in which it stands.

### Answers to lesson 10

10. The product page, with the ID "new". The first route that fits wins. Put `products/new` first.

### Answers to lesson 11

11. The test on the server. Call the admin API directly with the token of the normal customer. Only a 403 shows that the access control works.

### Answers to lesson 12

12. A normal `import` of the checkout, or of a file that uses it, in the part that is loaded first. Often it's a shared `index.ts`.

### Answers to lesson 13

13. Nobody calls `subscribe`, so nothing was sent. And "Saved!" doesn't wait for an answer. It belongs into the handler for success, and there must be one for an error.

### Answers to lesson 14

14. No, it's only rarer. Two pauses still give two requests, and the first can be slower. The wait saves requests, and cancelling solves the race. You want both.

### Answers to lesson 15

15. All five get a 401, and each asks for a new token. If one renewal makes the others invalid, the customer is signed out. Let the first one renew, and let the others wait for its result.

### Answers to lesson 16

16. None can prevent it for sure. Somebody else can register the address a second after your check. Only the server decides, when it saves. Show its message at the email field.

### Answers to lesson 17

17. Everything behind the call. If `add` no longer adds, this test stays green. With the real `Cart`, you check that the helmet is in it.

### Answers to lesson 18

18. The new project runs without Zone.js. A plain field that changes after a server answer tells nobody. Make it a signal, or load the data with `httpResource`.

## 23. Brush up

Everything on a few pages. Each point leads to its lesson.

### The core

- **Component:** a class with a template. The class holds the state, and the template describes the page for it. ([Lesson 1](#1-components-build-the-first-one))
- **Signal:** a value that tells its readers when it's replaced. That starts **change detection**, the check of what the page must show. **`computed`** calculates from signals and keeps the result until one changes. ([Lesson 6](#6-change-detection-when-does-the-page-change))
- **Bindings:** `[ ]` goes into the element, `( )` comes out, `{{ }}` shows text. ([Lesson 2](#2-templates-show-data-and-react-to-clicks))
- **Input and output:** data goes down, events go up. `model` is both, for small controls. ([Lesson 5](#5-inputs-and-outputs-connect-components))
- **Pipe and directive:** a pipe changes how a value is shown. A directive adds behaviour to an existing element. ([Lesson 4](#4-pipes-and-directives-format-and-change))
- **Service:** a class without a page, for shared state and rules. `@Service()` gives one for the application. ([Lesson 8](#8-services-share-data-between-components))
- **Injector:** finds or creates what a class asks for. It searches components, then the route, then root. The first provider wins. ([Lesson 9](#9-dependency-injection-which-object-do-i-get))
- **`InjectionToken`:** the key for something that isn't a class, such as a text. ([Lesson 9](#something-else-than-a-class))
- **Route:** connects an address with a component. The first one that fits wins, so `**` is last. `routerLink` stays in the application, and `href` starts it again. ([Lesson 10](#10-routing-an-address-for-each-page))
- **Lazy loading:** a route's code is downloaded when it's needed. The price is a wait at the first click. One normal `import` brings the code back into the first download. ([Lesson 12](#12-lazy-loading-fetch-code-when-its-needed))
- **Guard:** a function that the router asks. It answers yes, no or another address, at once or later. ([Lesson 11](#11-guards-who-may-open-a-page))
- **Interceptor:** a function that every `HttpClient` request and its answer pass through. ([Lesson 15](#15-interceptors-one-place-for-all-requests))

### What runs when

- **Constructor, inputs, `ngOnInit`, page, `ngOnDestroy`.** `ngOnInit` runs once, also when inputs change later. ([Experiment 3](#experiment-3-a-title-that-stays-behind))
- **Only the parameter changes:** the router keeps the component. Snapshots and `ngOnInit` show the old one. ([Experiment 5](#experiment-5-the-second-product))
- **Reasons to check an `OnPush` component:** a signal in its template changed, a new input value, an event in it or below it, `markForCheck`. ([Lesson 6](#a-plain-field-is-worse))
- **Interceptors:** the request goes from first to last, and the answer from last to first. ([Lesson 15](#in-which-order))
- **Several guards of one route** start at the same time. The first in the list that doesn't say yes decides. ([Lesson 11](#11-guards-who-may-open-a-page))
- **Who cleans up?** Angular destroys the component. You stop timers and subscriptions, with `DestroyRef` or `takeUntilDestroyed`. ([Lesson 7](#who-cleans-up))

### Easy to mix up

| This | Is not this |
| --- | --- |
| `@if`: creates and destroys | `[hidden]`: only invisible ([lesson 2](#2-templates-show-data-and-react-to-clicks)) |
| `providers` in root: one object | `providers` in a component: one for each instance ([lesson 9](#9-dependency-injection-which-object-do-i-get)) |
| `canActivate`: a "no" stops the navigation | `canMatch`: a "no" tries the next route ([lesson 11](#other-kinds)) |
| `HttpClient`: starts with `subscribe`, each time | `httpResource`: starts by itself, and follows its signals ([lesson 13](#13-httpclient-talk-to-the-server)) |
| `value`: without disabled fields | `getRawValue()`: with them ([experiment 9](#experiment-9-the-missing-country)) |
| `touched`: was in the field and left it | `dirty`: changed the value ([lesson 16](#a-reactive-form)) |
| `useValue`: this object | `useClass`: create one of this class ([lesson 9](#something-else-than-a-class)) |
| Escaping: `{{ }}` shows HTML as text | Sanitizing: `[innerHTML]` removes dangerous parts ([lesson 2](#what-about-html-from-a-user)) |

### Rules, with their reason

- **Replace, and don't change from the inside.** Otherwise the signal tells nobody, and `computed` and children stay old. ([Experiment 2](#experiment-2-the-lock-that-is-half-there))
- **`track` an ID.** With the index, text and focus stay at the position when items move. ([Experiment 1](#experiment-1-the-note-that-moves))
- **Call `inject` in a field or the constructor.** Later, there's no injection context, and you get `NG0203`. ([Lesson 9](#too-late))
- **Guards and form rules are comfort.** They run in the customer's browser, so the server checks again. ([Lesson 11](#a-guard-protects-nothing))
- **Token only to addresses on your list.** An interceptor sees every `HttpClient` request. ([Problem 3](#problem-3-the-token-goes-to-a-stranger))
- **Four states for each page that loads:** loading, error, empty, data. ([Problem 5](#problem-5-the-page-that-loads-forever))
- **`get<Product>` checks nothing** at run time. ([Lesson 13](#the-type-is-a-promise-not-a-check))
- **A test waits with `whenStable`** before it looks, because the page is updated a moment after the signal. Test what the customer sees, and not the calls. ([Lesson 17](#17-testing-prove-that-a-component-works))
- **Never repeat a `POST` blindly.** The first one may have arrived. ([Lesson 13](#when-it-fails))

### What changed lately

- **19:** standalone is the default. Inputs and outputs as functions are stable.
- **20:** `*ngIf` and `*ngFor` are deprecated.
- **21:** no Zone.js by default, and Vitest in new projects.
- **22:** `OnPush` by default, `@Service`, and signal forms and resources are stable. One major version a year from now on.

More: [lesson 18](#18-older-angular-code-you-will-still-meet).

### What happens if ...

- **... a customer reloads `/products/2`?** The server must answer with `index.html`, or it's a 404. What was only in memory is gone. ([Problem 1](#problem-1-works-by-click-404-by-reload))
- **... you release while customers are in the shop?** Their page asks for old files, and talks to the new API. Keep the files for some days, reload once if one is missing, and let the API serve the previous version, too. ([Problem 2](#problem-2-after-the-release-a-link-is-dead))
- **... the slow answer comes last?** It overwrites the new one, unless the old request is cancelled. ([Experiment 8](#experiment-8-the-wrong-product))
- **... `canActivate` says no to a lazy area?** With `loadChildren`, the file with the routes is already loaded. With `loadComponent`, nothing is. ([Experiment 6](#experiment-6-a-no-and-still-a-download))
- **... somebody clicks "Order" twice?** A reactive form sends twice, if you don't stop it. A signal form ignores the second submit while the first is running. The server must recognise the repetition in any case. ([Lesson 16](#16-forms-read-and-check-what-people-type), [problem 4](#problem-4-every-order-arrives-twice))

### Decisions

**State:** address, if it should survive a reload or a link. Component, if only one needs it. `computed`, if it can be calculated. Service in root, if pages share it. Service in a component, if each instance needs its own. ([Chapter 20](#where-does-state-live))

**Forms:** reactive in existing applications, signal forms in new ones, template-driven for one or two fields. One kind in one application. ([Lesson 16](#which-one))

**Structure:** folders by topic, and lazy loading along the same borders. Several applications only if teams must release separately. ([Chapter 20](#how-are-the-folders-cut))

## 24. Sources

**Angular's documentation**

- [Control flow](https://angular.dev/guide/templates/control-flow), [pipes](https://angular.dev/guide/templates/pipes), [directives](https://angular.dev/guide/directives), [`@defer`](https://angular.dev/guide/templates/defer)
- [Inputs](https://angular.dev/guide/components/inputs), [outputs](https://angular.dev/guide/components/outputs), [lifecycle](https://angular.dev/guide/components/lifecycle)
- [Zoneless](https://angular.dev/guide/zoneless), [OnPush](https://angular.dev/best-practices/skipping-subtrees), [security](https://angular.dev/best-practices/security)
- [Services](https://angular.dev/guide/di/creating-and-using-services), [providers](https://angular.dev/guide/di/defining-dependency-providers), [hierarchical injectors](https://angular.dev/guide/di/hierarchical-dependency-injection), [injection context](https://angular.dev/guide/di/dependency-injection-context)
- [Route state](https://angular.dev/guide/routing/read-route-state), [guards](https://angular.dev/guide/routing/route-guards), [loading strategies](https://angular.dev/guide/routing/loading-strategies), [route behaviour](https://angular.dev/guide/routing/customizing-route-behavior)
- [HTTP requests](https://angular.dev/guide/http/making-requests), [setup](https://angular.dev/guide/http/setup), [interceptors](https://angular.dev/guide/http/interceptors), [httpResource](https://angular.dev/guide/http/http-resource)
- [Forms compared](https://angular.dev/guide/forms/signals/comparison), [form submission](https://angular.dev/guide/forms/signals/form-submission), [typed forms](https://angular.dev/guide/forms/typed-forms)
- [Testing](https://angular.dev/guide/testing), [deployment](https://angular.dev/tools/cli/deployment), [style guide](https://angular.dev/style-guide), [releases](https://angular.dev/reference/releases)
- [Changelog](https://github.com/angular/angular/blob/main/CHANGELOG.md), for what changed in which version

**How the examples were run.** All programs were built with Angular 22.3.4 and TypeScript 6.0 on Node.js 24, and opened in Microsoft Edge on Windows. A script clicked, and a small server on the same computer played the shop's API with fixed waiting times. The lines after `page:` are the text on the page without its buttons and links, `console:` is the browser's console, and `server:` is that server. Long lines are wrapped. In error messages, links and the name of the error class are left out. The bundle sizes come from two production builds. The tests ran with Vitest in `jsdom`.

**What wasn't run.** Server-side rendering, `@defer`, libraries for state and micro frontends are explained from documentation and experience. So are the renewal of tokens, the fallback on a real web server and the update of an old application.

**What is opinion.** Chapter 20, the interview priorities and everything marked as a recommendation. This guide was written with the help of Claude, an AI assistant.
