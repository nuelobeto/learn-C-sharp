// Declaring variables. Two ways:
int count = 5;        // explicit type
var count2 = 5;       // inferred — but still statically typed as int

// The core built-in types:
int age = 30;          // 32-bit integer
long big = 9000000000;  // 64-bit integer
double price = 19.99;       // floating point
decimal money = 19.99m;     // exact decimal — note the 'm' suffix
bool active = true;
char letter = 'A';        // single quotes = char, not string
string name = "Nuel";      // double quotes = string

// Value types vs reference types:
// Value types: when you assign or pass them, the value is copied.
int a = 1;
int b = a;     // b is a copy
b = 99;
// a is still 1

// Reference types: the variable holds a reference, and assigning copies the reference, not the object.
int[] x = { 1, 2, 3 };
int[] y = x;   // y points to the SAME array
y[0] = 99;
// x[0] is now ALSO 99 — same underlying object

// Exercises:

// 1. Declare a whole number and set it to 10. Make a second whole number and assign it from the first one. Now add 5 to the second number. Finally, print both numbers on one line, separated by a space, using string interpolation (the $"..." syntax).
int q = 10; // Declare a whole number and set it to 10.
int r = q; // Make a second whole number and assign it from the first one.
r = r + 5; // Add 5 to the second number.
Console.WriteLine($"Ex 1 Solution: q-{q}, r-{r}"); // Print both numbers on one line.

// 2. Create an array of three whole numbers holding 1, 2, 3. Make a second array variable and assign it from the first one. Now change the element at index 1 of the second array to 99. Finally, print the element at index 1 of both arrays on one line, space-separated.
int[] j = { 1, 2, 3 }; // Create an array of three whole numbers holding 1, 2, 3.
int[] k = j; // Make a second array variable and assign it from the first one.
j[1] = 99; // Now change the element at index 1 of the second array to 99.
Console.WriteLine($"Ex 2 Solution: j[1]-{j[1]}, k[1]{k[1]}"); // Print the element at index 1 of both arrays on one line, space-separated.

// 3. Declare two values representing money: a subtotal of 0.10 and a shipping cost of 0.20. Add them into a total. Then print the result of comparing whether that total is exactly equal to 0.30 (i.e. print the true/false result of the equality check).
// using float
double subtotalFloat = 0.10;
double shippingFloat = 0.20;
double totalFloat = subtotalFloat + shippingFloat;

// using money
decimal subtotalMoney = 0.10m;
decimal shippingMoney = 0.20m;
decimal totalMoney = subtotalMoney + shippingMoney;

bool isTotalFloatEqualToZeroPointThree = totalFloat == 0.30;
bool isTotalMoneyEqualToZeroPointThree = totalMoney == 0.30m;
Console.WriteLine($"Ex 3 Solution: isTotalFloatEqualToZeroPointThree: {isTotalFloatEqualToZeroPointThree}, isTotalMoneyEqualToZeroPointThree: {isTotalMoneyEqualToZeroPointThree}");

// 4. For each of the following, write a variable declaration choosing the most appropriate type, and give it a sensible value:

// * a person's age
// * the price of a product in your storefront
// * whether an order has been paid
// * a product's name
// * a Unix-style timestamp in milliseconds (a large whole number — large enough that it won't fit comfortably in a normal 32-bit integer)
int personAge = 25;
decimal productPrice = 99.99m;
bool hasPaid = true;
string productName = "CeraVe AM Facial Moisturising Lotion SPF50";
long timestamp = 1782345600011;
Console.WriteLine($"Ex 4 Solution: Age: {personAge}, Product price: {productPrice}, Has paid for order: {hasPaid}, Product name: {productName}, Timestamp: {timestamp}");

// 5. Declare a variable using var (let the compiler infer the type) and assign it the number 5. On the next line, try to assign the string "hello" to that same variable. Then attempt to run it.
var m = 5;
// m = "Hello";
Console.WriteLine($"Ex 5 Solution: {m}");

// 6. Declare a string and set it to "hello". Declare a second string and assign it from the first. Now reassign that second string to "goodbye". Finally, print the first string.
string str = "Hello"; // Declare a string and set it to "hello".
string str2 = str; // Declare a second string and assign it from the first.
str2 = "goodbye"; // Now reassign that second string to "goodbye".
Console.WriteLine($"Ex 6 Solution: {str}");

