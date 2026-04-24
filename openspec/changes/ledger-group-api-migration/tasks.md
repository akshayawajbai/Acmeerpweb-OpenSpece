## 1. API Contracts and Project Wiring

- [x] 1.1 Create Ledger Group request/response DTOs covering add, update, single-fetch, and list responses.
- [x] 1.2 Register database access configuration and repository/service dependencies in the .NET 8 API startup wiring.
- [x] 1.3 Define controller routes for `POST`, `PUT`, `DELETE`, and `GET` operations under `/api/ledger-group`.

## 2. Repository SQL Implementation

- [x] 2.1 Implement create repository method using parameterized SQL mapped from legacy `SQLCommand.LedgerGroup.Add`.
- [x] 2.2 Implement update repository method using parameterized SQL mapped from legacy `SQLCommand.LedgerGroup.Update`.
- [x] 2.3 Implement delete repository method using parameterized SQL mapped from legacy `SQLCommand.LedgerGroup.Delete`.
- [x] 2.4 Implement fetch-by-id repository method mapped from legacy `SQLCommand.LedgerGroup.Fetch`.
- [x] 2.5 Implement fetch-all repository method preserving legacy display-language conditional and null fallback behavior.

## 3. Service and Controller Behavior

- [x] 3.1 Implement service-layer orchestration for all CRUD operations with parity-focused validation and error handling.
- [x] 3.2 Implement controller actions that call service methods and return standardized HTTP status codes for success, not-found, and validation errors.
- [x] 3.3 Ensure update behavior consistently handles route `id` and payload identity rules.

## 4. Verification and Parity Testing

- [x] 4.1 Add unit tests for service logic and mapping behavior, including null/display-language handling.
- [ ] 4.2 Add integration tests for each endpoint against a test database to verify SQL execution and response contracts.
- [ ] 4.3 Run regression parity checks comparing migrated endpoint outputs with expected legacy query behavior for representative datasets.
