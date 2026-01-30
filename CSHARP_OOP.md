# 🎯 Object Oriented Programming Concepts (C# Focus)

This guide covers core OOP concepts with a specific focus on C# implementation.

---

## 🏗️ Classes & Objects

A **class** is a blueprint for creating objects. An **object** is an instance of a class with actual data.

### Visual Demo
**Class: Car**
*   **Attributes:** brand, model, year
*   **Methods:** start(), stop(), accelerate()

**↓ Creates ↓**

*   **Object 1:** Tesla Model 3, 2023
*   **Object 2:** Toyota Camry, 2022

---

## 🧬 Inheritance

Child classes inherit properties and methods from parent classes, promoting code reuse and hierarchical relationships.

### Visual Demo
`Vehicle` (Parent)
   ▼
`Car`, `Motorcycle`, `Truck` (Children)

```csharp
class Vehicle {
  // Common properties
}

class Car : Vehicle {
  // Inherits + adds specific features
}
```

---

## 🔒 Encapsulation

Bundling data and methods together while hiding internal details. Controls access through public/private modifiers.

### Example: BankAccount Class

**🔴 Private (Hidden):**
*   balance
*   accountNumber
*   pin

**🟢 Public (Accessible):**
*   deposit()
*   withdraw()
*   getBalance()

> Users can't directly access balance, only through controlled methods

---

## 🎭 Polymorphism

Same interface, different implementations. Objects can take many forms while sharing a common interface.

### Visual Demo
**Interface:** `makeSound()`

**↓ Implemented by ↓**

*   Dog: "Woof!"
*   Cat: "Meow!"
*   Cow: "Moo!"
*   Duck: "Quack!"

```javascript
animals.forEach(animal => {
  animal.makeSound(); // Different output per type
});
```

---

## 🎨 Abstraction

Hiding complex implementation details and showing only essential features. Simplifies interaction with objects.

### Visual Demo
*   **High Level:** `car.start()` ✨
    *   *User sees: Simple interface*
*   **↓ Hidden complexity ↓**
*   **Medium:** Check fuel, ignition system
*   **Low:** Spark plugs, fuel injection, ECU signals
    *   *System handles: Complex operations*

---

## 🧩 Composition

Building complex objects by combining simpler objects. "Has-a" relationship rather than "is-a".

### Visual Demo: Computer
*   **CPU** (Processor)
*   **RAM** (Memory)
*   **Storage** (Hard Drive)
*   **GPU** (Graphics)

```csharp
class Computer {
  cpu = new CPU();
  ram = new RAM();
  storage = new Storage();
}
```

---

# C# Specific Concepts

## 🎯 Properties (C#)

C# properties provide controlled access to fields with get/set accessors, combining the benefits of fields and methods.

### Properties vs Fields

```csharp
public class Person {
  // Auto-property (concise)
  public string Name { get; set; }

  // Property with validation
  private int _age;
  public int Age {
    get { return _age; }
    set {
      if (value >= 0 && value <= 150)
        _age = value;
    }
  }

  // Read-only property
  public string FullName { get; }
}
```

> **Benefits:** Encapsulation, validation, computed values, and clean syntax

---

## 📋 Interfaces (C#)

Contracts that define what a class must do (method signatures) without specifying how. Classes can implement multiple interfaces.

### IVehicle Interface

```csharp
public interface IVehicle {
  void Start();
  void Stop();
  int MaxSpeed { get; }
}

public class Car : IVehicle {
  public void Start() { /* implementation */ }
  public void Stop() { /* implementation */ }
  public int MaxSpeed { get; } = 200;
}
```

**Multiple Implementation:**
A single class (e.g., `Tesla`) can implement `IVehicle`, `IElectric`, and `IAutonomous`.

---

## 🏛️ Abstract Classes (C#)

Base classes that cannot be instantiated. Can contain both abstract methods (no implementation) and concrete methods (with implementation).

```csharp
public abstract class Animal {
  // Concrete method (has implementation)
  public void Breathe() {
    Console.WriteLine("Breathing...");
  }

  // Abstract method (must be implemented)
  public abstract void MakeSound();
}

public class Dog : Animal {
  public override void MakeSound() {
    Console.WriteLine("Woof!");
  }
}
```

