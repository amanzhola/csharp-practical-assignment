# C# Practical Programming Assignment

Target level: Intermediate | C# 6–10 knowledge | Database: Not required

Objective: Demonstrate practical C# fundamentals, object-oriented design, LINQ, asynchronous programming, error handling and maintainable code. Complete the three core tasks below as separate console projects or within one solution.

## General instructions

- Use C# and a compatible .NET SDK. Prefer clear, readable code over unnecessary frameworks.
- No SQL Server or other database is required. Use in-memory collections.
- Include a README with setup/run instructions, assumptions and design decisions.
- Handle invalid inputs and failures gracefully. Do not hard-code secrets.
- Submit source code and any tests in a Git repository or ZIP archive.

## Task 1 | Employee Management

Create an Employee model with Id, Name, Department, Salary and JoiningDate. Seed at least 10 employees across 3 departments, including employees with equal salaries.

1. List employees with salary greater than 100,000.
2. Group employees by department and calculate average salary for each department.
3. Find the second-highest distinct salary and show all employees earning it.
4. Sort employees by joining date (oldest first).
5. Handle empty lists and fewer than two distinct salary values.

Skills: classes, collections, LINQ, edge cases.

## Task 2 | Order Processing

Build an in-memory order processing system. An order has OrderId, CustomerName, Products, TotalAmount and OrderStatus. A product has Id, Name, UnitPrice and Quantity.

6. Create an order and add products with valid quantities and prices.
7. Calculate totals from line items rather than storing an unrelated manual total.
8. Apply a clearly documented discount rule (e.g., 10% for subtotal >= 1,000).
9. Support cancellation but reject cancellation once the order is Shipped.
10. Use interfaces to separate order operations and discount calculation; demonstrate dependency injection through constructors.
11. Show sample successful and rejected operations in console output.

Skills: OOP, interfaces, validation, business rules, SOLID principles.

## Task 3 | Async REST API Data Fetching

Create a console application using the public JSONPlaceholder test service. No API key or local database is needed. Network access is required.

- GET https://jsonplaceholder.typicode.com/users
- GET https://jsonplaceholder.typicode.com/posts
- GET https://jsonplaceholder.typicode.com/comments
12. Use HttpClient and async/await to call all three endpoints concurrently with Task.WhenAll.
13. Deserialize responses into typed C# models.
14. Display total counts for users, posts and comments.
15. Use CancellationToken and a reasonable request timeout.
16. Handle non-success HTTP status codes, network errors and malformed responses without crashing unexpectedly.
17. Measure elapsed time with Stopwatch and print a clear summary.

Illustrative output: Users: 10 | Posts: 100 | Comments: 500 | Elapsed: 1.25 s (actual time varies).

Bonus: group posts by user, count comments per post, add retry logic for transient failures, and test HTTP handling with a mocked HttpMessageHandler.

## Submission and evaluation

- Correctness and edge-case handling: 40%
- Code organization, naming and maintainability: 25%
- Appropriate use of C# features, LINQ and async/await: 20%
- README, tests and clear demonstration: 15%

Tests are encouraged; bonus items are optional. External API availability may affect Task 3, so document any connectivity issue.
