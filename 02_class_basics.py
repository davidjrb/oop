\
"""
02_class_basics.py
Classes, instances, methods, `self`, and __init__.

Run:
    python 02_class_basics.py
"""
from __future__ import annotations

def banner(title: str) -> None:
    print("\n" + "=" * 72)
    print(title)
    print("=" * 72)

class Dog:
    species = "Canis familiaris"  # class attribute (shared)

    def __init__(self, name: str, energy: int = 5):
        # instance attributes (per-object)
        self.name = name
        self.energy = energy

    def bark(self, times: int = 1) -> None:
        print(f"{self.name}:", "woof " * times)

    def walk(self) -> None:
        if self.energy <= 0:
            print(f"{self.name} is too tired.")
            return
        self.energy -= 1
        print(f"{self.name} goes for a walk. energy={self.energy}")

def main() -> None:
    banner("1) Create objects (instances)")
    fido = Dog("Fido")
    luna = Dog("Luna", energy=2)
    print("fido:", fido)
    print("luna:", luna)
    print("type(fido):", type(fido))

    banner("2) Methods use `self` (the instance)")
    fido.bark(2)
    luna.walk()
    luna.walk()
    luna.walk()

    banner("3) What `self` really means (method call rewriting)")
    # This:
    fido.bark(1)

    # Is basically this:
    Dog.bark(fido, 1)

    banner("4) Class attribute vs instance attribute")
    print("Dog.species:", Dog.species)
    print("fido.species:", fido.species)
    print("luna.species:", luna.species)

    # Overriding on one instance:
    fido.species = "mystery dog"
    print("\nAfter: fido.species = 'mystery dog'")
    print("Dog.species:", Dog.species)
    print("fido.species:", fido.species, "(instance override)")
    print("luna.species:", luna.species, "(still sees class attribute)")

if __name__ == "__main__":
    main()
