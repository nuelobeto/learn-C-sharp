// A delegate is a type for "a function with this signature"
// In C#, every value has a type — an int is an int, a Person is a Person. So what's the type of a function? It's a delegate type. A delegate defines a signature — parameter types and return type — and a variable of that delegate type can hold any method matching it.
// You can declare one explicitly:
// delegate bool NumberTest(int n);    // a delegate type: "function taking int, returning bool"
// NumberTest isPositive = n => n > 0;   // store a lambda in it
// bool result = isPositive(5);          // call it like a function → true

// Func<...> — a function that returns a value. The last type parameter is the return type; the ones before it are the parameters:
// Func<int, bool> isPositive = n => n > 0;          // takes int, returns bool
// Func<int, int, int> add = (a, b) => a + b;        // takes two ints, returns int
// Func<string> getGreeting = () => "hello";          // takes nothing, returns string
// Func<Person, string> getName = p => p.Name;        // takes Person, returns string
// Read Func<int, bool> as "int in, bool out." Func<int, int, int> is "two ints in, int out." The last <> slot is always the return type. (Func supports up to 16 input parameters before the return — you'll never hit the limit.)

// Action<...> — a function that returns nothing (void). All the type parameters are parameters; there's no return slot:
// Action<string> log = msg => Console.WriteLine(msg);    // takes string, returns nothing
// Action<int, int> printSum = (a, b) => Console.WriteLine(a + b);
// Action sayHi = () => Console.WriteLine("hi");          // takes nothing, returns nothing
// So the rule: Func if it returns something, Action if it returns void. That's the entire decision. These two cover the vast majority of "I want to pass a function" situations, and recognising them in method signatures is most of the battle.

// The reveal: this is what LINQ has been doing all along
// Now the payoff. Every Where, Select, OrderBy you wrote takes a Func. Here's Where's actual signature, roughly:
// IEnumerable<T> Where(Func<T, bool> predicate)
//                   ^^^^^^^^^^^^^ "give me a function: T in, bool out"
// So when you wrote people.Where(p => p.Age >= 18), the lambda p => p.Age >= 18 is a Func<Person, bool> — Person in, bool out — and you were passing a function as an argument. Where then calls your function once per element to decide what to keep. Select(p => p.Name) passes a Func<Person, string>. OrderBy(p => p.Age) passes a Func<Person, int>. You've been writing higher-order code this whole time; you just didn't have the vocabulary.

// This is the concept — methods that take behaviour as a parameter (higher-order functions). You can write your own:
// List<T> Filter<T>(List<T> items, Func<T, bool> predicate)   // takes a list AND a test function
// {
//   var result = new List<T>();
//   foreach (var item in items)
//     if (predicate(item))        // CALL the passed-in function to decide
//       result.Add(item);
//   return result;
// }
// var adults = Filter(people, p => p.Age >= 18);   // pass behaviour in — your own mini-Where

// Filter doesn't know what test it's applying — the caller supplies it. That's the power: the method provides the structure (loop, collect), the caller provides the decision (the predicate). This is literally how LINQ is built. You just reimplemented Where.

// Lambdas
// A lambda is an inline, anonymous function — a function value with no name, written where you need it:
// n => n > 0                          // one param, expression body (implicit return)
// (a, b) => a + b                     // multiple params
// () => "hello"                       // no params
// x => { var y = x * 2; return y; }   // statement body with braces — explicit return needed

// Closures — lambdas capture their surroundings
// A lambda can use variables from the scope where it was defined, even after that scope would otherwise be gone. This is a closure, and it works just like JS:
// int threshold = 18;
// Func<Person, bool> isOldEnough = p => p.Age >= threshold;   // captures 'threshold'
// var adults = people.Where(isOldEnough);   // uses threshold = 18

// Multicast delegates — one delegate, many methods
// A delegate can hold more than one method, and calling it invokes them all in order. You combine them with +=:
// Action<string> notify = msg => Console.WriteLine($"Log: {msg}");
// notify += msg => Console.WriteLine($"Email: {msg}");    // ADD a second handler
// notify += msg => Console.WriteLine($"SMS: {msg}");      // and a third

// notify("Order shipped");
// prints all three:
//   Log: Order shipped
//   Email: Order shipped
//   SMS: Order shipped

// One call, three methods fire. -= removes a handler. This multicast behaviour is the foundation of the next concept — events — which is publish/subscribe built into the language.
// (Caveat worth knowing: for multicast Func that returns a value, you only get the last method's return value — the rest are discarded. Multicast really only makes sense for Action / void-returning delegates, which is why events are almost always void.)

