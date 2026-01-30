\
"""
project_inventory.py
Mini-project: Inventory + shopping cart.

Run:
    python project_inventory.py

How to play:
- Read the code. Then extend it:
  - add discounts
  - add stock reservations
  - add serialization (save/load JSON)
"""
from __future__ import annotations
from dataclasses import dataclass
from typing import Dict

def banner(title: str) -> None:
    print("\n" + "=" * 72)
    print(title)
    print("=" * 72)

@dataclass(frozen=True)
class Product:
    sku: str
    name: str
    price_cents: int

class Inventory:
    """
    Owns stock levels.
    Invariants:
      - stock is never negative
      - unknown SKUs cannot be adjusted
    """
    def __init__(self):
        self._products: Dict[str, Product] = {}
        self._stock: Dict[str, int] = {}

    def add_product(self, product: Product, initial_stock: int = 0) -> None:
        if initial_stock < 0:
            raise ValueError("initial_stock cannot be negative")
        if product.sku in self._products:
            raise ValueError(f"SKU already exists: {product.sku}")
        self._products[product.sku] = product
        self._stock[product.sku] = initial_stock

    def stock_of(self, sku: str) -> int:
        self._require_sku(sku)
        return self._stock[sku]

    def product(self, sku: str) -> Product:
        self._require_sku(sku)
        return self._products[sku]

    def adjust_stock(self, sku: str, delta: int) -> None:
        self._require_sku(sku)
        new_level = self._stock[sku] + delta
        if new_level < 0:
            raise ValueError("stock cannot go negative")
        self._stock[sku] = new_level

    def _require_sku(self, sku: str) -> None:
        if sku not in self._products:
            raise KeyError(f"Unknown SKU: {sku}")

    def __repr__(self) -> str:
        lines = ["Inventory:"]
        for sku, p in self._products.items():
            lines.append(f"  {sku} | {p.name:12} | stock={self._stock[sku]} | ${p.price_cents/100:.2f}")
        return "\n".join(lines)

class Cart:
    """
    Cart HAS an Inventory reference (composition).
    It doesn't own products or stock; it just references them.
    """
    def __init__(self, inventory: Inventory):
        self.inventory = inventory
        self._qty: Dict[str, int] = {}

    def add(self, sku: str, qty: int = 1) -> None:
        if qty <= 0:
            raise ValueError("qty must be > 0")
        # enforce invariant using inventory
        if self.inventory.stock_of(sku) < qty:
            raise ValueError("not enough stock")
        self._qty[sku] = self._qty.get(sku, 0) + qty
        self.inventory.adjust_stock(sku, -qty)

    def total_cents(self) -> int:
        total = 0
        for sku, qty in self._qty.items():
            total += self.inventory.product(sku).price_cents * qty
        return total

    def __repr__(self) -> str:
        if not self._qty:
            return "Cart(empty)"
        lines = ["Cart:"]
        for sku, qty in self._qty.items():
            p = self.inventory.product(sku)
            lines.append(f"  {qty} x {p.name} (${p.price_cents/100:.2f})")
        lines.append(f"Total: ${self.total_cents()/100:.2f}")
        return "\n".join(lines)

def main() -> None:
    inv = Inventory()
    inv.add_product(Product("A1", "Apple", 150), initial_stock=10)
    inv.add_product(Product("B2", "Banana", 99), initial_stock=5)
    inv.add_product(Product("C3", "Coffee", 799), initial_stock=3)

    banner("Start state")
    print(inv)

    cart = Cart(inv)

    banner("Add items to cart")
    cart.add("A1", 2)
    cart.add("C3", 1)
    print(cart)

    banner("Inventory after cart changes stock")
    print(inv)

    banner("Try extending this project")
    print("- Add Cart.remove(sku, qty)")
    print("- Add Inventory.save_json(path) and load_json(path)")
    print("- Add discounts/coupons")
    print("- Add per-product max purchase limits")

if __name__ == "__main__":
    main()
