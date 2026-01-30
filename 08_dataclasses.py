\
"""
08_dataclasses.py
Dataclasses: great for "mostly data" objects.

Run:
    python 08_dataclasses.py
"""
from __future__ import annotations
from dataclasses import dataclass, field

def banner(title: str) -> None:
    print("\n" + "=" * 72)
    print(title)
    print("=" * 72)

@dataclass
class Point:
    x: float
    y: float

@dataclass(frozen=True)
class FrozenPoint:
    x: float
    y: float

@dataclass
class Player:
    name: str
    inventory: list[str] = field(default_factory=list)

def main() -> None:
    banner("1) Auto __init__ and __repr__")
    p = Point(1, 2)
    print(p)

    banner("2) Frozen dataclass (immutable)")
    fp = FrozenPoint(3, 4)
    print(fp)
    # fp.x = 99  # would raise FrozenInstanceError

    banner("3) default_factory avoids shared lists")
    a = Player("A")
    b = Player("B")
    a.inventory.append("sword")
    print("a:", a)
    print("b:", b)

if __name__ == "__main__":
    main()
