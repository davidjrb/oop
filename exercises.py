\
"""
exercises.py
Do these in order. Each section has a small goal.

Run:
    python exercises.py

Rules:
- Don't look up answers online during the flight.
- If stuck: print(), repr(), type(), dir(), help() are your friends.
"""
from __future__ import annotations
from dataclasses import dataclass, field

# -------------------------------------------------------------------
# Exercise 1: Make a tiny class
# Goal: implement a class that stores temperature in Celsius
# and can convert to Fahrenheit.
# -------------------------------------------------------------------

class Temperature:
    def __init__(self, celsius: float):
        self.celsius = float(celsius)

    def fahrenheit(self) -> float:
        # TODO: implement conversion
        return self.celsius * 9/5 + 32

def test_ex1():
    t = Temperature(0)
    assert t.fahrenheit() == 32
    t = Temperature(100)
    assert t.fahrenheit() == 212

# -------------------------------------------------------------------
# Exercise 2: Enforce an invariant
# Goal: a Counter that can never go below 0
# - inc(n) increases
# - dec(n) decreases but cannot go negative (raise ValueError)
# -------------------------------------------------------------------

class Counter:
    def __init__(self, value: int = 0):
        if value < 0:
            raise ValueError("value cannot be negative")
        self._value = value

    @property
    def value(self) -> int:
        return self._value

    def inc(self, n: int = 1) -> None:
        if n < 0:
            raise ValueError("n must be >= 0")
        self._value += n

    def dec(self, n: int = 1) -> None:
        if n < 0:
            raise ValueError("n must be >= 0")
        if self._value - n < 0:
            raise ValueError("counter cannot go negative")
        self._value -= n

def test_ex2():
    c = Counter()
    c.inc(3)
    assert c.value == 3
    c.dec(2)
    assert c.value == 1
    try:
        c.dec(2)
        assert False, "Expected ValueError"
    except ValueError:
        pass

# -------------------------------------------------------------------
# Exercise 3: Dunder methods
# Goal: implement __repr__ and __add__ for a Money class
# Money(199, "CAD") + Money(1, "CAD") -> Money(200, "CAD")
# If currency differs -> raise ValueError
# -------------------------------------------------------------------

@dataclass(frozen=True)
class Money:
    cents: int
    currency: str = "CAD"

    def __add__(self, other: "Money") -> "Money":
        if self.currency != other.currency:
            raise ValueError("currency mismatch")
        return Money(self.cents + other.cents, self.currency)

    def __repr__(self) -> str:
        return f"Money(cents={self.cents}, currency={self.currency!r})"

def test_ex3():
    a = Money(199, "CAD")
    b = Money(1, "CAD")
    assert a + b == Money(200, "CAD")
    try:
        _ = Money(1, "CAD") + Money(1, "USD")
        assert False, "Expected ValueError"
    except ValueError:
        pass

# -------------------------------------------------------------------
# Exercise 4: Composition
# Goal: A Playlist HAS Songs, not "is-a Song"
# - add_song(song)
# - total_seconds()
# -------------------------------------------------------------------

@dataclass(frozen=True)
class Song:
    title: str
    seconds: int

class Playlist:
    def __init__(self, name: str):
        self.name = name
        self._songs: list[Song] = []

    def add_song(self, song: Song) -> None:
        if song.seconds <= 0:
            raise ValueError("song length must be positive")
        self._songs.append(song)

    def total_seconds(self) -> int:
        return sum(s.seconds for s in self._songs)

def test_ex4():
    pl = Playlist("Road Trip")
    pl.add_song(Song("A", 100))
    pl.add_song(Song("B", 200))
    assert pl.total_seconds() == 300

# -------------------------------------------------------------------

def run_all_tests() -> None:
    test_ex1()
    test_ex2()
    test_ex3()
    test_ex4()
    print("✅ All exercise tests passed.")

if __name__ == "__main__":
    run_all_tests()
