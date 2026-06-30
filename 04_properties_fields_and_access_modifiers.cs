// Properties
// A property looks like a field from the outside but is really a pair of methods: a get (runs when you read) and a set (runs when you write). The full form, with a backing field doing the actual storage:
// class Product
// {
//   private decimal _price;          // backing field — the real storage, hidden

//   public decimal Price             // the property — the public gate
//   {
//     get { return _price; }
//     set { _price = value; }      // 'value' is the implicit parameter — what's being assigned
//   }
// }
// Two things to notice. The backing field _price is private (the underscore-camelCase is the C# convention for private fields). And inside set, the keyword value is the incoming assignment — when someone writes product.Price = 19.99m, value is 19.99m. That's the contextual keyword that makes setters work.
// Now you have a choke point. Put validation in the setter and it's impossible to create an invalid object:
// public decimal Price
//   {
//     get { return _price; }
//     set
//     {
//       if (value < 0)
//         throw new ArgumentException("Price cannot be negative");
//       _price = value;
//     }
//   }

// Most of the time you don't need custom logic — you just want a property instead of a field. C# generates the backing field and the trivial get/set for you:
// public string Name { get; set; }
// public decimal Price { get; set; }

// Access modifiers 
// Four modifiers control who can see a member:
// * public — everyone.
// * private — only this class. This is the default if you write no modifier.
// * protected — this class and classes that inherit from it (lesson 5).
// * internal — anything in the same assembly (project/DLL), but not outside it.
// class BankAccount
// {
//   private decimal _balance;        // only BankAccount can touch this
//   public string Owner { get; set; }
//   internal int InternalId;         // visible across this project, hidden from referencing projects
// }

// Controlled mutation
// Often you want "readable by everyone, writable only by me." Several tools:
// private set — read anywhere, write only inside the class:
// public decimal Balance { get; private set; }    // outsiders read; only this class sets
// Now account.Balance is readable everywhere, but account.Balance = 999 from outside won't compile — only methods inside the class (like Deposit/Withdraw) can change it. This is how you force all mutation through controlled methods.

// init — settable only during construction/object-initializer, then frozen:
// public string Id { get; init; }
// var p = new Product { Id = "abc" };   // OK — during initialization
// p.Id = "xyz";                         // compile error — init-only, locked after creation

// readonly field — a field assignable only in its declaration or the constructor:
// private readonly DateTime _createdAt = DateTime.UtcNow;
// After the constructor runs, _createdAt can never change. (readonly is for fields; init is the property-level equivalent.)

// Computed properties 
// A property doesn't have to store anything — it can compute on every read.
// class Person
// {
// public string FirstName { get; set; }
// public string LastName { get; set; }
// public string FullName => $"{FirstName} {LastName}";   // get-only, computed each read
// }
// FullName has no backing field and no setter — it's derived from other properties every time you read it. This is the natural home for anything you'd otherwise be tempted to store and keep in sync manually. Don't store what you can compute.

// Exercises:

// 1. Define a class called User with two auto-properties ({ get; set; }, not raw public fields): a Name (string) and an Age (int). Don't write a constructor for this one. Then in your top-level code, create a User using object-initializer syntax (new User { Name = ..., Age = ... }), and print both values.
User user1 = new User { Name = "Nuel", Age = 30 };
Console.WriteLine($"Hello, I am {user1.Name}, I am {user1.Age} years old.");

// 2. Define a class Account with a property Balance (decimal) written in the full form: a private backing field (e.g. _balance), and a public Balance property with an explicit get that returns the field and an explicit set that assigns value to the field. No validation yet — just the plain expanded version. Then create an Account, set Balance to 100.50m, and print it.
Account account1 = new Account();
account1.Balance = 100m;
Console.WriteLine(account1.Balance);

// 3. Take your Account class. Modify the Balance setter so that if the assigned value is negative, it throws an exception — throw new ArgumentException("Balance cannot be negative");. Otherwise it stores the value as normal.
// Then test it both ways:
// * Create an account and set Balance = 100m — should work, print it.
// * Create an account and set Balance = -50m — should throw.

// 4. Define a class BankAccount with:
// * a Balance property of type decimal that has a public get but a private set (public decimal Balance { get; private set; })
// * a public method Deposit(decimal amount) that adds amount to Balance
// Then in top-level code: create a BankAccount, call Deposit(100m), and print the balance. Then — and this is the test — add a line that tries to set account.Balance = 999m; directly from outside, and try to compile.
BankAccount bankAccount1 = new BankAccount();
bankAccount1.Deposit(100m);
Console.WriteLine(bankAccount1.Balance);
// bankAccount1.Balance = 999m;
// Console.WriteLine(bankAccount1.Balance);

// 5. Define a class Passport with a property PassportNumber (string) that uses init instead of set (public string PassportNumber { get; init; }). Then:
// * Create a Passport using object-initializer syntax, setting PassportNumber = "123456789", and print it — this should work.
// * Then add a line that tries to reassign it after creation: passport.PassportNumber = "999999999"; — and try to compile.
Passport passport1 = new Passport { PassportNumber = "123456789" };
// passport1.PassportNumber = "999999999";
Console.WriteLine(passport1.PassportNumber);

// 6. Define a class Rectangle with two settable properties, Width and Height (both decimal, auto-properties are fine). Then add a computed read-only property Area that has no backing field and no setter — it returns Width * Height, recalculated every time it's read. Use the expression-bodied form: public decimal Area => Width * Height;.
// Then: create a Rectangle with a width and height, print Area. Then change the Width to a new value, and print Area again — without touching Area directly.
Rectangle rectangle1 = new Rectangle { Width = 10, Height = 20 };
Console.WriteLine(rectangle1.Area);
rectangle1.Width = 5;
Console.WriteLine(rectangle1.Area);

class User
{
  public required string Name { get; set; }
  public required int Age { get; set; }
}

class Account
{
  private decimal _balance;
  public decimal Balance
  {
    get { return _balance; }
    set
    {
      if (value < 0)
        throw new ArgumentException("Balance cannot be negative");
      _balance = value;
    }
  }
}

class BankAccount
{
  public decimal Balance { get; private set; }

  public void Deposit(decimal amount)
  {
    Balance += amount;
  }
}

class Passport
{
  public string PassportNumber { get; init; }
}

class Rectangle
{
  public decimal Width { get; set; }
  public decimal Height { get; set; }
  public decimal Area => Width * Height;
}