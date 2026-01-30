using System;
using System.Collections.Generic;
using System.Linq;

namespace OOP;

public class Exercises
{
    public static void Main()
    {
        RunAllTests();
    }

    public static void RunAllTests()
    {
        TestEx1();
        TestEx2();
        TestEx3();
        TestEx4();
        Console.WriteLine("✅ All exercise tests passed.");
    }

    // -------------------------------------------------------------------
    // Exercise 1: Make a tiny class
    // -------------------------------------------------------------------
    public static void TestEx1()
    {
        var t = new Temperature(0);
        if (t.Fahrenheit() != 32) throw new Exception("Test 1 Failed");
        t = new Temperature(100);
        if (t.Fahrenheit() != 212) throw new Exception("Test 1 Failed");
    }
    
    // -------------------------------------------------------------------
    // Exercise 2: Enforce an invariant
    // -------------------------------------------------------------------
    public static void TestEx2()
    {
        var c = new Counter();
        c.Inc(3);
        if (c.Value != 3) throw new Exception("Test 2 Failed");
        c.Dec(2);
        if (c.Value != 1) throw new Exception("Test 2 Failed");

        bool caught = false;
        try { c.Dec(2); }
        catch (InvalidOperationException) { caught = true; }
        if (!caught) throw new Exception("Expected InvalidOperationException for Test 2");
    }

    // -------------------------------------------------------------------
    // Exercise 3: Operator Overloading
    // -------------------------------------------------------------------
    public static void TestEx3()
    {
        var a = new Money(199, "CAD");
        var b = new Money(1, "CAD");
        if ((a + b) != new Money(200, "CAD")) throw new Exception("Test 3 Failed");

        bool caught = false;
        try { var _ = new Money(1, "CAD") + new Money(1, "USD"); }
        catch (ArgumentException) { caught = true; }
        if (!caught) throw new Exception("Expected ArgumentException for Test 3");
    }

    // -------------------------------------------------------------------
    // Exercise 4: Composition
    // -------------------------------------------------------------------
    public static void TestEx4()
    {
        var pl = new Playlist("Road Trip");
        pl.AddSong(new Song("A", 100));
        pl.AddSong(new Song("B", 200));
        if (pl.TotalSeconds() != 300) throw new Exception("Test 4 Failed");
    }
}

public class Temperature
{
    public double Celsius { get; }
    public Temperature(double celsius) { Celsius = celsius; }

    public double Fahrenheit()
    {
        return Celsius * 9.0/5.0 + 32;
    }
}

public class Counter
{
    private int _value;
    public int Value => _value;

    public Counter(int value = 0)
    {
        if (value < 0) throw new ArgumentException("Value cannot be negative");
        _value = value;
    }

    public void Inc(int n = 1)
    {
        if (n < 0) throw new ArgumentException("n must be >= 0");
        _value += n;
    }

    public void Dec(int n = 1)
    {
        if (n < 0) throw new ArgumentException("n must be >= 0");
        if (_value - n < 0) throw new InvalidOperationException("Counter cannot go negative");
        _value -= n;
    }
}

public record Money(int Cents, string Currency = "CAD")
{
    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency) throw new ArgumentException("Currency mismatch");
        return new Money(a.Cents + b.Cents, a.Currency);
    }
}

public record Song(string Title, int Seconds);

public class Playlist
{
    public string Name { get; }
    private List<Song> _songs = new List<Song>();

    public Playlist(string name)
    {
        Name = name;
    }

    public void AddSong(Song song)
    {
        if (song.Seconds <= 0) throw new ArgumentException("Song length must be positive");
        _songs.Add(song);
    }

    public int TotalSeconds()
    {
        return _songs.Sum(s => s.Seconds);
    }
}