| Abstract Class | Interface |
| :--- | :--- |
| Can have fields | No fields (pre-C# 8.0) |
| Can have constructors | No constructors |
| Single inheritance only | Multiple inheritance |

---

## 🔑 Access Modifiers (C#)

Keywords that control visibility and accessibility of classes, methods, and properties.

*   `public` - Accessible from anywhere
*   `protected` - Accessible within class and derived classes
*   `internal` - Accessible within same assembly
*   `protected internal` - Protected OR internal
*   `private` - Accessible only within the class
*   `private protected` - Protected AND internal (C# 7.2+)

```csharp
public class Example {
  public int PublicField;
  private int _privateField;
  protected int ProtectedField;
  internal int InternalField;
}
```

---

## 🔄 Overloading vs Overriding (C#)

*   **Overloading:** Multiple methods with same name but different parameters (Compile-time).
*   **Overriding:** Child class provides new implementation of parent method (Runtime).

### Method Overloading
```csharp
public class Calculator {
  // Same name, different parameters
  public int Add(int a, int b) { return a + b; }
  public double Add(double a, double b) { return a + b; }
  public int Add(int a, int b, int c) { return a + b + c; }
}
```

### Method Overriding
```csharp
public class Shape {
  public virtual void Draw() {
    Console.WriteLine("Drawing shape");
  }
}

public class Circle : Shape {
  public override void Draw() {
    Console.WriteLine("Drawing circle");
  }
}
```

---

## 📡 Delegates & Events (C#)

*   **Delegates:** Type-safe function pointers.
*   **Events:** Special delegates for publisher-subscriber pattern.

```csharp
// Delegate declaration
public delegate void NotifyHandler(string message);

public class Button {
  // Event based on delegate
  public event NotifyHandler OnClick;

  public void Click() {
    OnClick?.Invoke("Button clicked!");
  }
}

// Usage
Button btn = new Button();
btn.OnClick += (msg) => Console.WriteLine(msg);
```

*   **Publisher:** Raises events
*   **Event:** Communication
*   **Subscriber:** Handles events

---

## 🔍 LINQ & Extension Methods (C#)

*   **LINQ:** Language Integrated Query for data manipulation.
*   **Extension Methods:** Add methods to existing types without modifying them.

### LINQ Query
```csharp
var numbers = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

// Query syntax
var evenNumbers = from n in numbers
                  where n % 2 == 0
                  select n;

// Method syntax
var squared = numbers.Where(n => n > 5)
                  .Select(n => n * n);
```

### Extension Method
```csharp
public static class StringExtensions {
  public static bool IsValidEmail(this string str) {
    return str.Contains("@") && str.Contains(".");
  }
}

// Usage: extends string type
string email = "test@example.com";
bool valid = email.IsValidEmail();
```

---

## 🎁 Generics (C#)

Write type-safe code that works with any data type. Provides compile-time type checking and eliminates boxing/unboxing.

```csharp
// Generic class
public class Box<T> {
  private T _item;

  public void Store(T item) {
    _item = item;
  }

  public T Retrieve() {
    return _item;
  }
}

// Usage with different types
Box<int> intBox = new Box<int>();
Box<string> stringBox = new Box<string>();

// Generic constraints
public class Repository<T> where T : IEntity, new() {
  // T must implement IEntity and have parameterless constructor
}
```

> **Benefits:** Type safety, code reuse, better performance (no boxing)

---

## ⚡ Async/Await (C#)

Asynchronous programming pattern for non-blocking operations. Makes async code look and behave like synchronous code.

```csharp
public class DataService {
  // Async method returns Task
  public async Task<string> FetchDataAsync() {
    // Asynchronously wait for operation
    var result = await httpClient.GetStringAsync(url);
    return result;
  }
}

// Calling async method
var data = await dataService.FetchDataAsync();
Console.WriteLine(data);
```

*   **❌ Synchronous:** Blocks thread, Poor responsiveness, Wasted resources
*   **✅ Asynchronous:** Non-blocking, Better responsiveness, Efficient resources

---

## ✨ Why Use OOP?

*   **♻️ Reusability:** Write once, use many times through inheritance and composition
*   **🛡️ Security:** Encapsulation protects data from unauthorized access
*   **🔧 Maintainability:** Easy to modify and extend code without breaking existing functionality
*   **🧠 Modularity:** Break complex problems into manageable, organized pieces
