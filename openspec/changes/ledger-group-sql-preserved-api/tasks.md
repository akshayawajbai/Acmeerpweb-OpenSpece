## 1. API Contracts and Wiring

- [x] 1.1 Create or update ledger group DTOs for create, update, single-item response, and list-item response.
- [x] 1.2 Register ledger group service and repository dependencies in the .NET 8 composition root.
- [x] 1.3 Add ledger group controller endpoints for POST, PUT, DELETE, GET by id, and GET list with consistent response codes.

## 2. SQL-Preserved Repository Migration

- [x] 2.1 Port ledger group repository methods to .NET 8 using `DbContext.Database.GetDbConnection()` for connection access.
- [x] 2.2 Preserve existing legacy SQL query text and behavior, applying only provider-compatible parameter placeholder adaptation.
- [x] 2.3 Keep existing reader mapping, null handling, and language-aware display selection logic unchanged.

## 3. Service Layer and Behavior Parity

- [x] 3.1 Implement service methods that orchestrate repository calls without introducing new business rules.
- [x] 3.2 Ensure create operation returns newly generated `GROUP_ID` and other operations return clear success/failure outcomes.
- [x] 3.3 Add guard handling for not-found and invalid input paths at API/service boundaries without altering repository SQL logic.

## 4. Validation and Regression Coverage

- [x] 4.1 Add integration or endpoint tests for all ledger group CRUD and retrieval operations.
- [x] 4.2 Add parity-focused test cases that verify list display behavior and null-handling against legacy expectations.
- [ ] 4.3 Run migration verification in target environment and document any known limitations or follow-up actions.
