## Why

The ledger group module is currently tied to a legacy .NET Framework 4 implementation with raw SQL embedded in repository logic, which limits API interoperability and maintainability. We need a .NET 8 Web API migration now while preserving proven SQL behavior to avoid regressions in accounting workflows.

## What Changes

- Add REST API support for ledger group create, update, delete, get-by-id, and list operations.
- Preserve legacy SQL query logic and repository behavior, including null-handling and language-aware display rules.
- Keep EF Core usage limited to database connection management while continuing ADO.NET-style command execution.
- Introduce controller/service layering around existing data-access behavior without rewriting core query semantics.

## Capabilities

### New Capabilities
- `ledger-group-sql-preserved-api`: Provide .NET 8 Ledger Group CRUD and retrieval endpoints backed by unchanged legacy SQL behavior.

### Modified Capabilities
- None.

## Impact

- Affected API surface: `/api/ledger-group` and `/api/ledger-group/{id}` endpoints (POST, PUT, DELETE, GET list, GET by id).
- Affected backend components: ledger group controller, service, repository, DTO contracts, and dependency registration.
- Database impact: no schema changes; existing `MASTER_LEDGER_GROUP` table and query semantics are preserved.