// Events — multicast delegates, locked down for safe publish/subscribe
// An event is a multicast delegate with a protective wrapper, designed for the publisher/subscriber pattern: one object announces "something happened," and any number of other objects react. If you've used JS's EventEmitter or DOM addEventListener, this is the same idea — but type-safe and built into the language.
// class Button
// {
//   public event Action<string> Clicked;      // an event — others can subscribe to it

//   public void Press()
//   {
//     Clicked?.Invoke("button was pressed");  // RAISE the event — notify all subscribers
//   }
// }

// var button = new Button();
// button.Clicked += msg => Console.WriteLine($"Handler A: {msg}");   // SUBSCRIBE
// button.Clicked += msg => Console.WriteLine($"Handler B: {msg}");   // another subscriber

// button.Press();   // raises Clicked → both handlers fire

// The event keyword adds a crucial restriction over a plain delegate: outside code can only += (subscribe) and -= (unsubscribe) — it cannot raise the event or overwrite the whole list. Only the declaring class (Button) can Invoke it

// Exercises:

// 1. Declare a Func<int, int> called square that takes an int and returns that int multiplied by itself. Then call it with a value (e.g. square(5)) and print the result. Also declare a Func<int, int, int> called add that takes two ints and returns their sum; call it and print the result.
Func<int, int> Square = (n) => n * n;
Console.WriteLine($"{Square(5)}");
Func<int, int, int> Add = (n, m) => n + m;
Console.WriteLine($"{Add(5, 6)}");

// 2. Declare an Action<string> called greet that takes a string name and prints a greeting (e.g. Hello, Nuel!) — note it prints, it doesn't return. Call it with a name. Then declare an Action (no type parameters) called sayBye that takes nothing and prints Goodbye!, and call it.
Action<string> greet = name => Console.WriteLine($"Hello, {name}!");
greet("Tony");
Action sayBye = () => Console.WriteLine("Goodbye!");
sayBye();

// 3. Write a normal named method bool IsEven(int n) that returns whether n is even (n % 2 == 0). Then:

// * Store it in a Func<int, bool> variable by name (no lambda — just Func<int, bool> test = IsEven;), and call test(4) and test(7), printing both.
// * Then use it with LINQ: given a List<int>, call .Where(IsEven) — passing the method by name, no parentheses — materialize with .ToList(), and print the results.
bool IsEven(int n)
{
  return n % 2 == 0;
}
Func<int, bool> test = IsEven;
Console.WriteLine($"{test(4)}");
Console.WriteLine($"{test(7)}");

List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
List<int> evenNums = nums.Where(IsEven).ToList();
foreach (int num in evenNums)
{
  Console.WriteLine($"Even: {num}");
}

// 4. Write a generic method MyFilter<T> that takes two parameters: a List<T> of items, and a Func<T, bool> predicate. It should loop over the items, and for each one, call the predicate to decide whether to keep it; collect the kept items into a new List<T> and return it.
List<T> MyFilter<T>(List<T> items, Func<T, bool> predicate)
{
  var result = new List<T>();
  foreach (var item in items)
    if (predicate(item))
      result.Add(item);
  return result;
}
var over5 = MyFilter(nums, n => n > 5);
foreach (var num in over5)
{
  Console.WriteLine($"Over 5: {num}");
}

var divisibleBy2 = MyFilter(nums, n => n % 2 == 0);
foreach (var num in divisibleBy2)
{
  Console.WriteLine($"Divisible by 2: {num}");
}

// 5. Declare an Action<string> called notify. Assign it a first lambda that prints Log: {msg}. Then use += to add a second lambda that prints Email: {msg}, and += again to add a third printing SMS: {msg}. Then call notify("Order shipped") once.
Action<string> notify = msg => Console.WriteLine($"Log: {msg}");
notify += msg => Console.WriteLine($"Email: {msg}");
notify += msg => Console.WriteLine($"SMS: {msg}");
notify("Order shipped");

// 6. Define a class Button with:

// * a public event Action<string> Clicked;
// * a method Press() that raises the event, passing a message — using the safe form Clicked?.Invoke("button pressed");

// Then in top-level code:

// * Create a Button.
// * Subscribe two different handlers with += — e.g. one printing Handler A: { msg}, one printing Handler B: { msg}.
// * Call button.Press() and watch both fire.
var button = new Button();
button.Clicked += msg => Console.WriteLine($"Handler A: {msg}");
button.Clicked += msg => Console.WriteLine($"Handler B: {msg}");

button.Press();

class Button
{
  public event Action<string> Clicked;

  public void Press()
  {
    Clicked?.Invoke("button pressed");
  }
}