# Lab3SebastienR

Simple C# console application for UML Lab 3.

## Topic
A `Smartphone` class.

## Requirements covered
- C# console application
- Custom class
- Private fields
- Public properties with getters and setters
- Parameterless and parameterized constructors
- At least one method
- Objects instantiated in `Main()`
- Methods called and demonstrated
- PascalCase naming

## Class
`Smartphone`

### Properties
- `Brand`
- `Model`
- `BatteryLevel`

### Methods
- `ChargeBattery(int amount)`
- `ShowInfo()`

## Run
```bash
cd Lab3SebastienR
dotnet run
```

## Simple oral presentation
“This is a simple C# console application. I created a Smartphone class with three private fields and three public properties using getters and setters. The BatteryLevel setter validates the value so it stays between 0 and 100. I created a default constructor and a parameterized constructor. I added two methods: ChargeBattery and ShowInfo. In Main, I instantiate two Smartphone objects and call the methods to demonstrate the class.”

## Quick Q&A

**What is a class?**  
A class is a blueprint used to create objects.

**What is an object?**  
An object is an instance of a class.

**Why private fields?**  
They protect the internal data of the object.

**Why public properties?**  
They provide controlled access to private fields through getters and setters.

**What is a constructor?**  
A constructor initializes a new object.

**What is a method?**  
A method defines the behavior of an object.

**Why PascalCase?**  
It follows the C# naming convention for classes, methods and properties.

**What does the BatteryLevel setter do?**  
It keeps the battery level between 0 and 100.
