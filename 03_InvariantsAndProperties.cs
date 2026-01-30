using System;

namespace OOP;

public class Program03
{
    public static void Main()
    {
        Banner("1) The invariant: balance never negative");
        try
        {
            var acct = new BankAccount("Alex", 10);
            Console.WriteLine(acct);

            Banner("2) Use methods to keep rules in one place");
            acct.Deposit(5);
            Console.WriteLine($"After deposit: {acct.Balance}");

            acct.Withdraw(3);
            Console.WriteLine($"After withdraw: {acct.Balance}");

            Banner("3) What happens if you try to break encapsulation?");
            // The Balance property is read-only from outside (private set), 
            // so this line would be a compile error:
            // acct.Balance = -999; 
            Console.WriteLine("In C#, compile-time checks prevent setting read-only properties.");

            Banner("4) Breaking invariants via invalid operations");
            try 
            {
                acct.Withdraw(1000); 
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Caught error: {e.Message}");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }

    static void Banner(string title)
    {
        Console.WriteLine("\n" + new string('=', 72));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', 72));
    }
}

public class BankAccount
{
    public string Owner { get; }
    
    // Backing field is handled automatically by property or explicitly if needed.
    // Here we use a private setter to control modification.
    private int _balance; 

    public int Balance
    {
        get { return _balance; }
        private set 
        {
             // We can put validation here if we want direct assignment to validate too
             if (value < 0) throw new ArgumentException("Balance cannot be negative");
             _balance = value;
        }
    }

    public BankAccount(string owner, int initialBalance = 0)
    {
        Owner = owner;
        if (initialBalance < 0)
            throw new ArgumentException("balance cannot start negative");
        
        // We can set private setters in constructor
        _balance = initialBalance;
    }

    public void Deposit(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("deposit must be > 0");
        _balance += amount;
    }

    public void Withdraw(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("withdraw must be > 0");
        if (amount > _balance)
            throw new ArgumentException("insufficient funds");
        _balance -= amount;
    }

    public override string ToString()
    {
        return $"BankAccount(Owner='{Owner}', Balance={Balance})";
    }
}
