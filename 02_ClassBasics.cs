using System;

namespace OOP;

public class Program02
{
    public static void Main()
    {
        Banner("1) Create objects (instances)");
        Dog fido = new Dog("Fido");
        Dog luna = new Dog("Luna", energy: 2);

        Console.WriteLine($"fido: {fido}");
        Console.WriteLine($"luna: {luna}");
        Console.WriteLine($"Type: {fido.GetType()}");

        Banner("2) Methods use `this` (implicitly)");
        fido.Bark(2);
        luna.Walk();
        luna.Walk();
        luna.Walk();

        Banner("3) Static vs Instance members");
        // Accessing static member via Class name
        Console.WriteLine($"Dog.Species: {Dog.Species}");
        
        // Cannot access static member via instance in C# (compile error)
        // Console.WriteLine($"fido.Species: {fido.Species}"); 

        Banner("4) Changing Static members affecting all instances (conceptually)");
        // In Python, you can "shadow" a class attribute on an instance. 
        // In C#, static members are shared. To "override" per instance, you'd need an instance field.
        Console.WriteLine("C# Static members are shared by all instances.");
    }

    static void Banner(string title)
    {
        Console.WriteLine("\n" + new string('=', 72));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', 72));
    }
}

public class Dog
{
    // Static field (shared by all instances)
    public static string Species = "Canis familiaris";

    // Instance properties
    public string Name { get; set; }
    public int Energy { get; set; }

    // Constructor
    public Dog(string name, int energy = 5)
    {
        Name = name;
        Energy = energy;
    }

    public void Bark(int times = 1)
    {
        // Repeating string in C#
        string woofs = string.Join(" ", System.Linq.Enumerable.Repeat("woof", times));
        Console.WriteLine($"{Name}: {woofs}");
    }

    public void Walk()
    {
        if (Energy <= 0)
        {
            Console.WriteLine($"{Name} is too tired.");
            return;
        }
        Energy -= 1;
        Console.WriteLine($"{Name} goes for a walk. energy={Energy}");
    }

    public override string ToString()
    {
        // Equivalent to __str__ or __repr__ defaults usually
        return $"Dog(Name={Name}, Energy={Energy})";
    }
}
