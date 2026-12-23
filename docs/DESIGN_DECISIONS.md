# Design Decisions

## 1. Purpose

This document describes the architectural decisions,
technical choices, assumptions and constraints of the
C# Practical Programming Assignment.

## 2. Development Environment

| Component | Selected Value |
|---|---|
| SDK | .NET SDK 11.0.101 |
| Target Framework | net10.0 |
| Language Version | C# 10.0 |
| Solution Format | .sln |
| Operating System | Windows |
| Terminal | Windows PowerShell 5.1 |
| Version Control | Git |
| Repository Hosting | GitHub |
| Testing Framework | xUnit |

The installed SDK is newer than the target framework.
.NET 10 is selected as the target platform.
C# 10 is selected to match the assignment knowledge level.

Compatibility must be confirmed through successful
restore, build, test and execution.

## 3. Solution Architecture

The solution contains three independent console
applications and one shared unit test project.

- EmployeeManagement
- OrderProcessing
- AsyncApiFetching
- CSharpPracticalAssignment.Tests

The console applications do not depend on each other.

The test project references all three applications.

## 4. Employee Management

### Architecture

- Models: Employee
- Data: In-memory employee seed data
- Services: Employee management operations
- Program: Console demonstration

### Design Decisions

- Use decimal for salary values.
- Use DateTime for joining dates.
- Use collections and LINQ for data processing.
- Seed at least 10 employees across 3 departments.
- Include employees with equal salaries.
- Calculate the second-highest distinct salary.
- Return all employees earning that salary.
- Handle empty collections gracefully.
- Handle fewer than two distinct salary values.
- Separate data processing from console output.

## 5. Order Processing

### Architecture

- Models: Order, Product, OrderStatus
- Interfaces: IOrderService, IDiscountService
- Services: OrderService, DiscountService
- Program: Console demonstration

### Design Decisions

- Use decimal for monetary values.
- Require positive product quantities.
- Require positive product prices.
- Require a non-empty customer name.
- Calculate totals from product line items.
- Avoid independently editable order totals.
- Separate discount calculation from order operations.
- Demonstrate constructor dependency injection.
- Validate operations before changing order state.

### Discount Rule

Apply a 10% discount when the subtotal is greater
than or equal to 1,000.

No discount is applied below the threshold.

### Order Status

Planned statuses:

- Pending
- Shipped
- Cancelled

Cancellation is rejected after shipping.

Cancelled orders must not be shipped or modified.

## 6. Async REST API Data Fetching

### Architecture

- Models: User, Post, Comment
- Services: ApiService
- Program: Console demonstration

### API Endpoints

- https://jsonplaceholder.typicode.com/users
- https://jsonplaceholder.typicode.com/posts
- https://jsonplaceholder.typicode.com/comments

### Design Decisions

- Use HttpClient for HTTP communication.
- Use async/await for asynchronous operations.
- Execute all three requests using Task.WhenAll.
- Deserialize JSON into typed models.
- Use System.Text.Json.
- Use CancellationToken.
- Configure a reasonable request timeout.
- Handle non-success HTTP status codes.
- Handle network errors and malformed JSON.
- Measure elapsed time using Stopwatch.
- Display a clear execution summary.
- Avoid hard-coded secrets.

### Proposed Timeout Configuration

- HTTP request timeout: 15 seconds.
- Overall operation cancellation: 20 seconds.

These values may be adjusted during implementation.

### Optional Improvements

- Group posts by user.
- Count comments per post.
- Retry transient HTTP failures.
- Test HTTP handling using a mocked HttpMessageHandler.

## 7. SOLID Principles

Apply SOLID principles where they improve maintainability.

- Single Responsibility Principle:
  Separate models, services and console output.

- Open/Closed Principle:
  Allow discount strategies to be replaced or extended.

- Liskov Substitution Principle:
  Preserve interface contracts in implementations.

- Interface Segregation Principle:
  Keep interfaces focused on their responsibilities.

- Dependency Inversion Principle:
  Depend on abstractions for replaceable business logic.

Avoid unnecessary abstraction and overengineering.

## 8. Error Handling

- Validate invalid inputs.
- Reject invalid business operations.
- Handle expected exceptions.
- Provide understandable error messages.
- Do not silently ignore unexpected failures.
- Document external API connectivity issues.

## 9. Testing Strategy

Use xUnit for automated testing.

Follow the Arrange, Act, Assert pattern.

Test:

- Normal operations.
- Boundary conditions.
- Empty collections.
- Duplicate salary values.
- Invalid inputs.
- Business rule violations.
- HTTP failures.
- Cancellation and timeout behavior.

HTTP unit tests should not depend on live API availability.

## 10. Git Workflow

The repository uses the following branches:

- main: Stable approved release.
- dev: Integration of reviewed changes.
- chore/initial-setup: Initial solution configuration.
- feature/employee-management: Task 1.
- feature/order-processing: Task 2.
- feature/async-api-fetching: Task 3.

Working branches are based on the latest dev branch.

Implementation pull requests target dev.

Changes are merged after review and approval.

The final release pull request targets main.

## 11. Continuous Integration

GitHub Actions will be configured to validate changes
targeting dev and main.

Planned checks:

- Restore dependencies.
- Build the solution.
- Run automated tests.

## 12. Constraints

- No database is required.
- No API key is required.
- Use in-memory collections.
- Keep the three applications independent.
- Prefer readable and maintainable code.
- Avoid unnecessary frameworks.
- Keep existing Event Management repositories unchanged
  during the original assignment.

## 13. Decision Status

These decisions define the planned implementation.

They must be validated during development and may be
updated through reviewed pull requests.

No implementation or test results are claimed
until verified.

## 14. Verified Initial Setup

Local verification date: 2026-12-23.

| Component | Verified Value |
|---|---|
| SDK | 11.0.101 |
| Runtime | 10.0.16 |
| Target Framework | net10.0 |
| Language Version | C# 10.0 |
| xUnit | 2.9.3 |
| VSTest Adapter | 3.1.4 |
| Microsoft.NET.Test.Sdk | 17.14.1 |
| Coverlet Collector | 6.0.4 |

### Testing Framework Decision

The xUnit v3 template selection returned exit code 103.

The default xUnit v2 template was selected after
successful template validation.

No SDK reinstallation was required.

### Local Verification Results

- NuGet restore: successful.
- Release build: successful.
- Solution projects: 4.
- Test project references: 3.
- Template tests passed: 1.
- Template tests failed: 0.
- Template tests skipped: 0.
- All three console applications launched successfully.

The template test verifies the testing infrastructure,
not the assignment business logic.

### Repository Configuration

- global.json defines the SDK selection.
- Directory.Build.props defines shared compiler settings.
- .editorconfig defines code formatting conventions.
- GitHub Actions validates pull requests targeting dev
  and main, and pushes to those branches.

Remote CI verification and mentor approval are pending.

