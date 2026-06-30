// A Task is C#'s Promise
// A Task represents an asynchronous operation that will complete in the future — like a JS Promise. Task<T> is "an operation that will eventually produce a T"; plain Task is "an operation that will eventually finish but produce no value" (the void of async). Mapping:

// * Task < T > ≈ Promise < T > — will yield a T.
// * Task ≈ Promise<void> — will just complete.
// * await task ≈ await promise — unwrap the result, suspend until ready.

// But three real differences from Promise:
// 1.A Task can be backed by a real thread, or no thread at all. A JS Promise is always just a callback on the event loop. A C# Task might represent work running on a background thread (Task.Run), or — for I/O — work running on no thread at all (the OS notifies completion via an interrupt; nobody's spinning). This is why C# async is more flexible and more footgun-prone.

// 2. Task is "hot" — it starts running when created. Mostly like a Promise (also eager). Worth contrasting with lesson 8's lazy LINQ: a Task does not wait to be awaited to start — it's already in flight. await just waits for the already-running task to finish.

// 3. There's a SynchronizationContext that decides where you resume — and this is the source of the deadlock trap below. After await, your code resumes — but on which thread? In some contexts (classic UI apps, old ASP.NET) it tries to resume on the original thread, and if you've blocked that thread waiting for the task, you deadlock. (Modern ASP.NET Core removed this context, which is why deadlocks are rarer in your work — but the rule to never block on async still holds.)

// The syntax — async and await
// A method that does async work is marked async and returns a Task (or Task<T>):

// async Task<int> GetUserCountAsync()        // async + returns Task<int>
// {
//   var users = await dbContext.Users.ToListAsync();   // await unwraps the Task<List<User>>
//   return users.Count;                                 // you return an int — compiler wraps it in Task<int>
// }

// Read the pieces:

// * async marks the method as one that uses await inside and returns a Task. It's a signal to the compiler to rewrite the method into a state machine that can suspend and resume.
// * await suspends the method until the awaited Task completes, then unwraps its result. await ToListAsync() gives you the List<User>, not a Task<List<User>>.
// * The return type is Task<int>, but you return a plain int. The async machinery wraps your int in a Task<int> automatically. This trips people: inside an async Task<int> method you write return 5;, not return Task.FromResult(5);. The method's declared return is Task<int>; what you physically return is the int.

// Convention: async methods are named with an Async suffix — GetUserCountAsync, SaveChangesAsync, ToListAsync. You've seen this everywhere in EF Core; now you know it's a universal .NET convention. Follow it.

// The three return types — and the async void trap
// An async method should return one of:

// * Task < T > — async work that produces a T. (Like Promise<T>.)
// * Task — async work that produces no value. (Like Promise<void>.)
// * async void — ⚠️ almost never. This is a trap.

// async void is the sharpest gotcha in the lesson. It compiles, it looks fine, but it's dangerous for two reasons:

// 1. You can't await it. A caller can't wait for an async void method to finish — there's no Task to await. It fires and you lose track of it. ("Fire and forget," except you usually didn't mean to forget.)
// 2. Exceptions thrown in async void can't be caught by the caller — they get raised on whatever context the method was running on and typically crash the process. An exception in an async Task method is captured in the Task and surfaces when you await it (catchable). An exception in async void escapes into the void and takes down the app.

// The rule: always return Task or Task<T> from an async method, never void. The one legitimate exception is event handlers (which the language requires to be void-returning) — async void OnButtonClicked(...). Outside of event handlers, async void is a bug. If you see it, it's almost certainly wrong.

// THE big trap: never block on async with .Result or .Wait()
// This is the one that'll bite hardest, and it's the practical heart of the lesson. A Task<T> has a .Result property and a .Wait() method that synchronously block until the task completes:

// var users = GetUsersAsync().Result;    // ❌ BLOCKS the current thread until done
// GetUsersAsync().Wait();                 // ❌ same — blocks synchronously

// These feel convenient — "I just want the value, I don't want to make this method async." Never do this. Two catastrophic problems:

// 1. Deadlock.In contexts with a SynchronizationContext (UI apps, legacy ASP.NET), here's the trap: .Result blocks the current thread waiting for the task; the task, when it finishes its await, tries to resume on that same blocked thread; the thread can't resume it because it's blocked waiting for the task; mutual deadlock, app hangs forever. This is the single most infamous C# async bug. (Modern ASP.NET Core's lack of a sync context makes it less likely, but it's still possible via thread-pool exhaustion, and the habit is what matters.)
// 2. It defeats the entire purpose. Even when it doesn't deadlock, .Result blocks a thread — the exact thing async exists to avoid. You've taken a scalable async operation and made it block a thread anyway, reintroducing the thread-starvation disease.

// Running tasks concurrently — Task.WhenAll
// Here's where async pays a second dividend. If you have multiple independent async operations, you can start them all and wait for all to finish together, rather than one-after-another:

// // SEQUENTIAL — slow. Each await waits for the previous to finish. Total = sum of all.
// var a = await GetFromServiceAAsync();   // wait for A...
// var b = await GetFromServiceBAsync();   // ...THEN wait for B
// // total time ≈ A + B

// // CONCURRENT — fast. Start both, then wait for both. Total = the slower of the two.
// Task<int> taskA = GetFromServiceAAsync();   // start A (don't await yet — it's now running)
// Task<int> taskB = GetFromServiceBAsync();   // start B (also running, concurrently with A)
// int[] results = await Task.WhenAll(taskA, taskB);   // wait for BOTH
//                                                     // total time ≈ max(A, B)

// The trap inside this: only do this for independent operations. If B needs A's result, you must await A first — they're not independent.