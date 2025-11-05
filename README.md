# FizzBuzzApp

**Generate FizzBuzz sequence in C# and test it with xUnit.**

A simple .NET 8 console app that prints the FizzBuzz sequence from 1 to 100.  
Includes a library with unit tests to ensure everything works correctly.

---

## Features

- Prints numbers 1–100, replacing:  
  - `"Fizz"` for multiples of 3  
  - `"Buzz"` for multiples of 5  
  - `"FizzBuzz"` for multiples of both 3 and 5  
- Fully tested with xUnit:  
  - Single number checks  
  - Sequence length verification  
  - Spot checks on key positions  

---

## Getting Started

### 1. Clone the repo:

```bash
git clone https://github.com/rhyanaustin/FizzBuzzApp.git
cd FizzBuzzSolution
```

### 2. Build the solution:
   
```bash
dotnet build
```

### 3. Run the app:
   
```bash
dotnet run --project FizzBuzzApp
```


### 4. Run tests:
   
```bash
dotnet test
```

## Project Structure

```text
FizzBuzzSolution/
├── FizzBuzzApp/           # Main console app
│   ├── Program.cs         # Entry point
│   └── FizzBuzz.cs        # FizzBuzz logic
├── FizzBuzzApp.Tests/     # xUnit test project
│   └── FizzBuzzTests.cs   # Tests for FizzBuzz logic
└── FizzBuzzSolution.sln   # Solution file

