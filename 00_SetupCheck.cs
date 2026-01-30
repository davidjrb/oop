using System;

namespace OOP;

public class Program00
{
    public static void Main00()
    {
        Console.WriteLine($"DOTNET Version: {Environment.Version}");
        Console.WriteLine($"OS: {Environment.OSVersion}");
        Console.WriteLine($"Current folder: {Environment.CurrentDirectory}");

        Console.WriteLine("\nQuick tips:");
        Console.WriteLine("- Run scripts:  dotnet run --property:StartupObject=OOP.Program02");
        Console.WriteLine("- Start REPL:   dotnet-script (if installed)");
        Console.WriteLine("- Offline help: https://learn.microsoft.com/en-us/dotnet/csharp/");
    }
}
