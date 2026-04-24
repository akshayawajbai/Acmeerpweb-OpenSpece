## Context

The ledger group domain currently runs in a .NET Framework 4 codebase where data access is implemented with raw SQL and tightly coupled repository logic. The migration target is .NET 8 Web API, but behavioral parity is required because the module supports accounting-critical operations and language-aware list output that depends on SQL-side expressions.

Constraints include preserving existing SQL semantics, avoiding schema changes, and exposing APIs that can be consumed by modern clients. Existing table structures and column usage in `MASTER_LEDGER_GROUP` remain unchanged.

## Goals / Non-Goals

**Goals:**
- Deliver .NET 8 API endpoints for create, update, delete, get-by-id, and list ledger group operations.
- Preserve legacy SQL behavior, including parameterization, null handling, and conditional display logic.
- Isolate transport concerns (HTTP contracts, status handling) from data access without changing business semantics.

**Non-Goals:**
- Rewriting repository SQL into LINQ/EF query expressions.
- Changing database schema, indexes, or table contracts.
- Redesigning UI workflows or introducing new business rules for ledger grouping.

## Decisions

1. Keep SQL query logic unchanged in repository methods.
   - Rationale: Existing SQL behavior is validated in production and directly encodes business expectations.
   - Alternative considered: Rebuild with EF Core LINQ for readability. Rejected due to high regression risk and revalidation effort.

2. Use EF Core `DbContext.Database.GetDbConnection()` only as connection infrastructure.
   - Rationale: Aligns with .NET 8 dependency injection and lifecycle management while retaining command-level control.
   - Alternative considered: Replace with full ADO.NET connection factory abstraction. Rejected for extra migration complexity with little immediate value.

3. Use controller -> service -> repository layering with minimal service logic.
   - Rationale: Provides clean API surface and test seams while preserving existing data behavior.
   - Alternative considered: Call repository directly from controller. Rejected to avoid tight HTTP-data coupling and to keep extension points for validation/logging.

4. Standardize API contract with DTOs mapped from existing repository shapes.
   - Rationale: Avoids leaking persistence-specific column names while enabling backward-compatible payload evolution.
   - Alternative considered: Expose raw data-reader model directly. Rejected due to brittle API contracts.

## Risks / Trade-offs

- Legacy SQL complexity remains difficult to evolve -> Mitigation: encapsulate SQL per repository method and add endpoint-level regression tests against known outputs.
- SQL portability assumptions may surface in new hosting environments -> Mitigation: run migration validation on target DB engine with representative datasets.
- Preserving old behavior may retain historical quirks -> Mitigation: document intentional parity boundaries and treat behavior changes as explicit follow-up changes.
