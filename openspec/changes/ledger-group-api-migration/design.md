## Context

The current Ledger Group flow lives in a legacy .NET Framework 4 code path where SQL command construction and operation flow are closely coupled to desktop form logic. The migration target is a .NET 8 Web API implementation that preserves functional behavior and SQL semantics while exposing CRUD endpoints for external consumers. The database table remains `MASTER_LEDGER_GROUP`, and the migration must retain multilingual display handling and null fallback behavior used in existing fetch-all logic.

## Goals / Non-Goals

**Goals:**
- Provide a .NET 8 API for Ledger Group create, update, delete, get-by-id, and list operations.
- Preserve legacy SQL-driven behavior and data mapping, only adapting parameter token syntax to the .NET data access provider.
- Isolate responsibilities into controller, service, and repository layers for maintainability and testability.
- Ensure behavior parity through regression-focused API and repository tests.

**Non-Goals:**
- Rewriting data access to a full ORM.
- Redesigning Ledger Group business rules.
- Migrating legacy UI screens or non-Ledger Group modules.
- Performing schema-level database redesign.

## Decisions

1. **Use repository-based raw SQL execution (Dapper or ADO.NET)**
   - Rationale: Preserves current SQL and minimizes logic drift from legacy implementation.
   - Alternative considered: Entity Framework migration, rejected due to higher behavior-change risk and larger scope.

2. **Adopt RESTful resource endpoints under `/api/ledger-group`**
   - Rationale: Aligns with API conventions and supports future client integrations without custom adapters.
   - Alternative considered: RPC-style endpoints, rejected because CRUD maps directly to resource operations.

3. **Introduce service layer between controller and repository**
   - Rationale: Keeps API concerns separate from data access and allows validation/compatibility checks in one place.
   - Alternative considered: Controller-to-repository direct calls, rejected due to maintainability and testing concerns.

4. **Normalize parameter placeholders from `?PARAM` to provider-supported parameters**
   - Rationale: Keeps SQL intent unchanged while ensuring .NET provider compatibility.
   - Alternative considered: full SQL rewrite, rejected because it increases migration risk.

5. **Retain language-aware display selection in list query**
   - Rationale: Existing behavior conditionally maps display language output and must stay functionally identical.
   - Alternative considered: moving language logic to API layer, rejected to avoid changing query behavior.

## Risks / Trade-offs

- Legacy query behavior differences across providers -> Mitigation: run integration tests against target database and verify row-level parity for each endpoint.
- Hidden dependencies from UI-era validation assumptions -> Mitigation: document and replicate required validations in service layer after parity checks.
- Null/empty handling drift in DTO mapping -> Mitigation: add explicit mapping tests for nullable columns and display fallback.
- SQL injection exposure while preserving raw SQL -> Mitigation: enforce parameterized execution for all repository methods.

## Migration Plan

1. Create Ledger Group contracts (request/response DTOs) and API route definitions.
2. Implement repository SQL methods mirroring legacy add/update/delete/fetch/fetch-all commands.
3. Implement service methods that orchestrate repository operations and preserve legacy validation behavior.
4. Wire controller endpoints to service methods with standard success/error responses.
5. Execute endpoint-level regression tests against known legacy input/output cases.
6. Roll out behind existing environment configuration with health verification.
7. Rollback strategy: revert API deployment; no schema rollback required because schema remains unchanged.

## Open Questions

- Should update request require both route `id` and payload `groupId`, or should payload `groupId` be ignored to prevent mismatches?
- What is the canonical value range/enum source for `NATURE_ID` and `MAIN_GROUP_ID` validation?
- Are there existing consumers that depend on exact legacy column aliases in fetch-all responses?
