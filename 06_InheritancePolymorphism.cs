using System;
using System.Collections.Generic;

namespace OOP;

public class Program06
{
    public static void Main()
    {
        Banner("1) Polymorphism: same method name, different behavior");
        List<Animal> animals = new List<Animal>
        {
            new Dog("Fido"),
            new Cat("Mimi"),
            new LoudDog("Rex")
        };

        foreach (var a in animals)
        {
            Console.WriteLine(a.Intro());
        }

        Banner("2) Type Hierarchies");
        Console.WriteLine($"LoudDog inherits from: {typeof(LoudDog).BaseType?.Name} -> {typeof(LoudDog).BaseType?.BaseType?.Name}");

        Banner("3) Advice");
        Console.WriteLine("- Inheritance is powerful and easy to overuse.");
        Console.WriteLine("- Prefer composition unless 'is-a' is truly correct.");
    }

    static void Banner(string title)
    {
        Console.WriteLine("\n" + new string('=', 72));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', 72));
    }
}

// Abstract Base Class
public abstract class Animal
{
    public string Name { get; }

    protected Animal(string name)
    {
        Name = name;
    }

    // Abstract method must be overridden
    public abstract string Speak();

    // Shared method
    public string Intro()
    {
        return $"I am {Name} and I say {Speak()}";
    }
}

public class Dog : Animal
{
    public Dog(string name) : base(name) { }

    public override string Speak()
    {
        return "woof";
    }
}

public class Cat : Animal
{
    public Cat(string name) : base(name) { }

    public override string Speak()
    {
        return "meow";
    }
}

public class LoudDog : Dog
{
    public LoudDog(string name) : base(name) { }

    public override string Speak()
    {
        // base.Speak() calls Dog.Speak()
        string baseSound = base.Speak();
        return baseSound.ToUpper() + "!!!";
    }
}
