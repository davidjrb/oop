using System;
using System.Collections.Generic;
using System.Linq;

namespace OOP;

public class ProjectInventory
{
    public static void Main()
    {
        var inv = new Inventory();
        inv.AddProduct(new Product("A1", "Apple", 150), initialStock: 10);
        inv.AddProduct(new Product("B2", "Banana", 99), initialStock: 5);
        inv.AddProduct(new Product("C3", "Coffee", 799), initialStock: 3);

        Banner("Start state");
        Console.WriteLine(inv);

        var cart = new Cart(inv);

        Banner("Add items to cart");
        cart.Add("A1", 2);
        cart.Add("C3", 1);
        Console.WriteLine(cart);

        Banner("Inventory after cart changes stock");
        Console.WriteLine(inv);

        Banner("Try extending this project");
        Console.WriteLine("- Add Cart.Remove(sku, qty)");
        Console.WriteLine("- Add Inventory.SaveJson(path) and LoadJson(path)");
        Console.WriteLine("- Add discounts/coupons");
        Console.WriteLine("- Add per-product max purchase limits");
    }

    static void Banner(string title)
    {
        Console.WriteLine("\n" + new string('=', 72));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', 72));
    }
}

public record Product(string Sku, string Name, int PriceCents);

public class Inventory
{
    // Invariants:
    // - stock never negative
    // - unknown SKUs cannot be adjusted

    private Dictionary<string, Product> _products = new Dictionary<string, Product>();
    private Dictionary<string, int> _stock = new Dictionary<string, int>();

    public void AddProduct(Product product, int initialStock = 0)
    {
        if (initialStock < 0)
            throw new ArgumentException("initial_stock cannot be negative");
        if (_products.ContainsKey(product.Sku))
            throw new ArgumentException($"SKU already exists: {product.Sku}");
        
        _products[product.Sku] = product;
        _stock[product.Sku] = initialStock;
    }

    public int StockOf(string sku)
    {
        RequireSku(sku);
        return _stock[sku];
    }

    public Product GetProduct(string sku)
    {
        RequireSku(sku);
        return _products[sku];
    }

    public void AdjustStock(string sku, int delta)
    {
        RequireSku(sku);
        int newLevel = _stock[sku] + delta;
        if (newLevel < 0)
            throw new InvalidOperationException("stock cannot go negative");
        _stock[sku] = newLevel;
    }

    private void RequireSku(string sku)
    {
        if (!_products.ContainsKey(sku))
            throw new KeyNotFoundException($"Unknown SKU: {sku}");
    }

    public override string ToString()
    {
        var lines = new List<string> { "Inventory:" };
        foreach (var kvp in _products)
        {
            var sku = kvp.Key;
            var p = kvp.Value;
            var stock = _stock[sku];
            lines.Add($"  {sku} | {p.Name,-12} | stock={stock} | ${p.PriceCents/100.0:F2}");
        }
        return string.Join(Environment.NewLine, lines);
    }
}

public class Cart
{
    /*
     Cart HAS an Inventory reference (composition).
     It doesn't own products or stock; it just references them.
    */
    private readonly Inventory _inventory;
    private readonly Dictionary<string, int> _qty = new Dictionary<string, int>();

    public Cart(Inventory inventory)
    {
        _inventory = inventory;
    }

    public void Add(string sku, int qty = 1)
    {
        if (qty <= 0)
            throw new ArgumentException("qty must be > 0");
        
        // Enforce invariant via inventory
        if (_inventory.StockOf(sku) < qty)
            throw new InvalidOperationException("not enough stock");
        
        if (_qty.ContainsKey(sku))
            _qty[sku] += qty;
        else
            _qty[sku] = qty;

        _inventory.AdjustStock(sku, -qty);
    }

    public int TotalCents()
    {
        int total = 0;
        foreach (var kvp in _qty)
        {
            var sku = kvp.Key;
            var qty = kvp.Value;
            total += _inventory.GetProduct(sku).PriceCents * qty;
        }
        return total;
    }

    public override string ToString()
    {
        if (_qty.Count == 0) return "Cart(empty)";
        
        var lines = new List<string> { "Cart:" };
        foreach (var kvp in _qty)
        {
            var sku = kvp.Key;
            var qty = kvp.Value;
            var p = _inventory.GetProduct(sku);
            lines.Add($"  {qty} x {p.Name} (${p.PriceCents/100.0:F2})");
        }
        lines.Add($"Total: ${TotalCents()/100.0:F2}");
        return string.Join(Environment.NewLine, lines);
    }
}
