using System;

namespace OOP;

public class Program04
{
    public static void Main()
    {
        Banner("1) ToString()");
        var v = new Vector2(3, 4);
        Console.WriteLine($"v: {v}"); // Uses ToString() implicitly

        Banner("2) Operators become method calls");
        var a = new Vector2(1, 2);
        var b = new Vector2(10, 20);
        
        Console.WriteLine($"a + b = {a + b}");
        Console.WriteLine($"a * 3 = {a * 3}");

        // C# doesn't override Abs() as a member, but we can have a method
        Console.WriteLine($"v.Magnitude() = {v.Magnitude()}");

        Banner("3) Unpacking (Deconstruction)");
        // C# Deconstruct method allows tuple unpacking
        var (x, y) = v;
        Console.WriteLine($"x, y = {x}, {y}");
    }

    static void Banner(string title)
    {
        Console.WriteLine("\n" + new string('=', 72));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', 72));
    }
}

public class Vector2
{
    public double X { get; }
    public double Y { get; }

    public Vector2(double x, double y)
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }

    // Operator Overloading
    public static Vector2 operator +(Vector2 a, Vector2 b)
    {
        return new Vector2(a.X + b.X, a.Y + b.Y);
    }

    public static Vector2 operator *(Vector2 a, double k)
    {
        return new Vector2(a.X * k, a.Y * k);
    }

    public double Magnitude()
    {
        return Math.Sqrt(X * X + Y * Y);
    }

    // Deconstruct allows: var (x, y) = vector;
    public void Deconstruct(out double x, out double y)
    {
        x = X;
        y = Y;
    }
}
