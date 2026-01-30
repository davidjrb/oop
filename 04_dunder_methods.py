\
"""
04_dunder_methods.py
Dunder methods ("magic methods") make your objects act like built-ins.

Run:
    python 04_dunder_methods.py
"""
from __future__ import annotations
from math import sqrt

def banner(title: str) -> None:
    print("\n" + "=" * 72)
    print(title)
    print("=" * 72)

class Vector2:
    def __init__(self, x: float, y: float):
        self.x = float(x)
        self.y = float(y)

    def __repr__(self) -> str:
        # unambiguous representation (good for debugging)
        return f"Vector2(x={self.x}, y={self.y})"

    def __str__(self) -> str:
        # friendly string
        return f"({self.x}, {self.y})"

    def __add__(self, other: "Vector2") -> "Vector2":
        return Vector2(self.x + other.x, self.y + other.y)

    def __mul__(self, k: float) -> "Vector2":
        return Vector2(self.x * k, self.y * k)

    def magnitude(self) -> float:
        return sqrt(self.x * self.x + self.y * self.y)

    def __abs__(self) -> float:
        # lets you do abs(v)
        return self.magnitude()

    def __iter__(self):
        # lets you do: x, y = v
        yield self.x
        yield self.y

def main() -> None:
    banner("1) repr vs str")
    v = Vector2(3, 4)
    print("print(v) -> uses __str__:", v)
    print("repr(v)  -> uses __repr__:", repr(v))

    banner("2) Operators become method calls")
    a = Vector2(1, 2)
    b = Vector2(10, 20)
    print("a + b =", a + b)         # __add__
    print("a * 3 =", a * 3)         # __mul__
    print("abs(v) =", abs(v))       # __abs__

    banner("3) Iteration / unpacking")
    x, y = v
    print("x, y =", x, y)

if __name__ == "__main__":
    main()
