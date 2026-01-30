\
"""
07_composition.py
Composition: objects collaborating instead of inheriting.

Run:
    python 07_composition.py
"""
from __future__ import annotations
from dataclasses import dataclass

def banner(title: str) -> None:
    print("\n" + "=" * 72)
    print(title)
    print("=" * 72)

@dataclass
class Engine:
    horsepower: int

    def start(self) -> str:
        return f"Engine started ({self.horsepower}hp)"

@dataclass
class Car:
    model: str
    engine: Engine  # Car HAS an Engine (composition)

    def start(self) -> None:
        print(f"{self.model}: {self.engine.start()}")

def main() -> None:
    banner("Car has-an Engine")
    civic = Car("Civic", Engine(158))
    civic.start()

    banner("Swap parts easily (composition is flexible)")
    civic.engine = Engine(500)
    civic.start()

if __name__ == "__main__":
    main()
