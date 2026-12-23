# C# Practical Programming Assignment

A practical C# learning project focused on LINQ, object-oriented programming, SOLID principles, dependency injection, asynchronous programming, REST API integration, error handling, and unit testing.

## Table of Contents

- [Author](#author)
- [Assignment](#assignment)
- [Project Objectives](#project-objectives)
- [Assignment Overview](#assignment-overview)
- [Development Progress](#development-progress)
- [Technical Requirements](#technical-requirements)
- [Planned Solution Structure](#planned-solution-structure)
- [Design Decisions and Assumptions](#design-decisions-and-assumptions)
- [Development Workflow](#development-workflow)
- [Code Review Process](#code-review-process)
- [Setup and Run](#setup-and-run)
- [Testing Strategy](#testing-strategy)
- [Evaluation Criteria](#evaluation-criteria)
- [Related Projects](#related-projects)
- [Future Integration](#future-integration)
- [Future Learning](#future-learning)
- [Project Status](#project-status)

## Author

- Developer: Amanzhol
- GitHub username: amanzhola
- GitHub profile: [github.com/amanzhola](https://github.com/amanzhola)

## Assignment

The original assignment requirements are available in:

[docs/ASSIGNMENT.md](docs/ASSIGNMENT.md)

Target level: Intermediate

Required knowledge: C# 6–10

Database: Not required

The assignment consists of three independent console applications developed within a single .NET solution.

## Project Objectives

- Strengthen practical C# and .NET knowledge.
- Practice classes, collections, and LINQ.
- Implement maintainable object-oriented business logic.
- Apply SOLID principles.
- Understand interfaces and constructor dependency injection.
- Work with asynchronous REST API requests.
- Practice JSON deserialization.
- Implement input validation and exception handling.
- Handle edge cases and external service failures.
- Practice unit testing.
- Follow a structured Git development and code review workflow.

## Assignment Overview

### Task 1 — Employee Management

Create an employee management application using in-memory collections and LINQ.

Requirements:

- Create an Employee model with Id, Name, Department, Salary, and JoiningDate.
- Seed at least 10 employees across 3 departments.
- Include employees with equal salaries.
- List employees with salary greater than 100,000.
- Group employees by department and calculate average salaries.
- Find the second-highest distinct salary.
- Display all employees earning the second-highest distinct salary.
- Sort employees by joining date, oldest first.
- Handle empty collections and fewer than two distinct salary values.

Skills:

- Classes
- Collections
- LINQ
- Filtering
- Grouping
- Sorting
- Aggregation
- Edge-case handling

### Task 2 — Order Processing

Build an in-memory order processing system.

Requirements:

- Create Order and Product models.
- Validate product quantities and prices.
- Calculate order totals from line items.
- Implement a documented discount rule.
- Support order cancellation.
- Reject cancellation once an order is shipped.
- Separate order operations and discount calculation through interfaces.
- Demonstrate constructor dependency injection.
- Display successful and rejected operations.

Skills:

- Object-oriented programming
- Interfaces
- Encapsulation
- SOLID principles
- Dependency injection
- Input validation
- Business rules

### Task 3 — Async REST API Data Fetching

Build a console application that retrieves data from JSONPlaceholder.

Endpoints:

- GET https://jsonplaceholder.typicode.com/users
- GET https://jsonplaceholder.typicode.com/posts
- GET https://jsonplaceholder.typicode.com/comments

Requirements:

- Use HttpClient and async/await.
- Execute all three requests concurrently using Task.WhenAll.
- Deserialize JSON responses into typed C# models.
- Display total counts for users, posts, and comments.
- Use CancellationToken.
- Configure a reasonable request timeout.
- Handle non-success HTTP status codes.
- Handle network errors and malformed responses.
- Measure execution time using Stopwatch.
- Display a clear execution summary.

Illustrative output:

```text
Users: 10 | Posts: 100 | Comments: 500 | Elapsed: 1.25 s
```

Actual execution time may vary.

Optional bonus requirements:

- Group posts by user.
- Count comments per post.
- Implement retry logic for transient failures.
- Test HTTP handling using a mocked HttpMessageHandler.

Skills:

- Asynchronous programming
- REST API integration
- HttpClient
- Task.WhenAll
- JSON deserialization
- Cancellation
- Timeout handling
- Exception handling
- Performance measurement

## Development Progress

| Component | Description | Status |
|---|---|---|
| Repository | GitHub repository creation | Completed |
| Git configuration | Local Git environment | Completed |
| Branch structure | main, dev, and initial setup branch | Created |
| Documentation | README, assignment, design decisions and integration plan | Prepared; review pending |
| Solution setup | .NET solution and four projects | Local build verified |
| Task 1 | Employee Management | Not started |
| Task 2 | Order Processing | Not started |
| Task 3 | Async REST API Data Fetching | Not started |
| Unit tests | xUnit infrastructure | 1 template test passed; business tests pending |
| CI | GitHub Actions | Configuration prepared; first run pending |
| Code review | Mentor feedback | Pending |
| Final release | Merge dev into main | Pending |

## Technical Requirements

### Development Environment

| Technology | Version or Description |
|---|---|
| Operating system | Windows |
| Terminal | Windows PowerShell 5.1 |
| Git | 2.53.0.windows.1 |
| Installed .NET SDK | 11.0.101 |
| Target framework | net10.0 |
| Local runtime | 10.0.16 |
| C# language | 10.0 (assignment knowledge level: C# 6–10) |
| Version control | Git |
| Repository hosting | GitHub |
| Testing framework | xUnit 2.9.3 |
| VSTest adapter | 3.1.4 |
| Microsoft.NET.Test.Sdk | 17.14.1 |
| coverlet.collector | 6.0.4 |
| CI | GitHub Actions; first run pending |

### Technologies

- C#
- .NET
- LINQ
- In-memory collections
- HttpClient
- System.Text.Json
- async/await
- CancellationToken
- Stopwatch
- Interfaces
- Constructor dependency injection
- xUnit 2.9.3

No SQL Server, local database, or API key is required.

Internet access is required for Task 3.

## Planned Solution Structure

```text
csharp-practical-assignment/
|
|-- .github/
|   `-- workflows/
|       `-- dotnet.yml
|
|-- docs/
|   |-- ASSIGNMENT.md
|   |-- DESIGN_DECISIONS.md
|   `-- INTEGRATION_PLAN.md
|
|-- src/
|   |-- EmployeeManagement/
|   |   |-- Models/
|   |   |-- Data/
|   |   |-- Services/
|   |   |-- EmployeeManagement.csproj
|   |   `-- Program.cs
|   |
|   |-- OrderProcessing/
|   |   |-- Models/
|   |   |-- Interfaces/
|   |   |-- Services/
|   |   |-- OrderProcessing.csproj
|   |   `-- Program.cs
|   |
|   `-- AsyncApiFetching/
|       |-- Models/
|       |-- Services/
|       |-- AsyncApiFetching.csproj
|       `-- Program.cs
|
|-- tests/
|   `-- CSharpPracticalAssignment.Tests/
|       |-- EmployeeManagement/
|       |-- OrderProcessing/
|       |-- AsyncApiFetching/
|       `-- CSharpPracticalAssignment.Tests.csproj
|
|-- Directory.Build.props
|-- global.json
|-- .editorconfig
|-- .gitignore
|-- CSharpPracticalAssignment.sln
`-- README.md
```

The solution, three console projects, test project and configuration files have been created. The Models, Data, Interfaces, Services and task-specific test directories shown above are planned for implementation. The test project currently contains UnitTest1.cs.

## Design Decisions and Assumptions

The following decisions are planned and will be validated during implementation:

- Use one solution containing three independent console applications.
- Use in-memory collections instead of a database.
- Separate models, services, and application entry points.
- Use decimal for monetary values.
- Calculate order totals from product line items.
- Validate input before modifying application state.
- Use interfaces where required to separate responsibilities.
- Demonstrate constructor dependency injection without unnecessary frameworks.
- Use typed models for JSON deserialization.
- Handle expected failures gracefully.
- Use automated tests to verify business rules and edge cases.
- Keep the implementation readable and maintainable.
- Avoid hard-coded secrets.

The proposed order discount rule is 10% for a subtotal greater than or equal to 1,000.

Final implementation decisions and assumptions will be documented as development progresses. See [Design Decisions](docs/DESIGN_DECISIONS.md) and [Future Integration Plan](docs/INTEGRATION_PLAN.md).

## Development Workflow

This project uses a development branch-based Git workflow.

### Branching Strategy

| Branch | Purpose | Merge Target |
|---|---|---|
| main | Stable and approved release | None |
| dev | Integration of reviewed changes | main |
| chore/initial-setup | Initial solution and project configuration | dev |
| feature/employee-management | Task 1 implementation | dev |
| feature/order-processing | Task 2 implementation | dev |
| feature/async-api-fetching | Task 3 implementation | dev |
| docs/final-documentation | Final documentation updates, if required | dev |

### Branching Flow

```text
main
  |
  `-- dev
       |
       |-- chore/initial-setup
       |-- feature/employee-management
       |-- feature/order-processing
       |-- feature/async-api-fetching
       `-- docs/final-documentation
```

Each working branch is based on the latest version of dev.

All implementation pull requests target dev.

The final release pull request targets main.

### Creating a Working Branch

```powershell
git switch dev
git pull --ff-only origin dev
git switch -c feature/employee-management
```

### Committing Changes

```powershell
git status
git diff
git add .
git diff --cached
git commit -m "feat: implement employee management"
git push -u origin feature/employee-management
```

### Commit Message Convention

| Prefix | Purpose |
|---|---|
| feat | New functionality |
| fix | Bug fixes |
| refactor | Code improvements without changing behavior |
| test | Automated tests |
| docs | Documentation |
| chore | Project and repository configuration |
| ci | Continuous integration configuration |
| style | Code formatting |

Example commit messages:

```text
chore: initialize solution and console projects
docs: add assignment requirements and initial README
feat: implement employee salary filtering
feat: implement order discount calculation
feat: implement concurrent API requests
test: add employee management unit tests
fix: address code review feedback
refactor: improve service organization
```

## Code Review Process

1. Create a working branch from dev.
2. Implement the required functionality.
3. Add or update unit tests.
4. Update the documentation.
5. Build and test the solution.
6. Commit and push the changes.
7. Create a pull request targeting dev.
8. Share the pull request with the mentor.
9. Address code review feedback.
10. Push corrections to the same working branch.
11. Obtain approval.
12. Merge the approved pull request into dev.
13. Synchronize the local dev branch.

### Pull Request Targets

| Pull Request | Base Branch | Compare Branch |
|---|---|---|
| Initial Setup | dev | chore/initial-setup |
| Task 1 | dev | feature/employee-management |
| Task 2 | dev | feature/order-processing |
| Task 3 | dev | feature/async-api-fetching |
| Final Documentation | dev | docs/final-documentation |
| Final Release | main | dev |

### Release Process

After all tasks have been completed, reviewed, and tested:

1. Verify all assignment requirements.
2. Run the complete test suite.
3. Update the final documentation.
4. Create a pull request from dev to main.
5. Obtain final approval.
6. Merge dev into main.
7. Submit the repository to the mentor.

Initial repository documentation is established before implementation.

After the initial repository setup, all implementation changes must be introduced through pull requests. Direct development on main and dev is avoided.

## Setup and Run

### Prerequisites

- Git
- .NET SDK 11.0.101 (or a compatible patch selected by global.json)
- .NET 10 runtime
- Internet access for Task 3
- A compatible C# development environment

### Clone the Repository

```powershell
git clone https://github.com/amanzhola/csharp-practical-assignment.git
cd csharp-practical-assignment
```

### Development Branch

```powershell
git switch dev
git pull --ff-only origin dev
```

### Verify the Environment

```powershell
git --version
dotnet --version
dotnet --list-sdks
```

### Restore Dependencies

```powershell
dotnet restore
```

### Build the Solution

```powershell
dotnet build
```

### Run Task 1

```powershell
dotnet run --project src/EmployeeManagement
```

### Run Task 2

```powershell
dotnet run --project src/OrderProcessing
```

### Run Task 3

```powershell
dotnet run --project src/AsyncApiFetching
```

### Run Automated Tests

```powershell
dotnet test
```

These commands have been verified locally on the initial setup branch. They become available on dev after the setup pull request is merged. Each console application currently prints Hello, World!; task implementation is pending.

## Testing Strategy

The xUnit 2.9.3 infrastructure is operational. One empty template test passed locally on 2026-12-23. This confirms test discovery and execution only; business-logic tests are still planned.

### Employee Management

- Salary filtering.
- Department grouping.
- Average salary calculation.
- Second-highest distinct salary.
- Employees with equal salaries.
- Joining date sorting.
- Empty employee collections.
- Fewer than two distinct salaries.

### Order Processing

- Valid order creation.
- Invalid product quantities.
- Invalid product prices.
- Subtotal calculation.
- Discount calculation.
- Discount threshold boundaries.
- Successful cancellation.
- Rejected cancellation after shipping.
- Dependency injection.

### Async REST API Data Fetching

- Successful HTTP responses.
- JSON deserialization.
- Non-success HTTP status codes.
- Network failures.
- Malformed JSON.
- Request cancellation.
- Request timeout.
- Mocked HTTP responses.

### Continuous Integration

GitHub Actions is configured to automate:

- Dependency restoration.
- Solution compilation.
- Automated test execution.

The workflow targets pushes and pull requests to dev and main. The first remote CI run is pending.

## Evaluation Criteria

| Criterion | Weight |
|---|---|
| Correctness and edge-case handling | 40% |
| Code organization, naming and maintainability | 25% |
| Appropriate use of C# features, LINQ and async/await | 20% |
| README, tests and clear demonstration | 15% |
| Total | 100% |

Tests are encouraged.

Bonus requirements are optional.

External API availability may affect Task 3. Connectivity issues will be documented if encountered.

## Related Projects

This assignment is part of my learning path toward full-stack .NET and Angular development.

### Event Management API

Backend repository:

[amanzhola/event-management-api — Sprint 1](https://github.com/amanzhola/event-management-api/tree/sprint-1)

### Event Management Frontend

Angular frontend repository:

[amanzhola/event-management-frontend](https://github.com/amanzhola/event-management-frontend)

The C# Practical Programming Assignment remains independent of these projects.

## Future Integration

After completing the original assignment and receiving mentor feedback, the acquired knowledge may be applied to the existing Event Management projects.

| Assignment | Potential Application |
|---|---|
| Employee Management | Event filtering, sorting, grouping, and analytics |
| Order Processing | Event booking, ticket processing, validation, and discounts |
| Async REST API Data Fetching | External service integration and asynchronous HTTP communication |

### Planned Backend Development

- Review the existing Event Management API architecture.
- Identify reusable programming approaches.
- Apply LINQ to event-related data.
- Apply interfaces and dependency injection.
- Implement relevant business rules.
- Improve asynchronous HTTP communication.
- Add validation and automated tests.

### Planned Frontend Development

- Review existing Angular components and services.
- Connect relevant Backend endpoints.
- Display filtered and sorted event data.
- Display event statistics.
- Support booking functionality if required.
- Handle loading states and API errors.

### Integration Constraints

- Complete the original assignment before integration.
- Preserve the independent console applications.
- Keep business rules on the Backend.
- Review the existing repositories before modifying them.
- Avoid duplicating existing functionality.
- Perform integration through separate working branches and pull requests.
- Introduce database integration only after the relevant learning session.

Future integration is optional and is not part of the original mentor assignment.

## Future Learning

- Database fundamentals
- SQL
- Entity Framework Core
- ASP.NET Core Web API
- REST API architecture
- Database relationships
- Backend validation
- Angular and .NET integration
- Integration testing
- Continuous integration

## Project Status

Initial solution setup — local restore, Release build, test execution and all three console launches verified on 2026-12-23. Pull request, CI verification and mentor approval are pending.

The three assignment implementations, business-logic tests and future integration have not been completed yet.
