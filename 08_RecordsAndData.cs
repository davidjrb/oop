using System;
using System.Collections.Generic;

namespace OOP;

public class Program08
{
    public static void Main()
    {
        Banner("1) Records (Auto properties, ToString, Equals)");
        var p = new Point(1, 2);
        Console.WriteLine(p);

        Banner("2) 'Frozen' (Immutable by default in Records)");
        var fp = new FrozenPoint(3, 4);
        Console.WriteLine(fp);
        // fp.X = 99; // Compile Error: Init-only property

        Banner("3) Default Values and Collections");
        var a = new Player("A");
        var b = new Player("B");
        
        a.Inventory.Add("sword");
        Console.WriteLine($"a: {a}");
        Console.WriteLine($"b: {b}");
    }

    static void Banner(string title)
    {
        Console.WriteLine("\n" + new string('=', 72));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', 72));
    }
}

// "record" in C# is closest to @dataclass
// Positional records generate constructor, deconstruct, and properties automatically
public record Point(double X, double Y);

public record FrozenPoint(double X, double Y);

public record Player(string Name)
{
    // Unlike Python's default mutable arg trap, C# requires explicit initialization 
    // to avoid nulls, but new object default is per-instance.
    public List<string> Inventory { get; } = new List<string>();
}
