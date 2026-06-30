// What LINQ is
// LINQ(Language Integrated Query) is a set of methods that let you query and transform collections in a fluent, declarative chain. Import it with using System.Linq; (in modern file-based apps and most projects it's there implicitly). The methods are extension methods on IEnumerable<T> — which is why they appear on every collection type at once, without any collection having to implement them individually.

// There are two syntaxes for the same thing:
// Method syntax (a.k.a. fluent) — looks like JS array chains. USE THIS ONE.
// var adults = people.Where(p => p.Age >= 18).Select(p => p.Name);

// // Query syntax — SQL-like, built into the language
// var adults2 = from p in people
//               where p.Age >= 18
//               select p.Name;

// The core operators:
// var nums = new List<int> { 5, 2, 8, 1, 9, 3 };

// nums.Where(n => n > 3)              // JS .filter   → { 5, 8, 9 }
// nums.Select(n => n * 2)            // JS .map      → { 10, 4, 16, ... }
// nums.OrderBy(n => n)               // JS .sort asc → { 1, 2, 3, 5, 8, 9 }
// nums.OrderByDescending(n => n)     // JS .sort desc
// nums.Any(n => n > 8)               // JS .some     → true
// nums.All(n => n > 0)               // JS .every    → true
// nums.Count(n => n > 3)             // JS .filter().length → 3
// nums.Sum()                          // JS .reduce(+) → 28
// nums.Max()  nums.Min()  nums.Average()
// nums.First(n => n > 3)             // JS .find (but throws if none — see below)
// nums.Take(2)                        // JS .slice(0,2) → first 2
// nums.Skip(2)                        // JS .slice(2)   → drop first 2
// people.GroupBy(p => p.City)         // → groups, like SQL GROUP BY; each group has a .Key and is itself iterable
// people.Select(p => p.Name).Distinct()   // dedupe (HashSet under the hood)
// listA.Concat(listB)                  // append sequences
// people.ToDictionary(p => p.Id)       // → Dictionary keyed by Id — great for building fast lookups
// nums.Aggregate((acc, n) => acc + n)  // JS .reduce — general fold

// Trap #1: First throws, FirstOrDefault doesn't — the fail-fast family
// This is the LINQ version of the Dictionary missing-key trap from lesson 7, and it follows the same C# philosophy. Several operators have a plain form that throws when there's no match and an ...OrDefault form that returns default instead:
// nums.First(n => n > 100)            // 💥 InvalidOperationException — "Sequence contains no matching element"
// nums.FirstOrDefault(n => n > 100)   // returns default(int) = 0 — no throw

// people.First(p => p.Id == 999)            // 💥 throws if no such person
// people.FirstOrDefault(p => p.Id == 999)   // returns null (default for a reference type)

// Trap #2 (THE big one): deferred execution
// Most LINQ operators don't run when you write them. They run when you iterate the result.
// When you write nums.Where(n => n > 3), nothing filters yet. You haven't produced a filtered list — you've produced a query, a description of work to be done. The filtering happens later, the moment something actually walks the result — a foreach, or a "materializing" call like .ToList(). This is lazy / deferred execution, and it's fundamentally different from JS, where .filter runs immediately and hands you a new array on the spot.
// var numbers = new List<int> { 1, 2, 3 };
// var query = numbers.Where(n => n > 1);   // query DEFINED — nothing filtered yet

// numbers.Add(4);                           // mutate the source AFTER defining the query

// foreach (var n in query)                  // query RUNS NOW — sees the current source
//   Console.WriteLine(n);                 // prints 2, 3, AND 4 — the 4 we added after!

// Exercises:

// 1. A basic Where + Select chain — .filter then .map, the bread and butter.
// First, define a simple class Person with two properties: Name(string) and Age(int) — auto - properties.Create a List<Person> with at least four people, a mix of ages above and below 18 (use object initializers: new Person { Name = "...", Age = ... }).
// Then write a LINQ chain that:

