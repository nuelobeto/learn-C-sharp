// List<T> — the dynamic array
// List<int> nums = new List<int> { 1, 2, 3 };   // collection initializer
// nums.Add(4);                  // append
// nums.Insert(0, 99);           // insert at index
// nums.Remove(2);               // remove first occurrence of the VALUE 2
// nums.RemoveAt(0);             // remove by INDEX
// int first = nums[0];          // indexer access
// bool has = nums.Contains(3);  // membership — note this for later
// int count = nums.Count;       // ← Count, not length

// Arrays T[] — fixed size
// int[] arr = new int[5];        // five slots, all default(int) = 0
// int[] arr2 = { 1, 2, 3 };      // initialized
// arr[0] = 99;                    // index access
// int len = arr.Length;          // ← Length, NOT Count

// Dictionary<TKey, TValue> — the hash map
// Dictionary<string, int> ages = new Dictionary<string, int>
// {
//   ["Nuel"] = 30,
//   ["Ada"] = 25,
// };
// ages["Kev"] = 40;              // add or update by key
// int n = ages["Nuel"];          // read by key → 30
// bool exists = ages.ContainsKey("Ada");   // true
// ages.Remove("Kev");
// Trap #1: reading a missing key throws.
// int missing = ages["NoSuchPerson"];   // 💥 KeyNotFoundException at runtime
// Trap #2 — .Add vs the indexer for writing:
// ages["Nuel"] = 31;     // indexer: adds if absent, OVERWRITES if present — never throws
// ages.Add("Nuel", 31);  // .Add: THROWS if the key already exists

// HashSet<T> — unique items, fast membership
// A collection of distinct values with very fast "is this in here?" checks.
// HashSet<string> seen = new HashSet<string>();
// bool added1 = seen.Add("a");   // true — wasn't there, now added
// bool added2 = seen.Add("a");   // false — already present, no-op
// bool has = seen.Contains("a"); // true — and this check is FAST (the whole point)

// Queue<T> and Stack<T> — order-specific (brief)
// Queue<string> q = new Queue<string>();
// q.Enqueue("first"); q.Enqueue("second");
// string next = q.Dequeue();    // "first" — FIFO, first-in-first-out

// Stack<int> s = new Stack<int>();
// s.Push(1); s.Push(2);
// int top = s.Pop();            // 2 — LIFO, last-in-first-out

// Queue = FIFO (a line at a shop); Stack = LIFO (a stack of plates). You'll use them for specific algorithms — task queues, undo stacks, traversals — rather than daily. Just know they're there so you don't reimplement them on a List.

// IEnumerable<T> — the interface under everything (the bridge to LINQ)
// Every collection here implements IEnumerable<T> — the interface that means "you can foreach over me." List<T>, Dictionary<T,V>, HashSet<T>, arrays — all IEnumerable<T>.
// void PrintAll(IEnumerable<int> items)    // accepts a List, an array, a HashSet, anything iterable
// {
//   foreach (int x in items) Console.WriteLine(x);
// }

// Exercises:

// 1. Create a List<string> holding three names of your choice (use the collection initializer, new List<string> { ... }). Then:
// Add a fourth name.
// Remove one name by its value (.Remove("...")).
// Print the number of items left in the list.
// Print the first item (index 0).
List<string> names = new List<string> { "Nuel", "Paul", "Nigel" };
names.Add("Theresa");
names.Remove("Nigel");
Console.WriteLine(names.Count);
string firstName = names[0];
Console.WriteLine(firstName);

// 2. Create a Dictionary<string, int> mapping at least three names to ages (use the initializer syntax, ["Name"] = age). Then:
// * Read and print one person's age by key.
// * Update an existing person's age using the indexer (dict["Name"] = newAge) and print the new value.
// * Add a brand-new person using the indexer and print the dictionary's .Count.
Dictionary<string, int> ages = new Dictionary<string, int>
{
  ["Nuel"] = 30,
};
// int n = ages["Nuel"];
// Console.WriteLine(n);
ages["Nuel"] = 32;
// int n = ages["Nuel"];
// Console.WriteLine(n);
ages["Trina"] = 28;
Console.WriteLine(ages.Count);

// 3. Using a Dictionary<string, int> of names→ages:
// * First, deliberately trigger the crash: read a key that does not exist via the indexer — int x = ages["NoSuchPerson"]; — and run it. See what happens.
// * Then do it safely with TryGetValue: try to get that same missing key, printing the age if found, or "Not found" if not. Then do it once more for a key that does exist, to see the success path.
// int x = ages["NoSuchPerson"];

// 4. Create an empty HashSet<string>. Then:
// * Add the value "apple" and capture what .Add returns into a bool; print it.
// * Add "apple" again and capture/print the returned bool.
// * Add "banana", then print the set's .Count.
HashSet<string> fruits = new HashSet<string>();
bool appleAdded = fruits.Add("apple");
Console.WriteLine($"Is apple added: {appleAdded}");
bool appleAddedAgain = fruits.Add("apple");
Console.WriteLine($"Is apple added again: {appleAddedAgain}");
bool bananaAdded = fruits.Add("banana");
Console.WriteLine($"Number of fruits: {fruits.Count}");

// 5. Set up two collections holding the same values, say the numbers 1 through 5:
// * a List<int>
// * a HashSet<int>
// Then on each one, call.Contains(3) and.Contains(99), and print all four results.
List<int> numList = new List<int> { 1, 2, 3, 4, 5 };
HashSet<int> numSet = new HashSet<int> { 1, 2, 3, 4, 5 };
Console.WriteLine($"numList contains 3: {numList.Contains(3)}, contains 99: {numList.Contains(99)}");
Console.WriteLine($"numSet contains 3: {numSet.Contains(3)}, contains 99: {numSet.Contains(99)}");

// 6. Write a small program that models a denylist check
// * You have a set of known-bad tokens (use a handful of strings, e.g. "bad1", "bad2", "bad3").
// * A series of incoming tokens arrives (a List<string> of, say, 5 tokens — some bad, some fine).
// * For each incoming token, print whether it's blocked or allowed, by checking it against the denylist.
HashSet<string> blacklist = new HashSet<string> { "bad1", "bad2", "bad3" };
List<string> signals = new List<string> { "good1", "bad1", "bad2", "good2", "bad3", "good3", "good4" };
foreach (string signal in signals)
{
  if (blacklist.Contains(signal))
    Console.WriteLine("🚫 Signal blocked");
  else
    Console.WriteLine("✅ Signal allowed");
}