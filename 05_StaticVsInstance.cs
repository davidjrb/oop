using System;
using System.Collections.Generic;

namespace OOP;

public class Program05
{
    public static void Main()
    {
        Banner("1) Static (Class) members are shared");
        // In Python, "class attributes" are shared. In C#, "static" fields are shared.
        // C# doesn't have the accidental "instance shares class list" trap in the same way,
        // unless you explicitly use a static field.

        BadBucket.Items.Add(1); // Modifying the static list
        Console.WriteLine($"BadBucket.Items: {string.Join(", ", BadBucket.Items)}");
        
        // You cannot access static members via an instance in C#
        // var b = new BadBucket();
        // b.Items; // Compile Error

        Banner("2) Instance members are per-object");
        var a = new GoodBucket();
        var b = new GoodBucket();
        
        a.Items.Add(1);
        Console.WriteLine($"a.Items: {string.Join(", ", a.Items)}");
        Console.WriteLine($"b.Items: {string.Join(", ", b.Items)} (<-- empty, different list)");

        Banner("3) Record (DataClass equivalent)");
        var ra = new GoodBucketRecord();
        var rb = new GoodBucketRecord();
        ra.Items.Add(1);
        Console.WriteLine($"ra.Items: {string.Join(", ", ra.Items)}");
        Console.WriteLine($"rb.Items: {string.Join(", ", rb.Items)}");
    }

    static void Banner(string title)
    {
        Console.WriteLine("\n" + new string('=', 72));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', 72));
    }
}

public class BadBucket
{
    // static = shared by all instances
    public static List<int> Items = new List<int>(); 
}

public class GoodBucket
{
    public List<int> Items { get; } = new List<int>();
}

// C# 9.0+ Records
public record GoodBucketRecord
{
    // New list per instance
    public List<int> Items { get; } = new List<int>();
}
