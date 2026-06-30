// The problem generics solve: life with object and casting
// Before generics, if you wanted a "box that holds anything," your only tool was object — the universal base type every type inherits from. It works, but it's awful:
// class Box
// {
//   public object Value { get; set; }   // can hold anything... which is the problem
// }
// Box b = new Box { Value = "hello" };
// string s = (string)b.Value;     // must CAST back — and the compiler can't check it
// int n = (int)b.Value;           // compiles fine, then CRASHES at runtime — it's a string!

// Three things are wrong here, and they're exactly the things generics fix:
// 1. No type safety. (int)b.Value compiles even though the box holds a string. The error only surfaces at runtime as an InvalidCastException. The compiler can't help you because it only knows Value is "some object."
// 2. Casting everywhere. Every read requires a manual cast back to the real type — noisy and error-prone.
// 3. Boxing (the value-type tax). When you put an int — a value type — into an object, C# boxes it: wraps the value in a heap object to make it referenceable. Every int-in-an-object allocates. This is a direct consequence of the value/reference split from lessons 1 and 3 — value types don't naturally live behind references, so shoving one into object forces an allocation. Generics avoid it entirely.

// Generic classes — write the box once, for every type
// class Box<T>                      // T is a type parameter — a stand-in for a real type
// {
//   public T Value { get; set; }  // Value is of type T, whatever T turns out to be
// }

// Now T gets pinned to a concrete type at the point of use, and everything is type-safe:

// Box<string> sb = new Box<string> { Value = "hello" };
// string s = sb.Value;          // no cast — the compiler KNOWS it's a string
// sb.Value = 42;                // COMPILE ERROR — T is string here, 42 isn't a string

// Box<int> ib = new Box<int> { Value = 42 };
// int n = ib.Value;             // no cast, no boxing — T is int, stored as int

// The trap: C# generics are REAL at runtime (reified)

// Generic methods — a method can be generic without its class being generic
// A single method can declare its own type parameter:
// void Swap<T>(ref T a, ref T b)        // <T> right after the method name
// {
//   T temp = a;
//   a = b;
//   b = temp;
// }

// int x = 1, y = 2;
// Swap(ref x, ref y);          // T inferred as int — x becomes 2, y becomes 1

// string p = "a", q = "b";
// Swap(ref p, ref q);          // T inferred as string — same method, different type

// Constraints — where T : ...
// By default, T could be anything, so inside a generic you can only do things that work on every type — which is almost nothing (you can't call .Area() on a T, because not every T has one). Constraints narrow what T can be, which unlocks what you can do with it.
// class Repository<T> where T : class { }          // T must be a reference type
// class Calculator<T> where T : struct { }         // T must be a value type
// T Create<T>() where T : new() => new T();         // T must have a parameterless constructor
// class Repo<T> where T : Entity { }                // T must be Entity or derive from it
// void Sort<T>(List<T> items) where T : IComparable<T> { }   // T must implement IComparable<T>

// default — the zero value of an unknown type
// Sometimes a generic needs "the default/empty value of T" — but T is unknown, so you can't write 0 or null directly. default gives you whatever T's default is:
// T GetDefault<T>() => default;     // 'default' = T's default value
// * For a reference type (T is class-ish) → null.
// * For a value type (T is a struct) → the zeroed value: int → 0, bool → false, Coordinate → (0, 0).

// Multiple type parameters
// class Pair<TFirst, TSecond>
// {
//   public TFirst First { get; set; }
//   public TSecond Second { get; set; }
// }
// var p = new Pair<string, int> { First = "age", Second = 30 };   // two independent type params

// Exercises:

// 1. Define a generic class Box<T> with a single property Value of type T (an auto-property is fine). Then in top-level code:
// * Create a Box<string>, set its Value to "hello", and print it.
// * Create a Box<int>, set its Value to 42, and print it.
Box<string> box1 = new Box<string> { Value = "hello" };
Box<int> box2 = new Box<int> { Value = 42 };
Console.WriteLine(box1.Value);
Console.WriteLine(box2.Value);
// box1.Value = 42;
// Console.WriteLine(box1.Value);

// 2. Add a method to your Box<T> called ShowType() that returns nothing and prints typeof(T). Then create a Box<int> and a Box<string>, and call ShowType() on each.
Box<int> box3 = new Box<int> { Value = 50 };
box3.ShowType();
Box<string> box4 = new Box<string> { Value = "Hi" };
box4.ShowType();

// 3. Write a generic method Swap<T> that takes two ref parameters of type T and swaps their values (use a temp variable). It does not need to live in a generic class — just declare it as a top-level method. Then test it twice:
// * Two ints — swap them, print both before and after.
// * Two strings — swap them, print both before and after.
int temp1 = 25;
int temp2 = 60;
Console.WriteLine($"Before: {temp1} {temp2}");
Swap(ref temp1, ref temp2);
Console.WriteLine($"After:  {temp1} {temp2}");

string temp3 = "Twenty-Five";
string temp4 = "Sixty";
Console.WriteLine($"Before: {temp3} {temp4}");
Swap(ref temp3, ref temp4);
Console.WriteLine($"After:  {temp3} {temp4}");

void Swap<T>(ref T a, ref T b)
{
  T temp = a;
  a = b;
  b = temp;
}

// 4. Write a generic method GetDefault<T>() that returns default (the default value of T). Then call it three times and print each result:
// * GetDefault<int>()
// * GetDefault<bool>()
// * GetDefault<string>()
T GetDefault<T>() => default;
GetDefault<int>();
Console.WriteLine($"[{GetDefault<int>()}]");
GetDefault<bool>();
Console.WriteLine($"[{GetDefault<bool>()}]");
GetDefault<string>();
Console.WriteLine($"[{GetDefault<string>()}]");

// 5.
// Circle circle = new Circle { Radius = 10 };
// void PrintArea<T>(T shape) where T : IShape
// {
//   Console.WriteLine(shape.Area());
// }
// PrintArea(circle);

// 6.
void PrintArea<T>(T shape)        // constraint removed
{
  Console.WriteLine(shape.Area());
}
PrintArea(circle);

class Box<T>
{
  public required T Value { get; set; }
  public void ShowType() => Console.WriteLine(typeof(T));
}

interface IShape
{
  double Area();
}

class Circle : IShape
{
  public double Radius { get; set; }
  public double Area() => Math.PI * Radius * Radius;
}