// * keeps only the people aged 18 or over (Where),
// * projects each down to just their Name (Select),
// * materializes the result with .ToList().

// Then foreach over the result and print each name.
List<Person> people = new List<Person> {
  new Person{Name = "Tess", Age = 34, City = "London"},
  new Person{Name = "Nuel", Age = 30, City = "Oxford"},
  new Person{Name = "Monica", Age = 28, City = "London"},
  new Person{Name = "Mike", Age = 22, City = "Leeds"},
  new Person{Name = "Enzo", Age = 10, City = "Oxford"},
  new Person{Name = "Lisa", Age = 17, City = "London"},
  new Person{Name = "Sonia", Age = 14, City = "Leeds"},
};

var adults = people.Where(p => p.Age >= 18).Select(p => p.Name).ToList();

foreach (string adult in adults)
{
  Console.WriteLine($"18 or over: {adult}");
}

// 2. Using your List<Person>, compute and print four things:

// * Is there any person older than 30? (Any with a condition)
// * Are all people older than 5? (All with a condition)
// * How many people are under 18? (Count with a condition)
// * The average age of everyone. (Average on a projection — people.Average(p => p.Age) or .Select(p => p.Age).Average())
var over30 = people.Any(p => p.Age > 30);
Console.WriteLine($"Over 30: {over30}");
var over5 = people.All(p => p.Age > 5);
Console.WriteLine($"Over 5: {over5}");
var under18 = people.Count(p => p.Age < 18);
Console.WriteLine($"Under 18: {under18}");
var avaregeAge = people.Average(p => p.Age);
Console.WriteLine($"Average Age: {avaregeAge}");

// 3. Using your List<Person>:

// * Sort the people by Age ascending, then project to a chain of "Name (Age)" strings, and print them. (OrderBy(p => p.Age).Select(p => $"{p.Name} ({p.Age})"))
// * Then do it again sorted by Age descending (OrderByDescending).
var peopleByAscOrder = people.OrderBy(p => p.Age).Select(p => $"{p.Name} ({p.Age})").ToList();
foreach (string person in peopleByAscOrder)
{
  Console.WriteLine(person);
}
var peopleByDscOrder = people.OrderByDescending(p => p.Age).Select(p => $"{p.Name} ({p.Age})").ToList();
foreach (string person in peopleByDscOrder)
{
  Console.WriteLine(person);
}

foreach (Person person in people)
{
  Console.WriteLine($"{person.Name} ({person.Age})");
}

// 4. Using your List<Person>, do these and observe each:

// * First with a condition that matches — find the first person older than 25, print their name. Works fine.
// * First with a condition that matches nothing — find the first person older than 100. Run it and see what happens.
// * FirstOrDefault with that same impossible condition (older than 100) — capture the result and check it before using it.
Person above25 = people.First(p => p.Age > 25);
Console.WriteLine(above25.Name);
// Person above100 = people.First(p => p.Age > 100);
// Console.WriteLine(above100.Name);
// Person _above100 = people.FirstOrDefault(p => p.Age > 100);
// Console.WriteLine(_above100.Name);

// 6. Add a City property (string) to your Person class, and give your people a mix of cities (some sharing a city — e.g. three in "London", two in "Oxford", one in "Leeds"). Then use GroupBy(p => p.City) to group the people by city, and for each group print the city name and how many people are in it — something like London: 3.
foreach (var group in people.GroupBy(p => p.City))
{
  Console.WriteLine($"{group.Key}: {group.Count()}");
}

// 6.
var numbers = new List<int> { 1, 2, 3 };
var query = numbers.Where(n => n > 1);   // 1. DEFINE the query (don't materialize — no .ToList())

numbers.Add(4);                           // 2. MUTATE the source list AFTER defining the query

foreach (var n in query)                  // 3. ITERATE the query now
  Console.WriteLine(n);

class Person
{
  public string Name { get; set; }
  public int Age { get; set; }
  public string City { get; set; }
}