# Angular

*Signals, RxJS and front-end architecture guide for senior engineers*

Last updated: 23 December 2026

Use this guide in three passes. Read sections 1 to 11 for understanding, answer section 13 out loud without looking, then use only the cheat sheet on the last day. Examples use Angular 22. Many companies run older versions, so each change that matters is marked.

## Cheat sheet

| Topic | Remember |
| --- | --- |
| Event loop | Current code, then all promises, then one timer |
| Closure | A function keeps the variables it was created with |
| TypeScript | Types disappear at run time. Check data from outside. |
| Signal | Read it by calling it. Replace values, don't mutate them. |
| computed | Derived, lazy and cached. Use it before `effect`. |
| effect | For the outside world: storage, charts, logging |
| OnPush | The default from Angular 22. New reference or signal needed. |
| Zoneless | The default from Angular 21. No Zone.js guessing. |
| switchMap | Search: cancel the old request |
| concatMap | Saves that must stay in order |
| exhaustMap | Login or pay button: ignore repeat clicks |
| catchError | Put it inside the inner stream, or the outer one dies |
| Cleanup | `toSignal`, `async` pipe or `takeUntilDestroyed` |
| Signals or RxJS | Signals for state, RxJS for events over time |
| Component provider | One instance for each component instance |
| Route guard | For the user's experience, not for security |
| Interceptor | One place for tokens, errors and headers |
| `track` | A stable ID, not the index |
| `@defer` | Load heavy parts later, but not what is on screen first |
| XSS | Angular cleans values. `bypassSecurityTrust` turns that off. |
| State | Local first, then a service, then a store |
| Every answer | How it works, what it costs, my default, my example |

<!-- toc -->

