// if / else / ternary
// if (score >= 70)
//   Console.WriteLine("Distinction");
// else if (score >= 60)
//   Console.WriteLine("Merit");
// else
//   Console.WriteLine("Pass");

// string result = score >= 60 ? "pass" : "fail";   // ternary, same as JS
// Console.WriteLine(result);

// switch
// switch (day)
// {
//   case "Sat":
//   case "Sun":               // empty case stacking is allowed
//     Console.WriteLine("Weekend");
//     break;
//   case "Mon":
//     Console.WriteLine("Monday");
//     break;                // mandatory — no silent fall-through
//   default:
//     Console.WriteLine("Weekday");
//     break;
// }

// LOOPS
// For loop:
// for (int i = 1; i <= 5; i++)
// {
//   Console.WriteLine("Number: " + i);
// }

// While loop:
// int i = 1; // Initialization

// while (i <= 3) // Condition
// {
//   Console.WriteLine("Count: " + i);
//   i++; // Increment (crucial to avoid an infinite loop)
// }

// Do-While loop:
// int i = 1;

// do
// {
//   Console.WriteLine("Count: " + i);
//   i++;
// } while (i <= 3);

// // For each
// foreach (var item in collection)
// {
//   Console.WriteLine(item);
// }

// METHODS
// A method's return type is mandatory and written first, and void means "returns nothing."
// int Add(int a, int b)
// {
//   return a + b;
// }

// void Log(string message)      // void = no return value
// {
//   Console.WriteLine(message);
// }

// For one-liners there's the expression-bodied form with => — it looks like an arrow function but it's just shorthand for a method with a single return:
// int Square(int x) => x * x;

// PARAMETERS
// By default, C# passes arguments by value — meaning the parameter is a copy
// void TryToChange(int n)
// {
//   n = 99;                  // changes only the local copy
// }
// int x = 5;
// TryToChange(x);
// x is STILL 5 — value type, the method got its own copy

// But with a reference type, the reference is copied — so you get the exact mutation-vs-reassignment split
// void Mess(List<int> list)
// {
//   list.Add(99);            // MUTATES the shared object — caller sees this
//   list = new List<int>();  // REASSIGNS the local copy of the reference — caller does NOT see this
// }

// If you genuinely want a method to reassign the caller's variable, you opt in with ref:
// void Increment(ref int x) => x++;
// int n = 5;
// Increment(ref n);            // n is now 6 — ref makes the parameter an alias, not a copy

// The one you'll actually use constantly is out — a parameter the method is required to fill in.
// string input = "42";
// if (int.TryParse(input, out int number))
// {
//   Console.WriteLine($"Parsed: {number}");   // number is now 42
// }
// else
// {
//   Console.WriteLine("Not a valid number");
// }
// TryParse returns a bool (did it work?) and hands the parsed value back through the out parameter. 

// Overloading, multiple methods with the same name but different parameter types:
// int Combine(int a, int b) => a + b;
// string Combine(string a, string b) => a + b;   // same name, the compiler picks by argument types

// Exercises:
// 1. Declare a whole number score and set it to 72. Then, using an if / else if / else chain, print:
// * "Distinction" if the score is 70 or above
// * "Merit" if it's 60 or above (but below 70)
// * "Pass" if it's 40 or above (but below 60)
// * "Fail" otherwise
int score = 72; // Declare a whole number score and set it to 72.
if (score >= 70) // "Distinction" if the score is 70 or above
  Console.WriteLine("Distinction");
else if (score >= 60) // "Merit" if it's 60 or above (but below 70)
  Console.WriteLine("Merit");
else if (score >= 40) // "Pass" if it's 40 or above (but below 60)
  Console.WriteLine("Pass");
else // "Fail" otherwise
  Console.WriteLine("Fail");

// 2. Declare a string day and set it to "Sat". Write a switch on day that:
// * prints "Weekend" for both "Sat" and "Sun"
// * prints "Start of week" for "Mon"
// * prints "A weekday" for anything else (the default)
string day = "Sat"; // Declare a string day and set it to "Sat".
switch (day)
{
  case "Sat":
  case "Sun":
    Console.WriteLine("Weekend"); // prints "Weekend" for both "Sat" and "Sun"
    break;
  case "Mon":
    Console.WriteLine("Start of week"); // prints "Start of week" for "Mon"
    break;
  default:
    Console.WriteLine("A weekday"); // prints "A weekday" for anything else (the default)
    break;
}

// 3. Create an array of whole numbers holding 10, 20, 30, 40. Using a foreach loop, add them all up into a running total, then print the total after the loop finishes.
int[] numberArray = { 10, 20, 30, 40 }; // Create an array of whole numbers holding 10, 20, 30, 40.
int total = 0;
foreach (var number in numberArray) // Using a foreach loop, add them all up into a running total.
{
  total += number;
}
Console.WriteLine(total); // Print the total after the loop finishes.

// 4. Write a method called Add that takes two whole numbers as parameters and returns their sum (it should return the value, not print it). Then, from your top-level code, call Add(8, 7), store the result in a variable, and print that variable.
int Add(int x, int y)
{
  return x + y;
}
int sum = Add(8, 7);
Console.WriteLine(sum);

// 5. Declare a string input and set it to "42". Use int.TryParse to attempt to convert it to a whole number. If it succeeds, print "Parsed: " followed by the number. If it fails, print "Not a valid number".
string input = "hello";
if (int.TryParse(input, out int parsed))
  Console.WriteLine($"Parsed: {parsed}");
else
  Console.WriteLine("Not a valid number");

// 6. List<int> numbers = new List<int> { 1, 2, 3 };
// Method 1 — MutateList: takes the list and calls .Add(99) on it (reaches through the reference and changes the object).
// Method 2 — ReassignList: takes the list and reassigns the parameter to a brand-new list — list = new List<int> { 7, 8, 9 }; (repoints the local label at a different object).
// Then in your top-level code: create numbers, call MutateList(numbers), and print the list. Then call ReassignList(numbers), and print the list again.
List<int> numbers = new List<int> { 1, 2, 3 };
void MutateList(List<int> list)
{
  list.Add(99);
}

void ReassignList(List<int> list)
{
  list = new List<int> { 7, 8, 9 };
}

MutateList(numbers);
Console.WriteLine(string.Join(", ", numbers));

ReassignList(numbers);
Console.WriteLine(string.Join(", ", numbers));