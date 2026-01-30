\
"""
06_inheritance_polymorphism.py
Inheritance, polymorphism, and super().

Run:
    python 06_inheritance_polymorphism.py
"""
from __future__ import annotations
from abc import ABC, abstractmethod

def banner(title: str) -> None:
    print("\n" + "=" * 72)
    print(title)
    print("=" * 72)

class Animal(ABC):
    def __init__(self, name: str):
        self.name = name

    @abstractmethod
    def speak(self) -> str:
        raise NotImplementedError

    def intro(self) -> str:
        # a shared method
        return f"I am {self.name} and I say {self.speak()}"

class Dog(Animal):
    def speak(self) -> str:
        return "woof"

class Cat(Animal):
    def speak(self) -> str:
        return "meow"

class LoudDog(Dog):
    def speak(self) -> str:
        # reuse parent behavior but change it
        base = super().speak()   # calls Dog.speak
        return base.upper() + "!!!"

def main() -> None:
    banner("1) Polymorphism: same method name, different behavior")
    animals: list[Animal] = [Dog("Fido"), Cat("Mimi"), LoudDog("Rex")]
    for a in animals:
        print(a.intro())

    banner("2) MRO (method resolution order)")
    print("LoudDog MRO:", [cls.__name__ for cls in LoudDog.mro()])

    banner("3) Adult advice")
    print("- Inheritance is powerful and easy to overuse.")
    print("- Prefer composition unless 'is-a' is truly correct.")

if __name__ == "__main__":
    main()