- [Cheat sheet](#cheat-sheet)
- [Topic map](#topic-map)
- [1. JavaScript and TypeScript](#1-javascript-and-typescript)
  - [The event loop](#the-event-loop)
  - [Promises or observables?](#promises-or-observables)
  - [Closures, variables and this](#closures-variables-and-this)
  - [Copying and comparing](#copying-and-comparing)
  - [TypeScript](#typescript)
- [2. Components and templates](#2-components-and-templates)
  - [Standalone components](#standalone-components)
  - [Template control flow](#template-control-flow)
  - [Lifecycle](#lifecycle)
  - [Content projection](#content-projection)
  - [Pipes](#pipes)
- [3. Signals](#3-signals)
  - [Which one do I need?](#which-one-do-i-need)
  - [How it works](#how-it-works)
  - [Don't use effect to copy state](#dont-use-effect-to-copy-state)
- [4. Change detection](#4-change-detection)
  - [What changed between versions](#what-changed-between-versions)
  - [When is an OnPush component checked?](#when-is-an-onpush-component-checked)
  - [Why the screen didn't update](#why-the-screen-didnt-update)
  - [ExpressionChangedAfterItHasBeenChecked](#expressionchangedafterithasbeenchecked)
  - [NgZone in older apps](#ngzone-in-older-apps)
- [5. RxJS](#5-rxjs)
  - [The flattening operators](#the-flattening-operators)
  - [A search box](#a-search-box)
  - [Subscriptions and leaks](#subscriptions-and-leaks)
  - [Cold, hot and shared](#cold-hot-and-shared)
  - [Combining streams](#combining-streams)
  - [Signals or RxJS?](#signals-or-rxjs)
- [6. Services and dependency injection](#6-services-and-dependency-injection)
- [7. Communication and forms](#7-communication-and-forms)
  - [Between components](#between-components)
  - [Three kinds of forms](#three-kinds-of-forms)
- [8. Routing and HTTP](#8-routing-and-http)
  - [Lazy routes and guards](#lazy-routes-and-guards)
  - [Interceptors](#interceptors)
- [9. State and architecture](#9-state-and-architecture)
  - [Where should state live?](#where-should-state-live)
  - [Structuring a large app](#structuring-a-large-app)
  - [Micro front ends](#micro-front-ends)
- [10. Performance](#10-performance)
  - [Slow to load](#slow-to-load)
  - [Slow to use](#slow-to-use)
  - [Server rendering and hydration](#server-rendering-and-hydration)
- [11. Security, testing and upgrades](#11-security-testing-and-upgrades)
  - [Security](#security)
  - [Accessibility](#accessibility)
  - [Testing](#testing)
  - [Upgrading an old application](#upgrading-an-old-application)
- [12. What a senior interviewer listens for](#12-what-a-senior-interviewer-listens-for)
  - [How the answer grows with the role](#how-the-answer-grows-with-the-role)
  - [Your own examples](#your-own-examples)
- [13. Test yourself](#13-test-yourself)
  - [Mock interview scenarios](#mock-interview-scenarios)
- [Sources](#sources)

<!-- /toc -->

## Topic map

If time is short, study the P1 rows first. Depth and priority are separate: "guards aren't security" needs one line, but you must know it.

- **Depth:** L1 = reference, L2 = working understanding, L3 = internals and failure modes.
- **Priority:** P1 = critical, P2 = important, P3 = supporting. These are judgments based on published question sets and everyday engineering work, not measured frequencies.

| Topic | Section | Depth | Priority |
| --- | --- | --- | --- |
| Event loop, closures and promises | 1 | L2 | P1 |
| Components and templates | 2 | L2 | P1 |
| Signals | 3 | L3 | P1 |
| Change detection | 4 | L3 | P1 |
| RxJS operators and error handling | 5 | L3 | P1 |
| Signals or RxJS | 5 | L2 | P1 |
| Dependency injection | 6 | L2 | P1 |
| Guards and interceptors | 8 | L2 | P1 |
| State management | 9 | L2 | P1 |
| Performance | 10 | L2 | P1 |
| Front-end security | 11 | L2 | P1 |
| TypeScript for large code bases | 1 | L2 | P2 |
| Component communication | 7 | L2 | P2 |
| Forms | 7 | L2 | P2 |
| Lazy loading and `@defer` | 8, 10 | L2 | P2 |
| Structure and micro front ends | 9 | L2 | P2 |
| Testing | 11 | L2 | P2 |
| Upgrading an old application | 11 | L2 | P2 |
| Server rendering and hydration | 10 | L1 | P2 |
| Accessibility | 11 | L1 | P2 |
| Lifecycle hooks | 2 | L1 | P3 |

## 1. JavaScript and TypeScript

**Depth L2 · Priority P1**

Angular interviews often start here, and it's easy to be rusty on the basics.

### The event loop

JavaScript runs your code on one thread. When the current code finishes, the engine runs **all** waiting promise callbacks (microtasks), then **one** timer or event callback (a task), and then repeats.

```js
console.log('1');
setTimeout(() => console.log('4'), 0);
Promise.resolve().then(() => console.log('3'));
console.log('2');
// Prints 1, 2, 3, 4
```

- `setTimeout(fn, 0)` means "after the current work", not "now". Code after `await` runs as a microtask.
- A long loop blocks clicks and drawing. Split it up, or move it to a web worker.

### Promises or observables?

| | Promise | Observable |
| --- | --- | --- |
| Values | One | Zero, one or many |
| Starts | Immediately | Usually when someone subscribes |
| Can be cancelled | Not by itself | Yes, by unsubscribing |

### Closures, variables and this

A closure is a function that keeps access to the variables around it, even after the outer function has returned.

```js
for (var i = 0; i < 3; i++) setTimeout(() => console.log(i)); // 3 3 3
for (let j = 0; j < 3; j++) setTimeout(() => console.log(j)); // 0 1 2
```

`var` gives one variable for the whole function. `let` gives a new one for each turn of the loop. `const` stops you from assigning again, but the object inside can still change. A closure that lives forever also keeps its variables in memory.

An arrow function takes `this` from where it was written. A normal function gets it from how it is called, so passing `obj.method` as a callback often breaks. Pass `() => obj.method()`.

### Copying and comparing

| Need | Use | Watch out for |
| --- | --- | --- |
| Shallow copy | `{ ...obj }` or `[...list]` | Inner objects are still shared |
| Deep copy | `structuredClone(obj)` | Can't copy functions |
| Compare values | `===` | `==` converts types first |
| Compare objects | Compare the ID or the fields | `===` checks for the same object |

`JSON.parse(JSON.stringify(obj))` isn't a safe deep copy. It turns dates into strings and drops `undefined`. `Object.assign` makes only a shallow copy.

### TypeScript

Types are removed when the code is built. `as Order` converts nothing and checks nothing. If an API returns something else, you find out at run time, so check outside data at the edge.

- **`unknown` or `any`?** `any` turns checking off. `unknown` makes you check first.
- **Types match by shape,** not by name. Two interfaces with the same fields are interchangeable.
- **Union types** can make wrong states impossible. Three booleans could say "loading" and "error" together. This can't, and if someone adds a status, the compiler points to the function:

```ts
type OrderView =
  | { status: 'loading' }
  | { status: 'error'; message: string }
  | { status: 'ready'; total: number };

function describe(view: OrderView): string {
  switch (view.status) {
    case 'loading': return 'Loading';
    case 'error': return view.message;
    case 'ready': return `Total ${view.total}`;
  }
}
```

**Say this:** "Promises run before timers, because the engine empties the microtask queue before it takes the next task."

## 2. Components and templates

**Depth L2 · Priority P1**

A component is a class, a template and styles. The compiler turns the template into code at build time (AOT), which finds template errors early and leaves the compiler out of the bundle.

### Standalone components

A standalone component imports what its own template uses. It has been the default since Angular 19, so new code needs no `NgModule`. Older apps still have modules, and both work together.

The gain is clear dependencies. You can load one component on its own, and the build can remove what nobody uses.

### Template control flow

```html
@if (orders().length > 0) {
  @for (order of orders(); track order.id) {
    <app-order-row [order]="order" (selected)="open($event)" />
  }
} @else {
  <p>No orders yet</p>
}
```

`@if`, `@for` and `@switch` replaced `*ngIf`, `*ngFor` and `*ngSwitch`, which have been deprecated since Angular 20.

**`track` is required in `@for`.** Angular uses it to match old rows with new ones. With a stable ID, it moves and reuses rows. If you track the index in a list that changes order, typed text or focus can end up on the wrong row.

### Lifecycle

| Hook | Use it for |
| --- | --- |
| Constructor and field setup | `inject()`, signals and effects |
| `ngOnChanges` | Reacting to decorator inputs. With signal inputs, use `computed`. |
| `ngOnInit` | Work that needs the first input values |
| `afterNextRender` | Measuring the DOM or starting a browser library |
| `ngOnDestroy` or `DestroyRef` | Cleaning up |

Inputs aren't set yet in the constructor. That is the usual reason for "why is my input undefined?"

### Content projection

`<ng-content>` shows what the parent places between the component's tags. Use it for cards, dialogs and layouts, instead of adding ten inputs for every variation.

### Pipes

A pure pipe runs only when its input reference changes. An impure pipe runs on every check, which can be thousands of times. For filtering or sorting a list, a `computed` signal is usually better than a pipe.

**Say this:** "I track by a stable ID, because the index changes meaning as soon as the list is sorted or an item is removed."

## 3. Signals

**Depth L3 · Priority P1**

A signal is a value that knows who reads it. When it changes, Angular knows exactly what depends on it.

```ts
@Component({
  selector: 'app-cart',
  template: `
    <button (click)="add()">Add</button>
    <p>{{ count() }} items, total {{ total() }}</p>
  `,
})
export class Cart {
  protected readonly items = signal<CartItem[]>([]);
  protected readonly count = computed(() => this.items().length);
  protected readonly total = computed(() =>
    this.items().reduce((sum, item) => sum + item.price * item.quantity, 0));

  add(): void {
    this.items.update(items => [...items, { price: 100, quantity: 1 }]);
  }
}
```

### Which one do I need?

| Need | Use |
| --- | --- |
| A value I change | `signal` |
| A value worked out from others | `computed` |
| A value that resets when another changes, but the user can edit | `linkedSignal` |
| Data loaded from a server | `httpResource` or `resource` |
| Telling something outside Angular | `effect` |

### How it works

- **`computed` is lazy and cached.** It runs when first read, and again only after something it read has changed.
- **Dependencies are found while it runs.** If an `if` skips a signal, that signal isn't a dependency this time.
- **Only synchronous reads count.** A signal read after an `await` isn't tracked. Read it before.
- **Changes are compared with `Object.is`.** Changing an array in place keeps the same reference, so nobody is told.

```ts
this.items().push(item);                     // wrong: the screen doesn't update
this.items.update(items => [...items, item]); // right: a new array
```

### Don't use effect to copy state

```ts
// Avoid: extra work, and the total is wrong until the effect runs
effect(() => this.total.set(this.price() * this.quantity()));

// Prefer: always correct
total = computed(() => this.price() * this.quantity());
```

Good uses of `effect` are saving to local storage, updating a chart library or sending analytics. An effect runs later, not at the moment the signal changes. Use `untracked` to read a signal without depending on it.

**Say this:** "If I can calculate it, it's a computed. I use an effect only when something outside Angular has to know."

## 4. Change detection

**Depth L3 · Priority P1**

Change detection is how Angular decides what to update on the screen. The important question is how it knows that something changed.

![Signals tell Angular what changed, so it checks less](images/angular-change-detection.svg)

*Both end with the same small DOM update. The difference is how much is checked to get there.*

### What changed between versions

| | Before | Now |
| --- | --- | --- |
| What starts a check | Zone.js, after any async event | Signals, events, `async` pipe, `markForCheck` (default from 21) |
| Default strategy | Check always, then named `Default` | `OnPush` (default from 22) |
| The old strategy's name | `Default` | `Eager` |

In an older app, OnPush was something you added. In Angular 22, it is what you get. `ng update` adds `Eager` to existing components, so upgrading doesn't change how they behave.

### When is an OnPush component checked?

1. An input receives a new value or reference.
2. An event is handled in it or in one of its children.
3. A signal read in its template changes.
4. The `async` pipe emits, or code calls `markForCheck()`.

### Why the screen didn't update

| Cause | Fix |
| --- | --- |
| An object or array was changed in place | Create a new one |
| A normal field was set in a timer, promise or subscription | Make it a signal |
| A third-party callback changed plain data | Set a signal, or call `markForCheck()` |

This is the most common bug when a team moves to OnPush or zoneless. Zone.js used to hide it by checking everything after every async event.

### ExpressionChangedAfterItHasBeenChecked

In development, Angular checks bindings a second time. This error means a value changed during the check itself, often because a child changed the parent's data in a lifecycle hook. Wrapping it in `setTimeout` hides the problem. The fix is to derive the value or to move the change earlier.

### NgZone in older apps

With Zone.js, a `mousemove` handler or a chart animation can cause hundreds of checks a second. `NgZone.runOutsideAngular()` avoids that. In a zoneless app you don't need it.

**Say this:** "Zone.js knows that something happened. Signals know what changed. That is why signals let Angular check so much less."

## 5. RxJS

**Depth L3 · Priority P1**

RxJS handles events over time: typing, sockets, retries and cancelling. The senior skill is choosing the right operator and knowing what happens on an error.

### The flattening operators

![The four flattening operators differ in what they do when busy](images/angular-flattening.svg)

*Each one answers the same question: a new value arrived while the last request is still running. What now?*

| Operator | Use it for | The wrong choice causes |
| --- | --- | --- |
| `switchMap` | Search, loading by route ID | Used for saves, it can drop the user's change |
| `concatMap` | Saves that must stay in order | One slow call delays all the others |
| `mergeMap` | Independent calls. Add a limit. | Replies can arrive in the wrong order |
| `exhaustMap` | Login, payment, refresh | A real second request is ignored |

`switchMap` cancels the browser's request, not the work on the server. A save may already have happened.

### A search box

```ts
@Component({
  selector: 'app-search',
  template: `
    <input #box (input)="term.next(box.value)" aria-label="Search products" />
    @for (product of results(); track product.id) {
      <p>{{ product.name }}</p>
    }
  `,
})
export class Search {
  private readonly api = inject(ProductApi);
  protected readonly term = new Subject<string>();

  protected readonly results = toSignal(
    this.term.pipe(
      map(text => text.trim()),
      debounceTime(300),
      distinctUntilChanged(),
      switchMap(text => text.length < 2
        ? of([])
        : this.api.search(text).pipe(
            catchError(() => of([])), // inside, so the search box keeps working
          )),
    ),
    { initialValue: [] as Product[] },
  );
}
```

**Where `catchError` goes matters.** An error ends a stream. If you catch it at the outer level, the first failed request ends the search box for good. Catch it inside `switchMap`, and only that request ends. In a real app, also show the user that the search failed.

### Subscriptions and leaks

- `toSignal` and the `async` pipe unsubscribe for you.
- For anything else, add `takeUntilDestroyed()` as the last operator.
- A single `HttpClient` call completes by itself. But if the user leaves first, its callback still runs unless you cancel it.
- Avoid a `subscribe` inside a `subscribe`. Use a flattening operator.

### Cold, hot and shared

An `HttpClient` call is **cold**. Each subscriber sends a new request, so two `async` pipes on the same stream make two calls. A `Subject` is **hot**: it sends to whoever is listening now.

| Type | A new subscriber gets |
| --- | --- |
| `Subject` | Only later values |
| `BehaviorSubject` | The latest value, then later ones |
| `ReplaySubject(n)` | The last n values, then later ones |

To share one request, use `shareReplay({ bufferSize: 1, refCount: true })`. Without `refCount`, a long-running stream can stay open after everyone has left.

### Combining streams

- **`forkJoin`** waits for all to complete and gives the last values. Use it for several HTTP calls. If one fails, all fail.
- **`combineLatest`** emits when any changes, once each has emitted. Use it for filters.
- **`withLatestFrom`** takes the current value of another stream when the main one emits.

### Signals or RxJS?

| Signals | RxJS |
| --- | --- |
| State: what is true now | Events: what happens over time |
| Always has a value | May have no value yet |
| Forms, selected items, totals | Debounce, retry, cancel, web sockets |

They work together. Let RxJS handle the timing, then use `toSignal` to show the result. Since Angular 22, `httpResource` covers many simple loading cases without RxJS:

```ts
readonly id = input.required<number>();
readonly product = httpResource<Product>(() => `/api/products/${this.id()}`);
```

It sends the request again when `id` changes and cancels the old one. Use it to read data only. Keep `HttpClient` for saving.

**Say this:** "I choose the operator by asking what should happen to the request that is already running: cancel it, queue it, run both, or ignore the new one."

## 6. Services and dependency injection

**Depth L2 · Priority P1**

Angular looks for a service in the component first, then in its parents, and then in the application. Where you provide it decides how many copies exist.

| Provided in | Copies | Use it for |
| --- | --- | --- |
| `providedIn: 'root'` | One per app | API clients, the current user |
| A lazy route's `providers` | One for that part of the app | Feature state |
| A component's `providers` | One per component instance | State for one widget or wizard |

**A common bug:** someone adds a root service to a component's `providers` to fix an error. The component now has its own private copy, and its data no longer matches the rest of the app.

- **`inject()`** or the constructor? Both work. `inject()` also works in functions such as guards, and it makes inheritance simpler. Call it while the object is being created, not later in a click handler.
- **`InjectionToken`** is for values that aren't classes, such as configuration. Interfaces don't exist at run time, so you can't inject by interface.
- **Unused root services** can be left out of the bundle.
- **`@Service()`** in Angular 22 is a shorter form of `@Injectable({ providedIn: 'root' })`. You'll still see the longer one in most code.

**Say this:** "Where I provide a service is a decision about how long its state lives and who shares it."

## 7. Communication and forms

**Depth L2 · Priority P2**

### Between components

| Situation | Use |
| --- | --- |
| Parent to child | `input()` |
| Child to parent | `output()` |
| Both ways, for form-like controls | `model()` |
| Parent calls a child method | `viewChild()`, rarely |
| Far apart in the tree | A service with signals |
| Should survive a refresh or be shared | The URL |

```ts
@Component({
  selector: 'app-quantity',
  template: `
    <button (click)="value.set(value() - 1)" [disabled]="value() <= min()">Less</button>
    {{ value() }}
    <button (click)="value.set(value() + 1)">More</button>
  `,
})
export class Quantity {
  readonly min = input(1);
  readonly value = model.required<number>();
}
```

The parent writes `<app-quantity [(value)]="quantity" />`. In older code, you'll see `@Input()` and `@Output()` for the same job.

Never change an object you received as an input. The parent owns it. Send an event instead.

### Three kinds of forms

| | Template-driven | Reactive | Signal forms |
| --- | --- | --- | --- |
| Where the rules live | In the template | In a `FormGroup` | In a schema, next to a signal |
| Good for | Very small forms | Large existing apps | New apps that use signals |
| Status | Supported | Supported | Stable from Angular 22 |

```ts
@Component({
  selector: 'app-signup',
  imports: [FormField],
  template: `
    <form (submit)="save($event)">
      <label>Email <input type="email" [formField]="signup.email" /></label>
      @if (signup.email().touched() && signup.email().invalid()) {
        <p role="alert">{{ signup.email().errors()[0].message }}</p>
      }
      <button [disabled]="signup().invalid()">Create account</button>
    </form>
  `,
})
export class Signup {
  protected readonly data = signal({ email: '' });
  protected readonly signup = form(this.data, path => {
    required(path.email, { message: 'Enter your email' });
    email(path.email, { message: 'Enter a valid email' });
  });

  save(event: Event): void {
    event.preventDefault();
    if (this.signup().valid()) {
      // send this.data()
    }
  }
}
```

- To build your own control for reactive or template-driven forms, implement `ControlValueAccessor`.
- Debounce a validator that calls the server, or it runs on every key press.
- Browser validation helps the user. The server must check everything again.

**Say this:** "I wouldn't rewrite working reactive forms. For a new Angular 22 app that already uses signals, I'd start with signal forms."

## 8. Routing and HTTP

**Depth L2 · Priority P1**

### Lazy routes and guards

```ts
export const routes: Routes = [
  { path: '', loadComponent: () => import('./home').then(m => m.Home) },
  {
    path: 'admin',
    canMatch: [signedInGuard],
    loadChildren: () => import('./admin.routes').then(m => m.adminRoutes),
  },
  { path: '**', loadComponent: () => import('./not-found').then(m => m.NotFound) },
];
```

```ts
export const signedInGuard: CanMatchFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  return auth.isSignedIn() ? true : router.parseUrl('/login');
};
```

| Guard | Question it answers |
| --- | --- |
| `canMatch` | Does this route exist for this user? It also stops the code from loading. |
| `canActivate` | May the user open it? |
| `canDeactivate` | May the user leave, with unsaved changes? |

- Return a `UrlTree` to redirect. Don't call `navigate` and then return `false`.
- **A guard isn't security.** Anyone can change code in their own browser. The API must check every request.
- `canLoad` and class-based guards are old. Use `canMatch` and functions.
- With `withComponentInputBinding()`, a route parameter such as `:id` arrives as a normal input.
- Reading `route.snapshot` once is a classic bug. Going from `/orders/1` to `/orders/2` reuses the component, so the old value stays.
- Put filters, page number and sort order in the URL, so refresh, back and shared links work.

### Interceptors

An interceptor is one place for things every request needs: a token, a trace header or error handling.

```ts
export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  const token = auth.token();
  const isOurApi = request.url.startsWith('/api/');

  const outgoing = token && isOurApi
    ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : request;

  return next(outgoing);
};
```

- **Send the token only to your own API.** Without that check, it also goes to every third-party address you call.
- Requests can't be changed, so `clone` them.
- They run in the order you list them, and responses come back in reverse.
- **Refreshing a token:** when ten calls get a 401 together, only one should refresh. The others wait for that result, then retry once.
- Retry only GET requests, and only for temporary errors.

**Say this:** "Guards decide what the user sees. Only the server decides what the user may do."

## 9. State and architecture

**Depth L2 · Priority P1**

Most state problems come from keeping the same data in two places. Choose one owner for each piece of data, and calculate the rest.

### Where should state live?

| Kind of state | Keep it in |
| --- | --- |
| Open menu, typed text | The component |
| Filters, page, selected tab | The URL |
| Shared by one feature | A service with signals |
| Data that belongs to the server | A resource or a caching layer |
| Complex, shared, many events | A store such as NgRx |

```ts
@Injectable({ providedIn: 'root' })
export class CartStore {
  private readonly _items = signal<readonly CartItem[]>([]);

  readonly items = this._items.asReadonly();
  readonly total = computed(() =>
    this._items().reduce((sum, item) => sum + item.price * item.quantity, 0));

  add(item: CartItem): void {
    this._items.update(items => [...items, item]);
  }

  clear(): void {
    this._items.set([]);
  }
}
```

The writable signal stays private, so there is one place to look when the data is wrong.

**When is NgRx worth it?** When many screens change the same state, when you need a history of what happened, or when a large team needs one strict pattern. The cost is more files and more to learn. For a simple CRUD app, a signal service is enough. NgRx also offers a lighter SignalStore.

### Structuring a large app

- **Group by feature,** not by type. `orders/` holds its components, services and routes. Avoid one huge `shared` folder.
- **Control dependencies.** Features may use shared code but not each other. Enforce this with a lint rule, because a document won't.
- **Separate the jobs.** Page components load data. Presentational components receive inputs and send events, which makes them easy to test and reuse.
- **Avoid large barrel files** (`index.ts`). They can pull extra code into a bundle.

### Micro front ends

Several teams build and release parts of one page separately. The reason is team independence, not technology.

| You gain | You pay |
| --- | --- |
| Separate releases | Shared versions of Angular must stay compatible |
| Clear ownership | Larger downloads and slower first load |
| Parts can be replaced one by one | Harder testing, and a design that drifts apart |

With one or two teams, a well-structured single app with lazy routes is better. Module Federation and Native Federation are the common tools if you do need it.

**Say this:** "I start with local state, move it up only when two places need it, and add a store when I can name the problem it solves."

## 10. Performance

**Depth L2 · Priority P1**

There are two separate problems: **slow to load** and **slow to use**. Find out which one you have before you change anything.

| Measure | What it tells you | Good |
| --- | --- | --- |
| LCP | When the main content appears | 2.5 seconds or less |
| INP | How fast the page reacts to clicks and keys | 200 ms or less |
| CLS | How much the page jumps around | 0.1 or less |

Test on a mid-range phone with a slow network. Your own laptop hides the problem.

### Slow to load

1. Look at the bundle first. A source-map view often shows one library taking a third of it.
2. Load routes lazily, and defer heavy parts of a page:

```html
@defer (on viewport; prefetch on idle) {
  <app-sales-chart [data]="sales()" />
} @placeholder {
  <div class="chart-space">Chart loads when you scroll here</div>
} @loading (after 100ms; minimum 300ms) {
  <app-spinner />
} @error {
  <p>The chart could not be loaded.</p>
}
```

3. Use `NgOptimizedImage`, and mark the main image with `priority`.
4. Set size budgets in the build, so a pull request fails when the bundle grows too much.

Don't defer what the user sees first, because it makes the page jump. Give the placeholder the same height as the real content. `@defer` splits only standalone components that aren't used elsewhere in the same file.

### Slow to use

| Symptom | Likely cause | Fix |
| --- | --- | --- |
| Typing feels slow | Too much is checked, or a method in the template does heavy work | OnPush, signals, `computed` |
| A long list is slow | Thousands of DOM nodes | Paging or virtual scrolling |
| The list flickers on refresh | A poor `track` value | Track by ID |
| The page freezes for a second | Heavy calculation on the main thread | Web worker, or do it on the server |
| It gets slower over time | Subscriptions or listeners not removed | Find them with a heap snapshot |

A method call in a template runs on every check. For a cheap one that's fine. For filtering 5,000 rows it isn't. Reading a signal or a `computed` is cheap.

Use the Angular DevTools profiler to see which components are checked and why.

### Server rendering and hydration

The server sends ready HTML, so content appears sooner and search engines can read it. **Hydration** then connects the browser code to that HTML instead of drawing it again.

- Good for public pages such as shops and news. An internal tool behind a login gains little.
- `window` and `localStorage` don't exist on the server. Use `afterNextRender` for browser-only work.
- State shared between requests on the server is dangerous. One user could see another's data.

**Say this:** "I ask whether it's slow to load or slow to use, because the fixes are completely different."

## 11. Security, testing and upgrades

**Depth L2 · Priority P1 for security, P2 for the rest**

### Security

- **XSS:** Angular treats every value in a template as untrusted and cleans it. You lose that protection with `bypassSecurityTrustHtml`, or when you write to `nativeElement.innerHTML` yourself. Never use either with data from a user.
- **Everything in the bundle is public.** That includes API keys in `environment.ts`. Secrets belong on the server.
- **Tokens:** a script injected into the page can read `localStorage`. An `HttpOnly` cookie can't be read by scripts, but it needs CSRF protection.
- **CSRF:** `HttpClient` can send the `XSRF-TOKEN` cookie back as a header on requests that change data. The server must create the cookie and check the header.
- **Content Security Policy** is a second wall if something gets through.
- **Don't hash passwords in the browser** as a replacement for HTTPS. The hash simply becomes the password. Send it over HTTPS, and hash it properly on the server.
- **Dependencies:** most of your bundle was written by others. Keep a lock file, and check for known problems in the pipeline.

### Accessibility

Use real `<button>`, `<a>` and `<label>` elements before you add ARIA. Make everything work with the keyboard. After a route change, move focus to the new content. In many countries this is a legal requirement for public sites.

### Testing

| Kind | What it proves |
| --- | --- |
| Plain unit test | Logic in services and functions, with no Angular needed |
| Component test | What the user sees after a click or an input change |
| End-to-end test | The few flows that earn money, in a real browser |

```ts
describe('CartStore', () => {
  it('adds up the total', () => {
    const store = TestBed.inject(CartStore);

    store.add({ price: 100, quantity: 2 });
    store.add({ price: 50, quantity: 1 });

    expect(store.total()).toBe(250);
  });
});
```

- Test what the user sees, not private methods. Then you can change the code without rewriting tests.
- In zoneless tests, prefer `await fixture.whenStable()` to calling `detectChanges()` many times.
- Use `HttpTestingController` to fake replies.
- New projects use Vitest. Older ones use Karma and Jasmine.

### Upgrading an old application

| Version | Support |
| --- | --- |
| 22 | Active until June 2027, then long-term support until June 2028 |
| 21 | Long-term support until June 2027 |
| 20 and older | No longer supported |

1. Upgrade one major version at a time with `ng update`, and release each step.
2. Get tests around the most important flows first.
3. Then modernize with Angular's own migration tools: standalone components, the new control flow, `inject()` and signal inputs.
4. Move to OnPush, then zoneless, feature by feature. This is where hidden bugs appear, such as arrays changed in place.
5. Mix this with normal feature work. Nobody approves six months of "no visible change".

**Say this:** "I upgrade in small released steps, and I link the work to something the business feels: security support, load time or speed of delivery."

## 12. What a senior interviewer listens for

At 10+ years, the definition only gets you to the next question. A strong answer says how it works, what it costs, what you'd choose by default, and when it mattered in production.

| Topic | An average answer | What they're waiting to hear |
| --- | --- | --- |
| Change detection | "OnPush is faster" | What triggers a check, and why a changed array doesn't |
| Signals | "They replace RxJS" | State against events, and how you use both |
| `effect` | "It runs when a signal changes" | Why `computed` is usually right |
| `switchMap` | "It's for HTTP calls" | Why it's wrong for saving |
| Memory leaks | "Unsubscribe in ngOnDestroy" | `toSignal`, `takeUntilDestroyed`, and how you found a real one |
| State | "We use NgRx" | Why, and when you wouldn't |
| Guards | "They secure the route" | They improve the experience; the server secures the data |
| Performance | "Lazy loading and OnPush" | You measured first, and what the numbers were |
| Micro front ends | "They scale" | A team problem, with a real cost for users |

**If you don't know,** say what you do know and how you'd find out. That sounds more senior than a guess.

**If they use an older version,** answer for theirs first, then say what changed. "In your version 16, OnPush is opt-in. From 22, it's the default."

### How the answer grows with the role

Take one problem: "Our dashboard is slow." Titles vary by company, so treat this as a guide to scope.

| Role | What the answer covers |
| --- | --- |
| Senior | Profiles it, finds a chart redrawing on every check, moves the data to signals, defers what is off screen, and shows before and after numbers |
| Staff | Finds the same causes in other teams' pages, adds size budgets and lint rules, and builds a shared chart component |
| Principal or Architect | Asks which data users really need live, moves heavy work to the server, sets speed targets with the business, and plans the upgrade path |

### Your own examples

Fill these in with real numbers where you can. One true story can answer several questions.

| Prompt | Your example |
| --- | --- |
| A slow page you fixed: before, cause, after | |
| A bug where the screen didn't update, and why | |
| A race condition or a leak in RxJS code | |
| A state or structure decision you made for a team | |
| An upgrade or migration you led | |
| A front-end decision you'd make differently today | |

## 13. Test yourself

Say your answer out loud, then open the question to check. The follow-ups are in the order an interviewer would usually go deeper.

<details>
<summary>You add an item to an array and the screen doesn't update. Why?</summary>

**Answer:** The array was changed in place, so its reference is the same. A signal or an OnPush input sees no change. I create a new array with `update`.

**Follow-up:** It worked before the upgrade. What changed? Zone.js with the old strategy checked everything after each event, so the mistake was hidden.

**Then:** How do you find all such places in a large app? Mark inputs and state as `readonly` arrays, so the compiler reports every `push`.

**Avoid:** Calling `detectChanges()` until it works.

</details>

<details>
<summary>What does this print: a log, a zero timeout, a resolved promise, another log?</summary>

**Answer:** The two logs first, then the promise, then the timeout. Current code runs to the end, then microtasks, then the next task.

**Follow-up:** Where does code after `await` go? It runs as a microtask.

**Then:** Can promises block the page? Yes. A promise chain that never stops adding microtasks prevents drawing and clicks.

**Avoid:** "Timeout zero runs immediately."

</details>

<details>
<summary>A user clicks Pay three times. Which operator do you use?</summary>

**Answer:** `exhaustMap`. It ignores new clicks while the first payment is running.

**Follow-up:** Why not `switchMap`? It cancels the browser's request, but the server may already have charged the card.

**Then:** Is that enough? No. The button should be disabled for the user's sake, and the API needs an idempotency key, because a refresh or a retry can still send it twice.

**Avoid:** Only disabling the button.

</details>

<details>
<summary>The search box stops working after one failed request. What happened?</summary>

**Answer:** The error reached the outer stream and ended it. `catchError` must be inside `switchMap`, around the request.

**Follow-up:** What should the user see? A message that the search failed, with their text still there. An empty list would wrongly say "no results".

**Then:** Would you retry? Once or twice for a temporary error, with a delay. Not for a 400.

**Avoid:** Subscribing again in the error callback.

</details>

<details>
<summary>When would you choose RxJS over signals in a new app?</summary>

**Answer:** When time matters: debouncing, web sockets, retries, cancelling, or combining several event streams. Signals hold the result.

**Follow-up:** How do you connect them? `toSignal` for showing a stream, `toObservable` when a signal should start one.

**Then:** What is a risk with `toObservable`? It sends values later, not at once, and it can skip values between checks.

**Avoid:** "RxJS is dead."

</details>

<details>
<summary>Why is an effect a bad way to calculate a total?</summary>

**Answer:** It runs later, so for a moment the total is wrong. It also hides the relationship and can cause loops. `computed` is always correct and cached.

**Follow-up:** When is an effect right? For local storage, a chart library, focus or logging.

**Then:** A user can edit a field that also resets when another changes. What do you use? `linkedSignal`.

**Avoid:** "Effects are like computed, but you can set things."

</details>

<details>
<summary>Two components use the same service but show different data. Why?</summary>

**Answer:** There are probably two instances. One component, or a lazy route, provides its own copy.

**Follow-up:** How do you confirm it? Look at the injector tree in Angular DevTools, or search for the service in `providers`.

**Then:** When do you want two instances? For a wizard or a widget, where each copy needs its own state.

**Avoid:** Copying data between them to keep them equal.

</details>

<details>
<summary>The first load takes nine seconds on a phone. What do you do?</summary>

**Answer:** Measure on a real phone profile. Look at the bundle, then lazy routes, images, fonts and what the first API call waits for. I fix the largest part first.

**Follow-up:** The bundle is 3 MB. What do you look for? A full icon or chart library, date libraries with all languages, and code for admin screens that most users never open.

**Then:** How do you keep it fast? Budgets in the build, and speed measured from real users.

**Avoid:** Starting with server rendering before looking at the bundle.

</details>

<details>
<summary>Is it safe to hide the admin menu with an *ngIf and a guard?</summary>

**Answer:** For the user's experience, yes. For security, no. All of it runs in the browser, where the user has control.

**Follow-up:** What protects the data? The API checks the user and the record on every request.

**Then:** Can we at least keep the admin code from loading? `canMatch` stops the normal route from loading it, but the files can still be downloaded by someone who knows the address.

**Avoid:** "The route is protected by the guard."

</details>

<details>
<summary>Your team wants NgRx for a new app. How do you decide?</summary>

**Answer:** I ask what problem it solves here. If many screens change the same data and we need a clear history, it's a good fit. If it's mostly forms and lists, a service with signals is less code.

**Follow-up:** Can you start small and move later? Yes, if components only read signals and call methods. Then the inside can change without touching them.

**Then:** Two engineers disagree strongly. What do you do? Build one real feature both ways in a day, compare, decide and write down why.

**Avoid:** Choosing it because the last project had it.

</details>

<details>
<summary>How would you move a large Angular 14 app to the current version?</summary>

**Answer:** One major version at a time, each one released. First I check that the UI library and other packages support each step, because they usually decide the speed.

**Follow-up:** What do you do with the modules? Leave them at first. Convert to standalone components later, feature by feature, using the migration tool.

**Then:** The business asks what it gets. Security support, faster loading and easier hiring. I'd show one measured improvement early.

**Avoid:** Rewriting it in a new framework at the same time.

</details>

<details>
<summary>When would you recommend micro front ends?</summary>

**Answer:** When several teams really block each other's releases, and clear modules with lazy routes haven't solved it.

**Follow-up:** What breaks first? Shared versions, a consistent design and the size of the first load.

**Then:** How do parts talk to each other? As little as possible: the URL, a few browser events and a small agreed contract. Not a shared store.

**Avoid:** "Because we have microservices."

</details>

### Mock interview scenarios

These have no answers on purpose. Give each one 10 minutes out loud: ask your questions first, then state your assumptions.

1. **Live dashboard.** Prices for 2,000 items arrive over a web socket, up to 500 changes a second. Users filter and sort while it runs. Design the data flow and the rendering.
2. **Offline field app.** Engineers fill in long forms on a tablet with poor signal, then sync later. Two people may edit the same job. Design the front end and say what the server must do.
3. **Shared component library.** Six teams copy and change the same buttons, tables and dialogs. You own the solution. What do you build first, and how do you get teams to use it?

## Sources

Most framework facts were checked against Angular's documentation:

- [Signals](https://angular.dev/guide/signals)
- [Resource](https://angular.dev/guide/signals/resource)
- [Zoneless](https://angular.dev/guide/zoneless)
- [Skipping component subtrees](https://angular.dev/best-practices/skipping-subtrees)
- [Hierarchical dependency injection](https://angular.dev/guide/di/hierarchical-dependency-injection)
- [Route guards](https://angular.dev/guide/routing/route-guards)
- [Deferred loading](https://angular.dev/guide/templates/defer)
- [Signal forms](https://angular.dev/guide/forms/signals/overview)
- [Security](https://angular.dev/best-practices/security)
- [Releases and support](https://angular.dev/reference/releases)

**What was tested:** the full code samples were built in a new Angular 22 project, and the two short "wrong and right" snippets were checked by reading. Tests also confirmed the main claims: the `OnPush` default, changed-in-place arrays not reaching the screen, `computed` caching, the four flattening operators, where `catchError` belongs, `track` by index, component providers, signal form messages and the interceptor's address check.

**Still to verify:** points not covered by the pages above, such as the Core Web Vitals limits, micro front end advice and the behaviour of versions before 22, are general engineering knowledge.

Question topics were compared with a published set of [Angular questions for experienced developers](https://www.greatfrontend.com/blog/angular-experienced-interview-questions). The follow-up chains, design advice and "Say this" lines are Claude's own suggestions, not quotes from real interviews.
