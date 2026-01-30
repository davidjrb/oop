\
"""
05_class_vs_instance.py
Class attributes vs instance attributes (and why shared mutables bite you).

Run:
    python 05_class_vs_instance.py
"""
from __future__ import annotations
from dataclasses import dataclass, field

def banner(title: str) -> None:
    print("\n" + "=" * 72)
    print(title)
    print("=" * 72)

class BadBucket:
    # This list is shared by ALL instances -> usually a bug
    items = []

class GoodBucket:
    def __init__(self):
        self.items = []  # per instance

@dataclass
class GoodBucketDataclass:
    # default_factory creates a new list for each instance
    items: list[int] = field(default_factory=list)

def main() -> None:
    banner("1) The bug: shared mutable class attribute")
    a = BadBucket()
    b = BadBucket()
    a.items.append(1)
    print("a.items:", a.items)
    print("b.items:", b.items, "<-- same list")

    banner("2) Fix: instance attribute in __init__")
    a = GoodBucket()
    b = GoodBucket()
    a.items.append(1)
    print("a.items:", a.items)
    print("b.items:", b.items, "<-- different list")

    banner("3) Dataclass way")
    a = GoodBucketDataclass()
    b = GoodBucketDataclass()
    a.items.append(1)
    print("a.items:", a.items)
    print("b.items:", b.items, "<-- different list")

if __name__ == "__main__":
    main()
