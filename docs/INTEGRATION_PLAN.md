# Future Integration Plan

## 1. Purpose

This document describes potential future integration
between the C# Practical Programming Assignment and
the existing Event Management projects.

The integration is optional and is not part of the
original mentor assignment.

## 2. Related Repositories

### C# Practical Programming Assignment

https://github.com/amanzhola/csharp-practical-assignment

### Event Management API

https://github.com/amanzhola/event-management-api/tree/sprint-1

### Event Management Frontend

https://github.com/amanzhola/event-management-frontend

## 3. Integration Prerequisites

- Complete all three original assignment tasks.
- Complete automated testing.
- Obtain mentor feedback and approval.
- Complete the planned database learning session.
- Review the existing Backend architecture.
- Review the existing Angular architecture.
- Identify existing functionality before adding features.

## 4. Employee Management Knowledge

### Skills

- Collections
- LINQ filtering
- Grouping
- Sorting
- Aggregation
- Edge-case handling

### Potential Backend Applications

- Filter events by category.
- Sort events by date.
- Group events by category.
- Calculate event statistics.
- Calculate average ticket prices.

### Potential Frontend Applications

- Event filtering controls.
- Event sorting controls.
- Category selection.
- Event statistics dashboard.

These features are proposals and must be checked
against the existing implementation.

## 5. Order Processing Knowledge

### Skills

- Object-oriented programming
- Interfaces
- Constructor dependency injection
- Validation
- Business rules
- Discount calculation
- State management

### Potential Backend Applications

- Event bookings.
- Ticket processing.
- Booking total calculation.
- Discount policies.
- Booking cancellation rules.
- Booking status management.

### Potential Frontend Applications

- Ticket quantity selection.
- Booking summary.
- Price and discount display.
- Booking status display.
- Booking cancellation.

Business rules must be enforced by the Backend.

The Frontend must not be treated as the authoritative
source of booking totals or validation.

Order statuses from the console assignment must be
adapted to the actual booking domain.

## 6. Async REST API Knowledge

### Skills

- HttpClient
- async/await
- Concurrent HTTP requests
- JSON deserialization
- Cancellation
- Timeout handling
- Error handling

### Potential Backend Applications

- External service integration.
- Venue information.
- Weather information.
- Parallel external API requests.
- Resilient HTTP communication.

### Potential Frontend Applications

- Loading indicators.
- External information display.
- API error messages.
- Retry controls where appropriate.

## 7. Proposed Architecture

Angular Frontend
    |
    | HTTP / JSON
    |
ASP.NET Core Web API
    |
    | Application Services
    |
Business Logic
    |
    | Data Access
    |
Database

External APIs may be accessed through dedicated
Backend HTTP services.

This diagram represents a potential future architecture,
not a verified description of the current repositories.

## 8. Integration Phases

### Phase 1: Complete C# Assignment

- Employee Management.
- Order Processing.
- Async REST API Data Fetching.
- Unit tests.
- Code review.
- Final release.

### Phase 2: Database Learning

- Database fundamentals.
- SQL.
- Relationships.
- Entity Framework Core.
- Data persistence.

### Phase 3: Backend Analysis

- Inspect the existing API structure.
- Review models and services.
- Review existing endpoints.
- Review existing business rules.
- Identify reusable functionality.
- Document required changes.

### Phase 4: Backend Implementation

- Apply relevant LINQ operations.
- Implement approved business rules.
- Add validation.
- Add asynchronous services where needed.
- Add automated tests.
- Document API contracts.

### Phase 5: Angular Analysis

- Inspect existing components.
- Inspect existing services.
- Review routing.
- Review API configuration.
- Identify reusable UI components.

### Phase 6: Angular Integration

- Connect approved Backend endpoints.
- Implement required UI functionality.
- Handle loading and error states.
- Validate end-to-end behavior.

### Phase 7: Review and Release

- Run Backend tests.
- Run Frontend tests.
- Verify API contracts.
- Perform integration testing.
- Create pull requests.
- Address review feedback.
- Obtain approval.

## 9. Git Strategy

Keep all three repositories independent.

Do not copy one repository into another.

Future integration changes must use separate working
branches and pull requests in the relevant repositories.

Review the existing branching strategy of each
repository before creating integration branches.

## 10. Integration Constraints

- Complete the original assignment first.
- Preserve independent console applications.
- Do not modify existing projects prematurely.
- Avoid duplicating existing functionality.
- Keep business rules on the Backend.
- Do not expose secrets in the Frontend.
- Validate all Backend inputs.
- Introduce database integration after the learning session.
- Obtain review and approval before merging changes.

## 11. Current Status

Integration is planned but has not started.

The existing Backend and Frontend implementations must
be inspected before finalizing endpoints, models,
architecture or integration requirements.
