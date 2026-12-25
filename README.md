# C# Practical Programming Assignment

A practical C# learning project covering LINQ, object-oriented programming, SOLID principles, constructor dependency injection, asynchronous REST API communication, error handling, and unit testing.

**Author:** [Amanzhol (amanzhola)](https://github.com/amanzhola)

## Assignment and Documentation

Target level: Intermediate. C# knowledge: versions 6–10. No database is required.

- [Original assignment and evaluation criteria](docs/ASSIGNMENT.md)
- [Technical design decisions](docs/DESIGN_DECISIONS.md)
- [Future integration plan](docs/INTEGRATION_PLAN.md)

## Applications and Progress

| Component | Scope | Status |
|---|---|---|
| Initial solution setup | Solution, projects, tests, CI and documentation | [PR #5](https://github.com/amanzhola/csharp-practical-assignment/pull/5) submitted for review |
| [Task 1 — Employee Management](src/EmployeeManagement/README.md) | LINQ filtering, grouping, aggregation, sorting and edge cases | Implemented; local verification and review in progress |
| Task 2 — Order Processing | Order models, validation, discounts, cancellation, interfaces and dependency injection | Planned |
| Task 3 — Async REST API Data Fetching | Concurrent HTTP requests, typed JSON models, cancellation, timeout and error handling | Planned |
| Final release | Reviewed and tested solution | Pending |

Task 1 uses deterministic in-memory seed data. Its dedicated README describes requirements, expected results, testing, statistical considerations and potential backend applications. Task 2 and Task 3 documentation will be added with their implementations.

## Technical Requirements

| Technology | Configuration |
|---|---|
| .NET SDK | 11.0.101, compatible patch selection via global.json |
| Target framework | net10.0 |
| Runtime | .NET 10 (locally verified with 10.0.16) |
| C# | 10.0 |
| Testing | xUnit 2.9.3, VSTest adapter 3.1.4 |
| CI | GitHub Actions |
| Local environment | Windows, PowerShell 5.1, Git 2.53.0.windows.1 |

No SQL Server, local database or API key is required. Internet access is required for dependency restoration and Task 3 API requests.

## Solution Structure

```text
csharp-practical-assignment/
|-- .github/workflows/dotnet.yml
|-- docs/
|   |-- ASSIGNMENT.md
|   |-- DESIGN_DECISIONS.md
|   `-- INTEGRATION_PLAN.md
|-- src/
|   |-- EmployeeManagement/
|   |   |-- Data/
|   |   |-- Models/
|   |   |-- Services/
|   |   |-- EmployeeManagement.csproj
|   |   |-- Program.cs
|   |   `-- README.md
|   |-- OrderProcessing/
|   `-- AsyncApiFetching/
|-- tests/CSharpPracticalAssignment.Tests/
|   |-- EmployeeManagement/
|   `-- CSharpPracticalAssignment.Tests.csproj
|-- Directory.Build.props
|-- global.json
|-- .editorconfig
|-- .gitignore
|-- CSharpPracticalAssignment.sln
`-- README.md
```

The three console projects are independent. Task 2 and Task 3 currently contain initial project scaffolding.

## Setup and Run

Clone the repository and select the branch containing the implementation to review. During development, main contains the stable release and may not yet contain the applications.

```powershell
git clone https://github.com/amanzhola/csharp-practical-assignment.git
cd csharp-practical-assignment
git switch --track origin/feature/employee-management
```

The Task 1 branch must be pushed before the branch-selection command is available to other users. After the reviewed changes are merged, use dev or the final main release instead.

```powershell
dotnet restore CSharpPracticalAssignment.sln
dotnet build CSharpPracticalAssignment.sln --configuration Release
dotnet run --project src/EmployeeManagement --configuration Release --no-build
dotnet test CSharpPracticalAssignment.sln --configuration Release --no-build --no-restore
```

Task 2 and Task 3 can be launched using their respective project directories once implemented.

## Design and Testing

The solution uses in-memory collections, decimal monetary values, separated models and services, and automated tests. Task 2 will use constructor dependency injection and a documented discount rule. Task 3 will use HttpClient, typed JSON models and concurrent asynchronous requests.

Task 1 tests cover salary filtering, threshold boundaries, department averages, distinct salary ranking, sorting, empty and null collections, and insufficient distinct salaries. All 13 Employee Management tests passed locally, including statistical and deterministic seed-data tests.

GitHub Actions is configured to restore, build and test pull requests and pushes targeting dev and main. Remote CI status is tracked on the relevant pull request.

## Development and Review Workflow

The mentor selected a separate initial setup review followed by individual task reviews.

| Planned PR | Source | Target |
|---|---|---|
| 1 — Initial Solution Setup (actual GitHub PR #5) | chore/initial-setup | dev |
| 2 — Employee Management | feature/employee-management | dev |
| 3 — Order Processing | feature/order-processing | dev |
| 4 — Async REST API | feature/async-api-fetching | dev |
| 5 — Final Release | dev | main |

Working branches normally start from the latest dev. Task 1 was created from chore/initial-setup to allow implementation during the setup review. After the setup PR is merged, synchronize Task 1 with dev and verify that its PR contains only Task 1 changes.

Each task includes implementation, tests and documentation. Build and test locally, commit and push the working branch, address mentor feedback in the same PR, and merge after approval. Avoid direct implementation commits to main and dev. Final documentation updates are included in the task workflow rather than requiring an additional planned PR.

## Related Projects and Future Integration

- [Event Management API — Sprint 1](https://github.com/amanzhola/event-management-api/tree/sprint-1)
- [Event Management Angular Frontend](https://github.com/amanzhola/event-management-frontend)

| Assignment | Potential future application |
|---|---|
| Employee Management | Event filtering, sorting, category grouping and price analytics |
| Order Processing | Booking, ticket validation, discounts and cancellation |
| Async REST API | External service integration and asynchronous HTTP communication |

Integration is optional and outside the original assignment. Complete the three tasks, obtain mentor feedback and attend the database session first. Review the existing architecture before implementing changes. Preserve the Backend Sprint 1 branch under review and use a separate working branch from an agreed baseline for future integration. A separate local clone may provide workspace isolation but does not replace branch isolation. Keep business rules in the backend and connect Angular only after the relevant API contracts are established.

See the [integration plan](docs/INTEGRATION_PLAN.md) for further details. No changes to the existing backend or frontend are included in this assignment.
