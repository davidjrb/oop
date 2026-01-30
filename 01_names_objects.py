\
"""
01_names_objects.py
Names point to objects. Objects can be shared. Mutability matters.

Run:
    python 01_names_objects.py
"""
from __future__ import annotations

def banner(title: str) -> None:
    print("\n" + "=" * 72)
    print(title)
    print("=" * 72)

def main() -> None:
    banner("1) Names point to objects (assignment is not a copy)")
    a = [1, 2]
    b = a
    print("a:", a, "id(a):", id(a))
    print("b:", b, "id(b):", id(b))
    print("a is b:", a is b)

    b.append(3)
    print("\nAfter b.append(3):")
    print("a:", a)
    print("b:", b)

    banner("2) Copy vs alias")
    a = [10, 20]
    b = a          # alias
    c = a.copy()   # shallow copy
    b.append(30)
    print("a:", a)
    print("b:", b)
    print("c:", c, "(copy didn't change)")

    banner("3) Mutability vs immutability")
    x = 10
    y = x
    print("x:", x, "id(x):", id(x))
    print("y:", y, "id(y):", id(y))
    y += 1
    print("\nAfter y += 1 (ints are immutable):")
    print("x:", x, "id(x):", id(x))
    print("y:", y, "id(y):", id(y))

    banner("4) A classic beginner trap: default mutable arguments")
    def add_item(item, bucket=[]):
        bucket.append(item)
        return bucket

    print(add_item("a"))
    print(add_item("b"), "<-- surprise: it kept the old list")

    print("\nFix: use None then create a new list inside the function.")
    def add_item_fixed(item, bucket=None):
        if bucket is None:
            bucket = []
        bucket.append(item)
        return bucket

    print(add_item_fixed("a"))
    print(add_item_fixed("b"), "<-- now it's separate")

if __name__ == "__main__":
    main()
