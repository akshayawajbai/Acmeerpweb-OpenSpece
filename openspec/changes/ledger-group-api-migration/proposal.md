## Why

The Ledger Group operations still run in a legacy .NET Framework 4 codebase with SQL and business flow tightly coupled to desktop form logic. Migrating these CRUD operations to .NET 8 APIs is needed to support modern integrations while preserving existing behavior and reducing migration risk.

## What Changes

- Add a .NET 8 Ledger Group API surface for create, update, delete, fetch-by-id, and fetch-all operations.
- Preserve existing SQL intent and query behavior from legacy `SQLCommand.LedgerGroup.*` logic, with parameter syntax adapted for .NET providers.
- Introduce a layered implementation boundary (controller, service, repository) so API transport concerns stay separate from SQL execution.
- Carry forward multilingual display behavior (`DISPLAY_LEDGER_GROUP` and conditional display selection) and null handling semantics used today.
- Define compatibility constraints so no business-rule changes are introduced during this migration.

## Capabilities

### New Capabilities
- `ledger-group-api`: Expose Ledger Group CRUD as stable REST endpoints in .NET 8 while preserving legacy SQL-driven behavior.

### Modified Capabilities
- None.

## Impact

- Affected API surface: `POST/PUT/DELETE/GET /api/ledger-group` endpoints.
- Affected backend areas: application services, repository SQL execution, request/response DTOs, and database access wiring.
- Affected data contract: `MASTER_LEDGER_GROUP` columns used by legacy queries (`GROUP_ID`, `GROUP_CODE`, `LEDGER_GROUP`, `DISPLAY_LEDGER_GROUP`, `PARENT_GROUP_ID`, `NATURE_ID`, `MAIN_GROUP_ID`, `IMAGE_ID`, `SORT_ORDER`).
- Testing impact: CRUD regression coverage and behavior parity checks against legacy query results.
