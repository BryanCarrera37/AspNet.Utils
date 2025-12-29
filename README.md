# BryanCM.AspNet.Utils

This is a project dedicated only to define a set of common functionalities that can be used across multiple projects. These functionalities can be:

- Definitions of **Result Pattern**.
- Abstraction for **Error Definitions**.
- Helpers for:
    - **Enums** (e.g.: for get a Enum's value from a string)
    - **JSON Serialization/Deserialization**
- **Regex** definitions.
- **Injection of Helpers** as `Services (IServiceCollection)`.

This project is created as a **Package** in [**NuGet**](https://www.nuget.org/packages/BryanCM.AspNet.Utils) and [**GitHub Packages**](https://github.com/BryanCarrera37/AspNet.Utils/pkgs/nuget/BryanCM.AspNet.Utils) as `BryanCM.AspNet.Utils`.

## Table of Content
- [**Installation**](#installation)
- [**Features**](#features)
    - [**Implementation with Enums**](#implementation-with-enums)
    - [**Definition of Errors**](#definition-of-errors)
    - [**Usage of Result Pattern**](#usage-of-result-pattern)
        - [**In case of Success**](#in-case-of-success)
        - [**In case of Failure**](#in-case-of-failure)
    - [**Usage of Regex**](#usage-of-regex)
- [**Contribution**](#contribution)
    - [**Tests**](#tests)

## Installation

You can install the package using **NuGet**. Open the terminal and execute the following command:

```bash
dotnet add package BryanCM.AspNet.Utils
```

## Features

### Implementation with Enums

Imagine that you're creating an **API** that has an endpoint that receives a **Status Field** in its payload. Instead of sending a **number value** you can receive a **string value**. But, how can you get the real **Enum's value?**.

Simple. If you define/declare a `Enum` like this:

```csharp
public enum Status
{
    Created,
    InProgress,
    Done
}
```

... you can use this:

```csharp
using BryanCM.AspNet.Utils.Helpers;

var statusReceived = "created";
EnumHelper.GetFromString<Status>(statusReceived);
```

And how can you determine if a value is defined within an **Enum**?, just do the following putting all together:

```csharp
using BryanCM.AspNet.Utils.Helpers;

var statusReceived = "created";
if (!EnumHelper.IsInEnumNames<Status>(statusReceived)) { // Verification of Existence
    return;
}

var status = EnumHelper.GetFromString<Status>(statusReceived);
```

### Definition of Errors

You can define your own errors using an `Abstract Class` as the **Base**:

```csharp
using BryanCM.AspNet.Utils.Abstractions

public sealed static class PersonErrors : BaseErrors
{
    private static readonly string _scope = "Person";

    public static readonly Error NotFound = GetError(_scope, nameof(NotFound), "Person not found.");
}
```

### Usage of Result Pattern

#### In case of Success

```csharp
using BryanCM.AspNet.Utils.Abstractions;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}

Result.Success(); // Only to specify a case of success
Result<Person>.Success(new Person{
    Name = "Bryan Carrera",
    Age = 23
}); // To specify a case of success with data as the operation's outcome.
```

#### In case of Failure

```csharp
using BryanCM.AspNet.Utils.Abstractions;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}

Result.Failure(PersonErrors.NotFound); // or 👇
Result<Person>.Failure(PersonErrors.NotFound);
```

### Usage of Regex

```csharp
using BryanCM.AspNet.Utils.Regex;

var email = "john.doe@example.com";

if (RegexPatterns.EmailAddress.IsMatch(email))
{
    Console.WriteLine("[x]. Valid");
    return;
}

Console.WriteLine("[x]. Invalid");
```

## Contribution

Contributions are welcome! Please fork the repository and submit a pull request.

### Tests

This project uses [**xUnit**](https://xunit.net/) for **Unit Tests**.

To run the tests:

```bash
cd src\BryanCM.AspNet.Utils\Tests
dotnet tests
```