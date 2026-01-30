\
"""
03_invariants_properties.py
Encapsulation & invariants: keep rules inside the object.

Run:
    python 03_invariants_properties.py
"""
from __future__ import annotations

def banner(title: str) -> None:
    print("\n" + "=" * 72)
    print(title)
    print("=" * 72)

class BankAccount:
    def __init__(self, owner: str, balance: int = 0):
        if balance < 0:
            raise ValueError("balance cannot start negative")
        self.owner = owner
        self._balance = balance  # underscore = "internal use" convention

    @property
    def balance(self) -> int:
        """Read-only view of balance (no direct setting)."""
        return self._balance

    def deposit(self, amount: int) -> None:
        if amount <= 0:
            raise ValueError("deposit must be > 0")
        self._balance += amount

    def withdraw(self, amount: int) -> None:
        if amount <= 0:
            raise ValueError("withdraw must be > 0")
        if amount > self._balance:
            raise ValueError("insufficient funds")
        self._balance -= amount

    def __repr__(self) -> str:
        return f"BankAccount(owner={self.owner!r}, balance={self._balance})"

def main() -> None:
    banner("1) The invariant: balance never negative")
    acct = BankAccount("Alex", balance=10)
    print(acct)

    banner("2) Use methods to keep rules in one place")
    acct.deposit(5)
    print("After deposit:", acct.balance)

    acct.withdraw(3)
    print("After withdraw:", acct.balance)

    banner("3) What happens if you break encapsulation?")
    # You *can* do this in Python, but you shouldn't.
    acct._balance = -999
    print("Now account is broken:", acct)

    banner("4) Fix by not touching internals directly")
    print("Rule of thumb: if you need to do this, add a method instead.")

if __name__ == "__main__":
    main()
