# C# From Scratch — Full Curriculum Cheatsheet

_A reference across all 12 lessons, written for a TypeScript/JavaScript developer. Each lesson lists the core ideas, the syntax, the TS contrasts, and the traps that actually bite._

---

## Contents

- [The throughline (read this first)](#the-throughline-read-this-first)
- [Lesson 1 — How C# runs, types, variables](#lesson-1--how-c-runs-types-variables)
- [Lesson 2 — Control flow, methods, parameters](#lesson-2--control-flow-methods-parameters)
- [Lesson 3 — Classes, structs, value vs reference](#lesson-3--classes-structs-value-vs-reference)
- [Lesson 4 — Properties, fields, access modifiers](#lesson-4--properties-fields-access-modifiers)
- [Lesson 5 — Interfaces, inheritance, polymorphism](#lesson-5--interfaces-inheritance-polymorphism)
- [Lesson 6 — Generics](#lesson-6--generics)
- [Lesson 7 — Collections](#lesson-7--collections)
- [Lesson 8 — LINQ](#lesson-8--linq)
- [Lesson 9 — Delegates, lambdas, Func/Action, events](#lesson-9--delegates-lambdas-funcaction-events)
- [Lesson 10 — async / await / Task](#lesson-10--async--await--task)
- [Lesson 11 — Nullable reference types & error handling](#lesson-11--nullable-reference-types--error-handling)
- [Lesson 12 — Records, pattern matching, switch expressions](#lesson-12--records-pattern-matching-switch-expressions)
- [Compiler errors you met (and what they mean)](#compiler-errors-you-met-and-what-they-mean)
- [The "fail-safe vs fail-loud" pairs (one principle)](#the-fail-safe-vs-fail-loud-pairs-one-principle)
- [Naming & convention quick-reference](#naming--convention-quick-reference)

---

## The throughline (read this first)

Three ideas recur in every lesson, in different costumes:

1. **Value vs reference.** Value types (`int`, `struct`) **copy**; reference types (`class`, array, `List`) **share a reference**. This single split governs assignment, parameter passing, `null`, `default`, and record equality.
2. **Types are real at runtime (reified).** Unlike TS, which erases types after compilation, C# keeps them — which is why generics, interfaces, and delegates are inspectable and resolvable at runtime, and why DI works.
3. **Fail loud vs fail safe.** Every API comes in a throwing form (for the _exceptional_) and a graceful form (for the _expected_): `Parse`/`TryParse`, `dict[key]`/`TryGetValue`, `First`/`FirstOrDefault`. Choosing correctly is a recurring design judgment.

---

## Lesson 1 — How C# runs, types, variables

- **Compiles to IL, runs on the CLR; types are real at runtime** (not erased like TS).
- `var` is **static type inference**, not JS's dynamic `var`. `var x = 5` _is_ an `int`, locked at compile time. Identical compiled code to `int x = 5`.

```csharp
int age = 30;          // explicit
var count = 5;         // inferred — still statically an int
long big = 9_000_000_000;
double price = 19.99;  // binary float — rounding errors
decimal money = 19.99m; // base-10, EXACT — use for money. Note the 'm' suffix
bool active = true;
char letter = 'A';     // single quotes = char
string name = "Nuel";  // double quotes = string
```

**Value vs reference (the foundation):**

```csharp
int a = 1; int b = a; b = 99;   // a is STILL 1 — value copied
int[] x = {1,2,3}; int[] y = x; y[0] = 99;  // x[0] is ALSO 99 — reference shared
```

**Traps**

- **Use `decimal` for money, never `double`.** `0.1 + 0.2 != 0.3` in `double` (prints `0.30000000000000004`). Never use `==` on floating point.
- A bare decimal literal (`0.30`) is a `double`; with `decimal` you must suffix every literal with `m`. Mixing `decimal` and `double` won't compile (`CS0664`, `CS0019`).

---

## Lesson 2 — Control flow, methods, parameters

- **Conditions must be a real `bool` — no truthiness.** `if (5)`, `if ("")`, `if (list)` all fail to compile. Write `if (list.Count > 0)`.
- **`switch` forbids silent fall-through.** Every non-empty case must end with `break`/`return` (`CS0163`). Empty cases may stack.
- **Methods: return type first** (`int Add(...)`), `void` for nothing, `=>` for one-liners.

```csharp
if (score >= 70) { } else if (score >= 60) { } else { }
string r = score >= 60 ? "pass" : "fail";   // ternary, like JS

int Add(int a, int b) => a + b;             // expression-bodied
void Log(string m) => Console.WriteLine(m);

foreach (var item in collection) { }        // = JS for...of
```

**Parameters pass BY VALUE** (a copy). Combined with value/reference:

- Value type param → method gets a copy; caller unaffected.
- Reference type param → method gets a _copy of the reference_ → **mutating the object leaks out**, but **reassigning the parameter does not**.

```csharp
void Mess(List<int> list) {
    list.Add(99);            // MUTATES shared object — caller sees it
    list = new List<int>();  // REASSIGNS local copy — caller does NOT see it
}
ref int x   // ref = parameter is an ALIAS for caller's variable
out int n   // out = method MUST assign it; flows back to caller
```

**The `out`/`Try` pattern** (appears everywhere — `TryParse`, `TryGetValue`):

```csharp
if (int.TryParse(input, out int n)) Use(n);   // bool "did it work?" + value via out — no exception
else HandleBadInput();
```

Plus: default/optional params (`void Greet(string name = "friend")`), named args (`Greet(name: "Nuel")`), overloading (same name, different param types).

---

## Lesson 3 — Classes, structs, value vs reference

**The keyword decides the copy semantics.**

```csharp
class Person {                    // REFERENCE type
    public string Name { get; set; }
    public int Age { get; set; }
    public Person(string name, int age) { Name = name; Age = age; }
    public void Greet() => Console.WriteLine($"Hi {Name}");
}

struct Coordinate {               // VALUE type
    public int X; public int Y;
    public Coordinate(int x, int y) { X = x; Y = y; }
}
```

|                                 | `class` (reference)                          | `struct` (value)                             |
| ------------------------------- | -------------------------------------------- | -------------------------------------------- |
| `b = a` copies                  | the reference (shared object)                | the whole value (independent copy)           |
| Mutating copy affects original? | **yes**                                      | **no**                                       |
| Can be `null`?                  | **yes** → `NullReferenceException` (runtime) | **no** → `CS0037` (compile error)            |
| Use for                         | entities, services, DTOs, EF entities        | small value-like data (point, colour, money) |

- **Assignment and parameter-passing are the same operation** — both copy what's in the variable (a reference for classes, the whole value for structs).
- `null` belongs to reference types only. Dereferencing null → `NullReferenceException` (the most common C# runtime crash; compiler often warns first with `CS8602`).
- `int`, `double`, `bool`, `decimal`, `DateTime`, `Guid` are all structs — that's _why_ they copy.
- **Default to `class`.** Use `struct` only for small, immutable, value-like things (~≤16 bytes).

---

## Lesson 4 — Properties, fields, access modifiers

**Never ship public fields — default to auto-properties.**

```csharp
public string Name { get; set; }              // auto-property (the {get;set;} you write in DTOs)

private decimal _price;                         // full form with backing field + logic
public decimal Price {
    get { return _price; }
    set {
        if (value < 0) throw new ArgumentException("...");  // 'value' = the assigned value
        _price = value;                          // validation makes invalid objects impossible
    }
}
```

**Mutation-control ladder** (most open → most locked):

```csharp
{ get; set; }          // anyone reads, anyone writes
{ get; private set; }  // anyone reads; only THIS class writes (force mutation through methods)
{ get; init; }         // anyone writes — but ONLY during construction; frozen after
{ get; }  /  X => ...  // read-only / computed (no setter)

public string FullName => $"{First} {Last}";   // computed get-only — derived, never stored
public required string Name { get; set; }        // caller MUST set it (kills CS8618 warning)
private readonly DateTime _at = DateTime.UtcNow; // field assignable only in ctor/declaration
```

**Access modifiers (REAL at runtime, unlike TS):** `public` (all), `private` (this class — _the default_), `protected` (this + derived), `internal` (this assembly/project).

**Principles:** put invariants in setters (fail fast at the boundary); `private set`/`init` remove the bypass; compute don't store; `init` gives cheap immutability.

---

## Lesson 5 — Interfaces, inheritance, polymorphism

```csharp
interface IShape { double Area(); }              // contract — what, never how. Convention: I-prefix
class Circle : IShape {                           // MUST implement every member (else CS0535)
    public double Radius { get; set; }
    public double Area() => Math.PI * Radius * Radius;
}
```

- **Interfaces are NOMINAL** — a type is an `IShape` only if it _declares_ `: IShape`. Right shape isn't enough (opposite of TS's structural typing). → `CS0266` if you forget.
- **Interfaces are real at runtime** — you can type variables as them, check `is`, and let DI resolve them.
- **Single class inheritance, many interfaces.** `: base(...)` calls the parent ctor (runs _before_ the derived body).

**`virtual`/`override` are mandatory and explicit** (stricter than TS, where everything is overridable):

```csharp
class Animal { public virtual void Speak() => Console.WriteLine("..."); }  // virtual = "may override"
class Dog : Animal { public override void Speak() => Console.WriteLine("Woof"); }  // override = "I replace"
```

Miss `virtual` → can't override (`CS0506`). Miss `override` → method _hiding_ (`CS0108`, usually a bug).

**`abstract`** — base that can't be instantiated; abstract members children _must_ implement. (Interface = "_can do_ X"; abstract class = "_is a kind of_ X with shared guts".)

**Polymorphism — the payoff:**

```csharp
Animal a = new Dog();   // declared type Animal, actual object Dog
a.Speak();              // prints "Woof" — virtual dispatch picks the ACTUAL type's method
```

> **Declared type gates what you can call; actual object decides which implementation runs.**

Code against an abstraction → extend by adding types, never editing logic (Open/Closed). **This is exactly how ASP.NET Core DI works:** depend on `IUserRepository`, the container injects the concrete type at runtime.

---

## Lesson 6 — Generics

**Write once, work for any type, fully type-safe — no `object`, no casting, no boxing.**

```csharp
class Box<T> { public T Value { get; set; } }     // T = type parameter
Box<string> b = new() { Value = "hi" };
b.Value = 42;   // COMPILE error (CS0029) — not a runtime crash. That's the whole point.

T Swap<T>(ref T a, ref T b) { ... }               // generic METHOD; T inferred from args
default(T)   // T's default — null for reference types, zeroed for value types (the split again)
```

- **C# generics are REIFIED** (real at runtime — opposite of TS erasure): `typeof(T)` works; `List<int>` ≠ `List<string>` at runtime; enables no-boxing + DI resolution.
- **Constraints narrow which types are allowed but WIDEN what you can do with `T`:**

```csharp
void PrintArea<T>(T shape) where T : IShape   // now shape.Area() is legal — constraint = proof
    => Console.WriteLine(shape.Area());
// remove the constraint → CS1061: T has no Area() (compiler knows nothing about an unconstrained T)

where T : class      // reference type
where T : struct     // value type
where T : new()      // has a parameterless ctor
where T : SomeBase   // derives from a base
where T : IFoo       // implements an interface
// order if stacked: class/struct, base, interfaces, new()
```

> A generic can only call members the compiler can _prove_ `T` has. No constraint → only universal `object` members. Interface constraint → everything that interface declares.

`List<T>`, `Dictionary<K,V>`, `Task<T>`, `IEnumerable<T>`, EF's `DbSet<TEntity>` — all generics.

---

## Lesson 7 — Collections

**Pick by access pattern.** All generic, all type-safe, all `IEnumerable<T>`.

```csharp
List<int> list = new() {1,2,3};   list.Add(4); list[0]; list.Count;    // ordered, indexed
int[] arr = {1,2,3};   arr.Length;                                      // fixed size
Dictionary<string,int> d = new() { ["Nuel"] = 30 };                     // key→value
HashSet<string> set = new();   set.Add("a");                            // unique, fast membership
Queue<T> q;  q.Enqueue(x); q.Dequeue();   // FIFO
Stack<T> s;  s.Push(x);    s.Pop();        // LIFO
```

**Traps**

- **`.Count` for collections, `.Length` for arrays AND strings.** (Inconsistent; memorise it.)
- **Reading a missing `Dictionary` key THROWS `KeyNotFoundException`** (not JS's `undefined`). Use `TryGetValue` (the lesson-2 `out` pattern) for keys that might be absent — _especially untrusted input_.
- Dictionary indexer is **upsert** (`d[k]=v` adds-or-overwrites); **`.Add` throws on duplicate**.
- `HashSet.Add` returns a `bool` ("was it new?"); duplicates silently ignored.

**Performance (the headline):**

| Operation                             | `List`                 | `HashSet` / `Dictionary` |
| ------------------------------------- | ---------------------- | ------------------------ |
| Membership (`Contains`/`ContainsKey`) | **O(n)** — linear scan | **O(1)** — hash + bucket |

For repeated "does it contain X?" checks (denylists, allowlists, "seen before?"), use `HashSet`/`Dictionary` — a 1000×+ difference at scale. A `List`-backed denylist is a soft DoS vector. (Trade-off: hash collections give up ordering/indexing for O(1) lookup.)

```csharp
if (dict.TryGetValue(key, out int val)) Use(val); else NotFound();   // safe read
foreach (var (k, v) in dict) { }                                      // deconstruct entries
```

---

## Lesson 8 — LINQ

C#'s `.filter`/`.map`/`.sort`, on every `IEnumerable<T>`. Use **method syntax**.

```csharp
people.Where(p => p.Age >= 18)        // .filter — keeps element type
      .Select(p => p.Name)            // .map    — CHANGES element type (Person → string)
      .OrderBy(p => p.Name)           // .sort asc  (OrderByDescending for desc; ThenBy for tiebreak)
      .ToList();                       // materialize — runs the query NOW, freezes result
```

| LINQ                                     | JS                          |
| ---------------------------------------- | --------------------------- |
| `Where` / `Select` / `OrderBy`           | `filter` / `map` / `sort`   |
| `Any` / `All` / `Count`                  | `some` / `every` / count    |
| `Sum`/`Max`/`Min`/`Average`              | reduce variants             |
| `First` / `FirstOrDefault`               | `find` (but `First` THROWS) |
| `GroupBy` / `Distinct` / `Take` / `Skip` | — / dedupe / slice          |

- **LINQ never mutates the source** — every operator returns a _new_ sequence (unlike JS `.sort()` which mutates in place). A safety property.
- **`First` throws on no match (`InvalidOperationException`); `FirstOrDefault` returns `default`/`null`.** For reference types that `null` is a `NullReferenceException` waiting at the next line — _check it_. (`Single` enforces "exactly one".)

**Deferred execution (THE big concept):**

```csharp
var q = numbers.Where(n => n > 1);   // a RECIPE — nothing runs yet
numbers.Add(4);                       // mutate source AFTER defining query
foreach (var n in q) ...              // RUNS NOW — sees the 4! prints 2,3,4
```

- Sequence-returning operators (`Where`, `Select`, `OrderBy`) are **lazy**. Value-returning ones (`Any`, `Count`, `First`, `ToList`, `Sum`) **execute immediately** and trigger the chain.
- **Materialize with `.ToList()` once** to run-now-and-freeze. Avoids the source-changed bug and double-enumeration.
- **On EF Core:** the chain compiles to **SQL** run at materialization. Double-enumeration = double DB round-trips. Filter in the DB, materialize, then process in memory. LINQ generates **parameterized (injection-safe) SQL**.

---

## Lesson 9 — Delegates, lambdas, Func/Action, events

**A delegate is a TYPE for a function** — behaviour as a value you store/pass/return.

```csharp
Func<int, bool> isPos = n => n > 0;     // Func: LAST <> slot = return type; rest = params
Func<int, int, int> add = (a,b) => a+b; // two ints in, int out
Action<string> log = m => Console.WriteLine(m);  // Action: returns void; all slots = params
Action sayHi = () => Console.WriteLine("hi");
```

> **`Func` if it returns a value; `Action` if it returns void.** You'll rarely write a custom `delegate`.

**This is what LINQ is** — higher-order methods that take a `Func`:

```csharp
List<T> MyFilter<T>(List<T> items, Func<T,bool> predicate) {   // = a slice of Where
    var r = new List<T>();
    foreach (var i in items) if (predicate(i)) r.Add(i);       // CALL the passed-in behaviour
    return r;
}
people.Where(IsAdult);   // method group — pass a named method by name, NO parens
```

- Lambdas = JS arrow functions (expression- or statement-bodied). **Closures** capture surrounding variables, like JS.
- **Multicast:** `+=` adds a handler, `=` _replaces and wipes all_, `-=` removes. Calling invokes all in order.

**Events — multicast delegates locked down for safe publish/subscribe:**

```csharp
class Button {
    public event Action<string> Clicked;            // outsiders may ONLY += / -=
    public void Press() => Clicked?.Invoke("pressed"); // only this class can RAISE; ?.Invoke = null-safe
}
button.Clicked += msg => Console.WriteLine(msg);    // subscribe
```

- `event` keyword stops outside code overwriting the subscriber list or firing it dishonestly (encapsulation for pub/sub).
- A zero-subscriber event is **`null`** — always raise with **`?.Invoke(...)`**.
- `async void` event handlers are the one legitimate `async void`.
- (Real codebases use `EventHandler<TEventArgs>` by convention; `Action<>` is fine to learn with.)

**ASP.NET Core is built on delegates:** middleware chains, minimal-API handlers (`app.MapGet("/", () => ...)`), DI factories — all `Func`s.

---

## Lesson 10 — async / await / Task

**Async in C# = "don't waste a thread while waiting on I/O"** — scalability under load, not parallelism. (Different _why_ from JS's single-thread survival; same syntax.)

```csharp
async Task<int> GetCountAsync() {
    var users = await dbContext.Users.ToListAsync();  // await UNWRAPS the Task<List<User>>
    return users.Count;                                // return bare int — machine WRAPS it in Task<int>
}
int n = await GetCountAsync();   // await unwraps → n is int (not Task<int>)
```

- `Task<T>` ≈ `Promise<T>`; `Task` ≈ `Promise<void>`. **`async` wraps, `await` unwraps** (inverse operations).
- Tasks are **hot** (already running when created — unlike lazy LINQ). The thread is **released** during `await`, not blocked. The resuming thread may differ from the starting one.
- **Async is contagious** — let it propagate to the top (controller / minimal-API handler). `Async` suffix by convention.
- `Task.Delay(ms)` = async wait (no thread parked). `Thread.Sleep(ms)` = blocks a thread (the wasteful thing async avoids).

**Traps**

- **Never `async void`** (except event handlers): can't be awaited; exceptions escape and crash the process uncatchably. Return `Task`/`Task<T>` — its exceptions surface (catchably) at the `await`.
- **Never `.Result` / `.Wait()`** — deadlock risk (in sync-context environments) and defeats the purpose (blocks a thread). If tempted, make the caller `async` and `await` instead.

**Concurrency — `Task.WhenAll` (= `Promise.all`):**

```csharp
var ta = GetAAsync();  var tb = GetBAsync();        // start both (hot — running concurrently)
var results = await Task.WhenAll(ta, tb);            // total ≈ MAX(a,b), not a+b
```

Only for **independent** ops. Don't share a non-thread-safe `DbContext` across concurrent tasks. (`Task.WhenAny` = `Promise.race`.) `ConfigureAwait(false)` is a library concern — recognise it, don't cargo-cult it into app code.

---

## Lesson 11 — Nullable reference types & error handling

**NRT: make "might be null" visible in the type system.** (This explains every `CS86xx` warning.)

```csharp
string name = "Nuel";   // NON-nullable — promises never null (CS8600 if you assign null)
string? maybe = null;   // nullable — compiler forces a check before use (CS8602 if you don't)
```

- **NRT is COMPILE-TIME warning, not runtime prevention.** `string?` and `string` are the _same_ runtime type (`System.String`); the `?` is metadata the compiler uses to warn.
- **`int?` is different** — it's a real runtime type (`Nullable<int>`) that genuinely lets a value type be null (opts back in from lesson 3's `CS0037`).

**Null-safety operators:**

```csharp
name?.Length            // ?.  null-conditional — null if name is null, no crash (chains too)
name ?? "Anonymous"     // ??  null-coalescing — fallback when null
name ??= "default"      // ??= assign only if currently null
maybe!                  // !   null-forgiving — SILENCES warning without checking (loaded gun)
if (user is not null)   // clean null check; flow analysis makes user.Name safe inside
```

**Exceptions:**

```csharp
try { int r = int.Parse(input); }
catch (FormatException ex) { ... }   // specific FIRST
catch (Exception ex) { ... }          // general LAST (else it swallows everything)
finally { /* always runs — cleanup */ }

throw new ArgumentException("Price cannot be negative");

using var conn = new SqlConnection(cs);   // IDisposable — .Dispose() guaranteed, even on throw
```

> **Exceptions for the _exceptional_, not control flow.** Expected failures (bad input, missing key, no match) → `Try.../`nullable returns (`TryParse`, `TryGetValue`, `FirstOrDefault`). Genuine problems (DB down, corrupt file, broken invariant) → `throw`/`catch`. This unifies every fail-loud-vs-fail-safe pair in the course.

Async tie-in: a `try/catch` around an `await` catches exceptions thrown inside the awaited `async Task` — another reason to never use `async void`.

---

## Lesson 12 — Records, pattern matching, switch expressions

**Records — immutable data in one line, with value equality.**

```csharp
record Person(string Name, int Age);   // init-only props + ctor + value equality + ToString + with + deconstruct

var a = new Person("Nuel", 30);
var b = new Person("Nuel", 30);
a == b;                  // TRUE — records compare by VALUE (a class would be false: by reference)
var older = a with { Age = 31 };   // non-mutating COPY with changes; a is untouched
```

- `record` (class) vs `record struct` — still your value/reference choice; record just adds equality/`ToString`/`with`.
- **Use records for data compared by value** (DTOs, value objects, messages); **classes for entities with identity** (EF entities — two "Nuel"s are different users).

**Pattern matching — test shape + bind in one step:**

```csharp
if (obj is string s) Use(s);              // type pattern — checks AND binds, no cast
if (x is null) / if (x is not null)       // constant / clean null check
if (age is >= 13 and < 20) { }            // relational + combined (and/or/not)
if (person is { Age: >= 18, Name: "Nuel" }) { }   // property pattern
```

**Switch expressions — branching that returns a VALUE:**

```csharp
string label = status switch {
    200 => "OK",
    404 => "Not Found",
    _   => "Unknown"          // _ = default (discard). No break, no fall-through.
};

string Describe(int age) => age switch {
    < 0            => "invalid",
    < 13           => "child",
    >= 13 and < 20 => "teenager",
    _              => "adult"
};

string Area(IShape shape) => shape switch {   // type-switch (pattern matching + polymorphism)
    Circle c => $"{Math.PI * c.Radius * c.Radius}",
    Square s => $"{s.Side * s.Side}",
    _        => "unknown"
};
```

- **Design tension:** virtual dispatch (lesson 5) is **open** (add a type, no edits); a type-switch is **closed** (add a type, edit every switch). Prefer polymorphism when behaviour belongs to the types and you add types often; type-switch when logic is external or the set is fixed.
- **Throughline:** declarative over imperative — describe data and input→output mappings instead of step-by-step mutation. Concise _and_ safer (compiler-checked exhaustiveness, readable guards, immutable data).

---

## Compiler errors you met (and what they mean)

| Code                        | Meaning                                                                                                      |
| --------------------------- | ------------------------------------------------------------------------------------------------------------ |
| `CS0029`                    | Can't implicitly convert type X to Y (e.g. wrong type into a `Box<string>`) — **compile** error, not a crash |
| `CS0037`                    | Can't assign `null` to a non-nullable **value** type (a struct)                                              |
| `CS0128`                    | Local variable already defined in this scope (stacking exercises in one file)                                |
| `CS0163`                    | Control can't fall through a `switch` case — add `break`                                                     |
| `CS0266`                    | Can't convert X to interface — you forgot `: IInterface` (nominal typing)                                    |
| `CS0272`                    | Setter inaccessible — you hit a `private set` from outside                                                   |
| `CS0506`                    | Can't `override` — base method isn't `virtual`                                                               |
| `CS0535`                    | Class doesn't implement a declared interface member                                                          |
| `CS1061`                    | Type has no such member (e.g. `.Area()` on an unconstrained `T`, `.length` instead of `.Count`)              |
| `CS8600/8602/8618`          | NRT: assigning null to non-nullable / dereferencing possible-null / non-nullable property unset              |
| `CS8852`                    | Init-only property assigned outside construction                                                             |
| `KeyNotFoundException`      | Indexed a `Dictionary` with a missing key (use `TryGetValue`)                                                |
| `InvalidOperationException` | `First`/`Single` with no match                                                                               |
| `NullReferenceException`    | Dereferenced a null reference (the classic runtime crash)                                                    |

## The "fail-safe vs fail-loud" pairs (one principle)

| Throws (for the exceptional) | Graceful (for the expected)           |
| ---------------------------- | ------------------------------------- |
| `int.Parse`                  | `int.TryParse`                        |
| `dict[key]`                  | `dict.TryGetValue`                    |
| `.First()` / `.Single()`     | `.FirstOrDefault()` / nullable return |
| `dict.Add` (dup throws)      | `dict[key] = v` (upsert)              |

## Naming & convention quick-reference

- **PascalCase:** types, methods, properties, public members, `Async` suffix on async methods.
- **camelCase:** locals, parameters, lambda-in-variable.
- **`_camelCase`:** private fields.
- **`I`-prefix:** interfaces (`IShape`, `IUserRepository`).
- **`.Count`** on collections; **`.Length`** on arrays/strings.
- One file per logical unit (avoids the `CS0128` collisions).
