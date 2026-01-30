using System;

namespace OOP;

public class Program07
{
    public static void Main()
    {
        Banner("Car has-an Engine");
        var civic = new Car("Civic", new Engine(158));
        civic.Start();

        Banner("Swap parts easily (composition is flexible)");
        civic.Engine = new Engine(500); // Swapping component
        civic.Start();
    }

    static void Banner(string title)
    {
        Console.WriteLine("\n" + new string('=', 72));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', 72));
    }
}

public class Engine
{
    public int Horsepower { get; }

    public Engine(int horsepower)
    {
        Horsepower = horsepower;
    }

    public string Start()
    {
        return $"Engine started ({Horsepower}hp)";
    }
}

public class Car
{
    public string Model { get; }
    public Engine Engine { get; set; } // Property allows swapping

    public Car(string model, Engine engine)
    {
        Model = model;
        Engine = engine;
    }

    public void Start()
    {
        Console.WriteLine($"{Model}: {Engine.Start()}");
    }
}
