using System;
using System.Collections.Generic;

namespace OOP;

public class Program01
{
    public static void Main()
    {
        Banner("1) References point to objects (assignment is not a copy)");
        // In C#, Lists are reference types
        List<int> a = new List<int> { 1, 2 };
        List<int> b = a; // b references the SAME list as a

        Console.WriteLine($"a: {string.Join(", ", a)}");
        Console.WriteLine($"b: {string.Join(", ", b)}");
        Console.WriteLine($"a == b: {object.ReferenceEquals(a, b)}");

        b.Add(3);
        Console.WriteLine("\nAfter b.Add(3):");
        Console.WriteLine($"a: {string.Join(", ", a)}");
        Console.WriteLine($"b: {string.Join(", ", b)}");

        Banner("2) Copy vs Reference");
        a = new List<int> { 10, 20 };
        b = a;                // reference
        List<int> c = new List<int>(a); // shallow copy
        b.Add(30);

        Console.WriteLine($"a: {string.Join(", ", a)}");
        Console.WriteLine($"b: {string.Join(", ", b)}");
        Console.WriteLine($"c: {string.Join(", ", c)} (copy didn't change)");

        Banner("3) Value Types (Structs) vs Reference Types");
        int x = 10;
        int y = x; // Value types are COPIED on assignment
        Console.WriteLine($"x: {x}");
        Console.WriteLine($"y: {y}");
        
        y += 1;
        Console.WriteLine("\nAfter y += 1 (int is a value type):");
        Console.WriteLine($"x: {x}");
        Console.WriteLine($"y: {y} (changed independently)");

        Banner("4) Reference Trap (Parameters)");
        // C# doesn't have the "mutable default argument" trap like Python,
        // but passing references is still key.
        
        List<string> myList = new List<string>();
        AddItem(myList, "a");
        Console.WriteLine($"Items: {string.Join(", ", myList)}");
        
        // If we passed by value (struct) it would copy, but List is class.
    }

    static void AddItem(List<string> bucket, string item)
    {
        bucket.Add(item);
    }

    static void Banner(string title)
    {
        Console.WriteLine("\n" + new string('=', 72));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', 72));
    }
}
