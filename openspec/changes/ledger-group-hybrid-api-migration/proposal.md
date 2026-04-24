## Why

The current ledger-group implementation in .NET 8 still depends heavily on legacy raw SQL, which makes maintenance and future modernization harder. We need a controlled hybrid migration now to preserve proven CRUD behavior while introducing EF Core for relational reads and cleaner query composition.

## What Changes

- Introduce a hybrid repository strategy for ledger groups: keep ADO.NET raw SQL for write-critical legacy CRUD paths and use EF Core LINQ for relation-heavy read paths.
- Standardize ledger-group API behavior across controller, service, and repository layers so responses and mappings remain consistent with current production expectations.
- Add explicit handling for group-to-ledger relational reads through EF Core projections while preserving existing language/display fallback behavior in list endpoints.
- Keep database schema unchanged and avoid breaking existing API contracts during migration.

## Capabilities

### New Capabilities
- `ledger-group-hybrid-api`: Defines a hybrid data-access contract for ledger-group APIs that combines EF Core reads with raw SQL writes while preserving legacy behavior.

### Modified Capabilities
- None.

## Impact

- Affected code: `Acme ERP/Controllers/LedgerGroupController.cs`, `Acme.Application/Features/LedgerGroupFeature/LedgerGroupService.cs`, `Acme.Infrastructure/Repositories/LedgerGroupRepository.cs`, related DTOs/interfaces.
- Affected API behavior: ledger-group CRUD and nature-based relational read endpoints must remain backward compatible.
- Dependencies/systems: EF Core DbContext usage increases for read workflows; ADO.NET command execution remains for legacy SQL write workflows.
