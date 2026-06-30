// // Classes
// // A class is a blueprint. You define it once, then create instances with 'new'.
// // Using it:
// Person p = new Person("Nuel", 25);
// p.Greet();                  // "Hi, I'm Nuel, age 25"

// // A class is a REFERENCE type
// Person a = new Person("Kev", 28);
// Person b = a;          // copies the REFERENCE — a and b point at ONE object
// b.Age = 99;            // mutate through b
// Console.WriteLine(a.Age);   // 99  ← a sees it too. Same object.

// // A reference-type variable can point at nothing.
// Person nobody = null;        // valid — points at no object
// Console.WriteLine(nobody.Age);  // CRASH at runtime: NullReferenceException

// // Structs
// // A struct is defined almost identically to a class, but it's a value type — it behaves like an int. Assigning it copies the whole thing, not a reference.

// Point q = new Point(1, 2);
// Point r = q;           // copies the ENTIRE struct — r is an independent copy
// r.X = 90;              // mutate r
// Console.WriteLine(q.X);   // 1  ← q is UNTOUCHED. Separate boxes.

// // Class Declaration:
// class Person
// {
//   public string Name;     // a field
//   public int Age;         // a field

//   public Person(string name, int age)   // constructor
//   {
//     Name = name;
//     Age = age;
//   }

//   public void Greet()                    // an instance method
//   {
//     Console.WriteLine($"Hi, I'm {Name}, age {Age}");
//   }
// }

// // Struct declaration:
// struct Point
// {
//   public int X;
//   public int Y;

//   public Point(int x, int y)
//   {
//     X = x;
//     Y = y;
//   }
// }

// Exercises:

// 1. Define a class called Product with two fields: a name (string) and a price (decimal). Give it a constructor that takes both and assigns them. Add a method called Describe that returns nothing (void) and prints a line like CeraVe Lotion costs £19.99 using the product's name and price.
Product product1 = new Product("CeraVe Lotion", 19.99m);
product1.Describe();

// 2. Using your Product class (or a fresh simple class, your call), create one product. Then declare a second product variable and assign it from the first (second = first). Now change the price on the second variable to something new. Finally, print the price of the first variable.
Product product2 = product1;
product2.Price = 25.99m;
Console.WriteLine($"Price of product1: {product1.Price}");

// 3. Define a struct called Coordinate with two int fields, X and Y. Give it a constructor taking both. Then in your top-level code, create a Coordinate with X = 3, Y = 4, and print both values (something like x).
Coordinate coordinate1 = new Coordinate(3, 4);
Console.WriteLine($"X = {coordinate1.X}, Y = {coordinate1.Y}");

// 4. Using your Coordinate struct, create one with X = 3, Y = 4. Declare a second Coordinate variable and assign it from the first (second = first). Now change X on the second one to 99. Finally, print X of the first one.
Coordinate coordinate2 = coordinate1;
coordinate2.X = 99;
Console.WriteLine($"X of coordinate1: {coordinate1.X}");

// 5. Declare a variable of your class type (Product) and assign it null instead of a real object. Then try to access one of its fields (e.g. print .Name). Run it.
// Product product3 = null;
// Console.WriteLine(product3.Name);

// Coordinate coordinate3 = null;
// Console.WriteLine(coordinate3.X);

// 6. Write two methods:
// * BumpPrice — takes a Product (your class) and sets its.Price to 0.
// * BumpX — takes a Coordinate (your struct) and sets its.X to 0.
// In top-level code: create a Product with a non-zero price, pass it to BumpPrice, then print its price. Then create a Coordinate with a non-zero X, pass it to BumpX, then print its X.
void BumpPrice(Product _product)
{
  _product.Price = 0;
}
void BumpX(Coordinate _coordinate)
{
  _coordinate.X = 0;
}
BumpPrice(product1);
Console.WriteLine(product1.Price);

BumpX(coordinate1);
Console.WriteLine(coordinate1.X);

class Product
{
  public string Name;
  public decimal Price;
  public Product(string name, decimal price)
  {
    Name = name;
    Price = price;
  }

  public void Describe()
  {
    Console.WriteLine($"{Name} costs £{Price}");
  }
}

struct Coordinate
{
  public int X;
  public int Y;
  public Coordinate(int x, int y)
  {
    X = x;
    Y = y;
  }
}