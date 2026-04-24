## Context

Ledger-group APIs are being migrated from a legacy .NET Framework/raw SQL implementation into .NET 8. The current repository already contains both ADO.NET command paths and EF Core query paths, but the migration contract is not yet formalized in OpenSpec for implementation sequencing and validation. The design must preserve existing CRUD behavior, avoid database schema changes, and keep API contracts stable while introducing EF Core-driven relational reads.

## Goals / Non-Goals

**Goals:**
- Define a clear hybrid data-access split for ledger-group operations.
- Preserve behavior for legacy SQL-driven CRUD flows during migration.
- Standardize EF Core usage for nature-based group+ledger relational queries.
- Keep controller/service/repository boundaries clean and testable.

**Non-Goals:**
- Full replacement of all raw SQL with EF Core in this change.
- Any schema migration or database object changes.
- Broad cross-module refactoring outside ledger-group feature scope.

## Decisions

- **Decision: Use ADO.NET raw SQL for Add/Update/Delete/GetById/GetAll during migration.**  
  **Rationale:** These paths have legacy behavior and SQL expressions (including display-language fallback logic) that must remain stable with minimal regression risk.  
  **Alternatives considered:**  
  - Full EF Core rewrite now: rejected due to higher regression risk and validation effort.  
  - Stored procedures: rejected because it introduces database-side deployment coupling.

- **Decision: Use EF Core LINQ for nature-based relational reads (`GetByNature`).**  
  **Rationale:** EF Core provides safer composability and cleaner mapping for group-to-ledger relationships, improving maintainability.  
  **Alternatives considered:**  
  - Single raw SQL join query: rejected to avoid growing SQL complexity in read models.  
  - Eager-loading navigation-only approach: rejected because projection control is needed for DTO shape and payload.

- **Decision: Keep service and controller contracts unchanged.**  
  **Rationale:** API consumers should not need migration changes; compatibility is prioritized.  
  **Alternatives considered:**  
  - Introduce versioned endpoints: deferred as unnecessary for this incremental migration.

- **Decision: Preserve helper abstractions for parameterization and connection open logic.**  
  **Rationale:** Centralized parameter and connection handling reduces SQL injection risk and duplicated connection-state bugs.

## Risks / Trade-offs

- **[Mixed access patterns increase cognitive load]** -> Mitigation: document method-level ownership (SQL vs EF Core) and enforce via repository interface tests.
- **[Potential transaction inconsistencies if future workflows mix SQL and EF writes in one flow]** -> Mitigation: in future changes, define explicit transaction boundaries using shared connection/transaction strategy.
- **[EF Core relational queries may regress performance for large datasets]** -> Mitigation: profile generated SQL and add pagination/index review in follow-up optimization tasks.
- **[Behavior drift in language/display fallback logic]** -> Mitigation: add parity tests for `GetAll` behavior against legacy SQL expectations.

## Operational Notes

- SQL-backed methods (`AddAsync`, `UpdateAsync`, `DeleteAsync`, `GetByIdAsync`, `GetAllAsync`) should remain the default for legacy parity until full EF migration is explicitly approved.
- EF-backed read (`GetByNatureAsync`) must avoid write-side transaction assumptions; future mixed SQL+EF write flows should wrap both in an explicit shared transaction.
- Future modernization path: replace SQL reads first, then evaluate write migration with side-by-side validation before removing ADO.NET paths.
