// Interfaces
// An interface is a promise: "any type implementing me will have these members." It declares what, never how.
// interface IShape
// {
//   double Area();           // no body — just the signature
//   string Name { get; }     // a property the implementer must provide
// }
// Convention: C# interface names start with I (IShape, IRepository, ILogger). It's universal — follow it.
// A class implements it with the same : syntax used for inheritance, and must provide every member:
// class Circle : IShape
// {
//   public double Radius { get; set; }

//   public double Area() => Math.PI * Radius * Radius;   // fulfilling the contract
//   public string Name => "Circle";
// }
// Leave out Area() or Name and it won't compile — the contract is enforced. A class can implement many interfaces (comma-separated), which is how C# gets multiple-inheritance-of-contract without the messiness of multiple inheritance of implementation.

// Trap #1: C# interfaces are NOMINAL, not structural
// C# is nominal — having the right shape is not enough. The class must explicitly declare : IShape. A class with an Area() method and a Name property that doesn't write : IShape simply is not an IShape, no matter how perfectly it matches:
// class Square        // has Area() and Name, but does NOT declare : IShape
// {
//   public double Area() => Side * Side;
//   public string Name => "Square";
//   public double Side { get; set; }
// }

// IShape s = new Square();   // COMPILE ERROR — Square is not an IShape, shape be damned

// Trap #2: interfaces are REAL at runtime
// In C#, interfaces are first-class runtime types. You can hold a variable typed as the interface, check someObject is IShape, cast to it, and — crucially — have the DI container resolve "give me an IShape" at runtime. That runtime reality is exactly what makes dependency injection work, which we'll close the lesson on.

// Inheritance — building on a base class
// Same : syntax, but with a class instead of an interface. The derived class gets everything the base has:
// class Animal
// {
//   public string Name { get; set; }
//   public void Eat() => Console.WriteLine($"{Name} is eating");
// }

// class Dog : Animal           // Dog inherits Name and Eat()
// {
//   public void Bark() => Console.WriteLine($"{Name} says woof");   // Name comes from Animal
// }
// Dog d = new Dog { Name = "Rex" };
// d.Eat();    // inherited from Animal
// d.Bark();   // Dog's own

// C# classes have single inheritance. A class can inherit from one base class only. (But it can implement many interfaces.) So you get one parent for implementation, unlimited contracts. This is deliberate — multiple implementation inheritance causes the notorious "diamond problem," and C# sidesteps it by only allowing it for interfaces, which carry no implementation state.

// base — calling up to the parent. Used to call the base constructor or a base method:
// class Animal
// {
//   public string Name { get; set; }
//   public Animal(string name) => Name = name;
// }

// class Dog : Animal
// {
//   public Dog(string name) : base(name)    // call Animal's constructor
//   {
//     // Dog-specific setup here
//   }
// }

// Trap #3: virtual / override are mandatory and explicit
// In C#, a method cannot be overridden unless the base explicitly marks it virtual, and the derived class explicitly marks its replacement override. Both keywords, both required.
// class Animal
// {
//   public virtual void Speak()              // virtual = "subclasses MAY override me"
//       => Console.WriteLine("Some sound");
// }

// class Dog : Animal
// {
//   public override void Speak()             // override = "I am replacing the virtual base method"
//       => Console.WriteLine("Woof");
// }

// class Cat : Animal
// {
//   public override void Speak()
//       => Console.WriteLine("Meow");
// }

// abstract — a base that can't exist on its own
// An abstract class is a base that's incomplete — it can't be instantiated directly, and it can declare abstract methods that have no body and must be implemented by any concrete derived class:
// abstract class Shape
// {
//   public abstract double Area();           // no body — derived classes MUST provide one

//   public void Describe()                    // a normal, shared, implemented method
//       => Console.WriteLine($"Area is {Area()}");
// }

// class Circle : Shape
// {
//   public double Radius { get; set; }
//   public override double Area()             // override required — fulfilling the abstract method
//       => Math.PI * Radius * Radius;
// }
// Shape s = new Shape();    // COMPILE ERROR — can't instantiate an abstract class
// Shape c = new Circle();   // fine — Circle is concrete

// Polymorphism 
// Polymorphism lets you treat different concrete types uniformly through a shared base type or interface, and the correct implementation runs automatically based on the real object — decided at runtime.
// List<IShape> shapes = new List<IShape>
// {
//     new Circle { Radius = 5 },
//     new Square { Side = 3 },     // (assuming Square : IShape this time)
// };

// foreach (IShape shape in shapes)
// {
//   Console.WriteLine(shape.Area());   // calls Circle.Area() then Square.Area() — the RIGHT one each time
// }

// Exercises

// 1. Define an interface called IShape with a single method signature double Area(); (no body — just the declaration). Then define a class Circle that implements IShape (: IShape), with a Radius property (double) and an Area() method that returns Math.PI * Radius * Radius. Then in top-level code, create a Circle with a radius, and print its area.
Circle circle = new Circle { Radius = 10 };
Console.WriteLine($"Ex1: {circle.Area()}");

// 2. Define the same IShape interface (double Area();). Then define a class Square that has a Side property (double) and an Area() method returning Side * Side — but do NOT write : IShape on it. The class has the right shape but never declares the interface.
IShape square = new Square { Side = 4 };
Console.WriteLine($"Ex2: {square.Area()}");

// 3. Define a class Animal with a Name property (string) and a constructor that takes a name and assigns it. Give Animal a method Eat() that prints {Name} is eating. Then define a class Dog that inherits from Animal (: Animal), has its own method Bark() that prints {Name} says woof, and a constructor that takes a name and passes it up to the base with : base(name).
Dog dog1 = new Dog("Bruno");
Console.WriteLine($"Ex3: {dog1.Name}");
dog1.Eat();
dog1.Bark();

// 4. Define a class Animal with a method Speak() that prints "Some generic sound". Mark it virtual. Then define a class Dog : Animal that overrides Speak() (using the override keyword) to print "Woof". Then define a class Cat : Animal that overrides Speak() to print "Meow".
Dog dog2 = new Dog("Jack");
dog2.Speak();
Cat cat = new Cat("Robert");
cat.Speak();

// 5. Using the same Animal / Dog / Cat from Exercise 4 (with virtual back on Animal.Speak()), do this:
Animal a = new Dog("Rex");    // declared type Animal, actual object is a Dog
a.Speak();

// 6. Using the same Animal / Dog / Cat, create a List<Animal> containing a mix — at least one Dog and one Cat (and a plain Animal if you like). Then foreach over the list with the loop variable typed as Animal, calling Speak() on each.
List<Animal> animals = new List<Animal>
{
  new Dog("Rex"),
  new Cat("Felix"),
  new Animal("Peter")
};

foreach (Animal animal in animals)
{
  animal.Speak();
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

class Square : IShape
{
  public double Side { get; set; }
  public double Area() => Side * Side;
}

class Animal
{
  public string Name { get; set; }

  public Animal(string name)
  {
    Name = name;
  }

  public void Eat() => Console.WriteLine($"{Name} is eating.");
  public virtual void Speak() => Console.WriteLine("Some generic sound");

}

class Dog : Animal
{
  public Dog(string name) : base(name) { }
  public void Bark() => Console.WriteLine($"{Name} says woof.");
  public override void Speak() => Console.WriteLine("Woof");
}

class Cat : Animal
{
  public Cat(string name) : base(name) { }
  public override void Speak() => Console.WriteLine("Meow");
}