# C# Software Testing and Debugging Project

## Project overview
This project demonstrates unit testing and debugging using a small C# calculator module and the xUnit testing framework.

## Requirements
- .NET 8 SDK
- Internet connection on the first test run to restore NuGet packages

## Project structure
- `CalculatorModule/Calculator.cs` — arithmetic module
- `CalculatorModule.Tests/CalculatorTests.cs` — xUnit unit tests
- `Software_Testing_Debugging_Report.docx` — detailed report

## Run the tests
Open a terminal in this folder and run:

```bash
dotnet test CalculatorModule.Tests/CalculatorModule.Tests.csproj
```

The tests cover normal positive and negative values, zero, division by zero, non-finite division inputs, and integer overflow/underflow.

## Notes
The report describes representative defects considered during debugging and the corresponding safeguards implemented in the final code. Run the command above in an environment with the .NET 8 SDK to obtain the actual test execution result.
