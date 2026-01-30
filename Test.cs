using System;
using System.Collections.Generic;

namespace OOP;

public class Test
{
    public static void Main()
    {
        // Equivalent to A_test.py
        List<int> a = new List<int> { 10, 20 };
        List<int> b = a;
        List<int> c = new List<int>(a); // Shallow copy

        Console.WriteLine($"a: {string.Join(", ", a)}");
        Console.WriteLine($"b: {string.Join(", ", b)}");
        Console.WriteLine($"c: {string.Join(", ", c)}");

        Console.WriteLine("==============================");

        a = new List<int> { 1, 2 }; // Reassigned 'a' to new object
        // 'b' still points to old object
        
        Console.WriteLine($"a: {string.Join(", ", a)}");
        Console.WriteLine($"b: {string.Join(", ", b)}");
        Console.WriteLine($"c: {string.Join(", ", c)}");

        Console.WriteLine("==============================");

        a = new List<int> { 10, 20 };
        b = a;
        c = new List<int>(a);
        b.Add(30);

        Console.WriteLine($"a: {string.Join(", ", a)}");
        Console.WriteLine($"b: {string.Join(", ", b)}");
        Console.WriteLine($"c: {string.Join(", ", c)} (copy didn't change)");
    }
}
