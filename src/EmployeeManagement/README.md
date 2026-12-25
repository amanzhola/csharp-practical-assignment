# Task 1 — Employee Management

## Overview

This console application demonstrates C# classes, in-memory collections, LINQ queries, salary calculations, sorting, and edge-case handling.

## Requirements

The implementation addresses requirements 1–5 of the original assignment:

1. List employees with salary greater than 100,000.
2. Calculate average salary by department.
3. Find all employees earning the second-highest distinct salary.
4. Sort employees by joining date, oldest first.
5. Handle empty collections and insufficient distinct salary values.

## Project Structure

- `Models/Employee.cs` — employee model.
- `Models/DepartmentSalarySummary.cs` — typed department salary summary.
- `Data/EmployeeData.cs` — sample employee data.
- `Services/EmployeeService.cs` — LINQ operations.
- `Program.cs` — console demonstration.

## Setup and Run

From the repository root:

```powershell
dotnet run --project src/EmployeeManagement/EmployeeManagement.csproj
```

## Design Decisions

- Employee data is stored in memory.
- The sample dataset contains ten employees across three departments.
- Monetary values use decimal.
- Joining dates use DateTime.
- Init-only properties prevent accidental modification after initialization.
- IEnumerable is used for service input parameters.
- LINQ operations are separated from console output.
- Empty collections return empty results.
- Null collections are rejected with ArgumentNullException.
- No database or external dependencies are required.

## Expected Results

- Total employees: 10.
- Employees earning more than 100,000: 7.
- IT average salary: 155,000.00.
- HR average salary: 100,000.00.
- Finance average salary: 136,666.67.
- Second-highest distinct salary: 150,000.00.
- Employees earning that salary: Aman and Alice.

## Testing

The shared xUnit project contains tests for salary filtering, department averages, distinct salary calculations, sorting, empty collections, null inputs, and other boundary conditions.

Run the tests from the repository root:

```powershell
dotnet test CSharpPracticalAssignment.sln
```

## Future Integration

The LINQ techniques demonstrated in this application may later be adapted to the Event Management backend for:

- Event filtering.
- Category grouping.
- Ticket price statistics.
- Distinct category and price selection.
- Event date sorting.

This integration is optional and subject to mentor approval after the database session.

No changes to the existing Backend Sprint 1 or Angular Frontend are included in this task.

## Known Limitations

Employee data is not persisted between application runs. The application is a console-based demonstration rather than a complete employee management platform.

## Seed Data Strategy

The application uses deterministic in-memory seed data.

Each call to EmployeeData.GetEmployees() creates a new
collection containing the same ten employees.

The dataset is intentionally designed to cover:

- Ten employees across three departments.
- Different department sizes.
- Duplicate highest salaries of 200,000.
- Duplicate second-highest salaries of 150,000.
- A salary exactly equal to the 100,000 threshold.
- Salaries below and above the threshold.
- Unsorted joining dates.

The service operates on supplied collections rather than
hard-coded expected results.

Independent collections ensure repeatable demonstrations
and isolated unit tests.

## Average Salary and Statistical Considerations

Average salary is calculated using the arithmetic mean,
as required by the assignment.

For example, salaries of 100,000, 100,000, and 1,000,000
produce an arithmetic mean of 400,000.

Although mathematically correct, the mean can be influenced
by unusually high or low salaries.

The median in this example is 100,000 and may better
represent a typical employee salary.

The application does not exclude high salaries or replace
the arithmetic mean with the median.

Additional statistical measures may be considered in future
backend analytics if required by the business requirements.
