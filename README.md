# Object-Oriented Programming (OOP) in Python — A Practical Guide

This guide introduces **Object-Oriented Programming (OOP) in Python** in a clear, practical way.  
It is designed for people who want to **build solid mental models**, not memorize syntax.

The material focuses on:
- short explanations
- runnable examples
- visual diagrams (PNG)
- small exercises
- a simple project you can extend

Everything works using the **Python standard library**. Optional tools are listed separately.

---

## How to use this guide

You can work through this material at your own pace.

Suggested approach:
1. Read each section in order.
2. Run the corresponding Python files.
3. Pause to experiment with small changes.
4. Focus on *understanding behavior*, not perfection.

Example workflow:
```bash
python 00_setup_check.py
python 01_names_objects.py
python 02_class_basics.py
...
```

If you have IPython installed, you may find it useful for experimentation:
```bash
ipython
```

---

## Optional tools (not required)

These tools are **not necessary**, but many people find them helpful when learning and experimenting:

- **ipython** — improved interactive shell
- **pytest** — cleaner testing than `unittest`
- **rich** — clearer terminal output
- **ruff** — fast linter
- **black** — automatic code formatting
- **mypy** — optional type checking

Install (when online):
```bash
python -m pip install -U ipython pytest rich ruff black mypy
```

Python also includes useful **offline help**:
- `help(SomeClass)`
- `python -m pydoc collections`
- `python -m pydoc -b` (local documentation server)

---

## A reasonable learning path

This material can be worked through in several short sessions or a few longer ones.  
The goal is **functional understanding**, not mastery on the first pass.

### 1. Names, objects, and mutability
Run: `01_names_objects.py`

Key ideas:
- Names are **references**, not containers.
- Objects have identity, type, and value.
- Mutability explains many surprising behaviors.

Visual:
![Names point to objects](images/names_objects.png)

---

### 2. Classes, instances, and `self`
Run: `02_class_basics.py`

You’ll learn:
- what classes actually are
- how instances are created
- what `self` really means

Visual:
![Method call rewritten](images/self_call.png)

---

### 3. Encapsulation and invariants
Run: `03_invariants_properties.py`

This section explains:
- why methods exist
- how objects protect their own state
- how rules stay consistent as code grows

---

### 4. Special (“dunder”) methods
Run: `04_dunder_methods.py`

You’ll see how Python lets objects behave naturally with:
- printing
- comparisons
- arithmetic
- container behavior

---

### 5. Class attributes vs instance attributes
Run: `05_class_vs_instance.py`

This is a common source of bugs.

Visual:
![Class vs instance attributes](images/class_instance_attrs.png)

---

### 6. Inheritance and polymorphism
Run: `06_inheritance_polymorphism.py`

Topics:
- “is-a” relationships
- shared interfaces
- when inheritance helps — and when it hurts

Visual:
![Inheritance and MRO](images/inheritance_mro.png)

---

### 7. Composition (often the better choice)
Run: `07_composition.py`

Most real systems are built with composition:
- objects that *contain* other objects
- simpler reasoning
- fewer hidden side effects

Visual:
![Composition](images/composition.png)

---

### 8. Dataclasses and a small project
Run: `08_dataclasses.py`  
Then: `project_inventory.py`

You’ll build:
- simple data objects
- rule-enforcing classes
- objects that collaborate cleanly

---

# Core Concepts (Plain English)

## What OOP is really about

**OOP groups data and behavior together** so systems stay understandable as they grow.

Instead of passing many related variables between functions, you create objects that:
- own their data
- enforce their rules
- expose meaningful operations

This helps with:
- correctness
- reuse
- readability
- long-term maintenance

---

## Names vs objects

In Python, names **refer to objects** — they don’t contain them.

This explains:
- why assignment doesn’t copy data
- why mutations can affect multiple variables
- why bugs appear when objects are shared unintentionally

Example:
```python
a = [1, 2]
b = a
b.append(3)
print(a)  # [1, 2, 3]
```

---

## Classes and instances

- A **class** defines behavior and structure
- An **instance** is a concrete object created from that class

```python
class Dog:
    pass

fido = Dog()
```

---

## What `self` means

When you write:
```python
fido.bark(3)
```

Python internally treats it like:
```python
Dog.bark(fido, 3)
```

`self` is simply:
> the object the method is acting on

---

## Encapsulation and invariants

Encapsulation means:
- state lives inside objects
- changes go through methods
- rules are enforced consistently

An **invariant** is a rule that must always hold, such as:
- a balance not going negative
- a count not dropping below zero

Placing invariants inside methods keeps systems reliable.

---

## Class vs instance attributes

- **Instance attributes** belong to one object
- **Class attributes** are shared

Common mistake:
```python
class Example:
    items = []

a = Example()
b = Example()
a.items.append(1)
print(b.items)  # [1]
```

Fix: initialize per-instance state in `__init__`.

---

## Inheritance and polymorphism

Inheritance models specialization:
```python
class Animal:
    def speak(self):
        raise NotImplementedError
```

Polymorphism lets different objects respond to the same method:
```python
animals = [Dog(), Cat()]
for a in animals:
    print(a.speak())
```

Important rule:
> Use inheritance sparingly and intentionally.

---

## Composition

Composition models *has-a* relationships:
- a `Car` has an `Engine`
- an `Order` has `LineItems`

This approach usually leads to clearer, more flexible designs.

---

## Dataclasses

When a class mostly stores data, `@dataclass` reduces boilerplate:

```python
from dataclasses import dataclass

@dataclass
class Point:
    x: float
    y: float
```

It automatically provides:
- constructors
- readable representations
- optional comparison and immutability

---

# Exercises and project

The exercises progress from simple to more challenging.
The project ties everything together:
- state ownership
- rule enforcement
- object collaboration

Work incrementally. Run code often.

---

## Key takeaways

If you remember only a few things:

1. Names point to objects.
2. Methods receive the instance as `self`.
3. `__init__` sets state; it doesn’t create the object.
4. Instance attributes are per-object; class attributes are shared.
5. Enforce rules inside methods.
6. Prefer composition unless “is-a” truly fits.
