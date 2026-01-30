# Object-Oriented Programming (OOP) in C# — A Practical Guide

This guide introduces **Object-Oriented Programming (OOP) in C#** in a clear, practical way.  
It is designed for people who want to **build solid mental models**, not memorize syntax.

The material focuses on:
- short explanations
- runnable examples
- visual diagrams (PNG)
- small exercises
- a simple project you can extend

Everything works using the **.NET 6+ SDK**.

---

## How to use this guide

You can work through this material at your own pace.

Suggested approach:
1. Read each section in order.
2. Run the corresponding C# files.
3. Pause to experiment with small changes.
4. Focus on *understanding behavior*, not perfection.

### Running the Examples

Since this is a C# project, you can run specific examples by selecting the **Startup Object** (the Class containing Main).

Example workflow:
```bash
# Run 00_SetupCheck
dotnet run --property:StartupObject=OOP.Program00

# Run 01_ReferencesAndObjects
dotnet run --property:StartupObject=OOP.Program01

# Run 02_ClassBasics
dotnet run --property:StartupObject=OOP.Program02
```

Alternatively, if you have `dotnet-script` installed, you can run `.cs` files directly, but the project structure above is recommended.

---

## A reasonable learning path

This material can be worked through in several short sessions or a few longer ones.  
The goal is **functional understanding**, not mastery on the first pass.

### 1. References, objects, and values
Run: `dotnet run --property:StartupObject=OOP.Program01`

Key ideas:
- Class variables are **references**, not containers.
- Structs (Value Types) are copied on assignment.
- Objects have identity, type, and value.

Visual:
![Names point to objects](images/names_objects.png)

---

### 2. Classes, instances, and `this`
Run: `dotnet run --property:StartupObject=OOP.Program02`

You’ll learn:
- what classes actually are
- how instances are created (`new`)
- what `this` really means (implicit argument)

Visual:
![Method call rewritten](images/self_call.png)

---

### 3. Encapsulation, Properties, and Invariants
Run: `dotnet run --property:StartupObject=OOP.Program03`

This section explains:
- why properties (`get`/`set`) exist
- how objects protect their own state
- how rules stay consistent as code grows

---

### 4. Special Methods and Operators
Run: `dotnet run --property:StartupObject=OOP.Program04`

You’ll see how C# lets objects behave naturally with:
- `ToString()`
- Operator Overloading (`operator +`)
- Deconstruction (`Deconstruct`)

---

### 5. Static vs Instance members
Run: `dotnet run --property:StartupObject=OOP.Program05`

This explains shared state vs per-object state.

Visual:
![Class vs instance attributes](images/class_instance_attrs.png)

---

### 6. Inheritance and polymorphism
Run: `dotnet run --property:StartupObject=OOP.Program06`

Topics:
- “is-a” relationships
- shared interfaces (`abstract class` vs `interface`)
- `virtual` and `override`

Visual:
![Inheritance and MRO](images/inheritance_mro.png)

---

### 7. Composition (often the better choice)
Run: `dotnet run --property:StartupObject=OOP.Program07`

Most real systems are built with composition:
- objects that *contain* other objects
- simpler reasoning
- fewer hidden side effects

Visual:
![Composition](images/composition.png)

---

### 8. Records (Data Objects)
Run: `dotnet run --property:StartupObject=OOP.Program08`

You’ll build:
- simple data objects using `record`
- immutable structures
- clean string representations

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

## References vs Objects

In C#, classes are **Reference Types**. Variables hold a reference (pointer) to the object location in memory.

This explains:
- why assignment doesn’t copy the whole object
- why changes to one reference affect another

Example:
```csharp
var a = new List<int> { 1, 2 };
var b = a;
b.Add(3);
Console.WriteLine(string.Join(",", a));  // 1, 2, 3
```

---

## Classes and instances

- A **class** defines behavior and structure
- An **instance** is a concrete object created from that class

```csharp
public class Dog
{
}

var fido = new Dog();
```

---

## What `this` means

When you write:
```csharp
fido.Bark(3);
```

The compiler treats it similar to:
```csharp
Dog.Bark(fido, 3);
```

`this` is simply:
> the object the method is acting on

---

## Encapsulation and Invariants

Encapsulation means:
- state lives inside objects
- changes go through methods/properties
- rules are enforced consistently

An **invariant** is a rule that must always hold, such as:
- a balance not going negative
- a count not dropping below zero

Placing invariants inside properties/methods keeps systems reliable.

```csharp
private int _balance;
public int Balance 
{
    get => _balance;
    private set { if (value < 0) throw ...; _balance = value; }
}
```

---

## Static vs Instance members

- **Instance members** belong to one object
- **Static members** are shared by the class

---

## Inheritance and Polymorphism

Inheritance models specialization:
```csharp
public abstract class Animal 
{
    public abstract void Speak();
}
```

Polymorphism lets different objects respond to the same method:
```csharp
var animals = new List<Animal> { new Dog(), new Cat() };
foreach (var a in animals) 
{
    a.Speak();
}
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

## Records

When a class mostly stores data, `record` reduces boilerplate:

```csharp
public record Point(double X, double Y);
```

It automatically provides:
- constructors
- readable `ToString`
- value-based equality

---

# Exercises and project

The exercises progress from simple to more challenging.
The project (ProjectInventory) ties everything together:
- state ownership
- rule enforcement
- object collaboration

Work incrementally. Run code often.
