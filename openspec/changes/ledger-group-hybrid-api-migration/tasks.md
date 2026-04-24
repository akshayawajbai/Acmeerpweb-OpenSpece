## 1. Hybrid Repository Baseline

- [x] 1.1 Align `ILedgerGroupRepository` method contracts to explicitly represent SQL-backed CRUD and EF-backed nature read responsibilities.
- [x] 1.2 Refine `LedgerGroupRepository` SQL command paths (Add/Update/Delete/GetById/GetAll) to ensure consistent parameterization and legacy-compatible null/value mapping.
- [x] 1.3 Validate `GetAll` display-language fallback behavior parity with legacy IFNULL/CASE logic using deterministic test cases.

## 2. EF Core Relational Read Path

- [x] 2.1 Implement and/or harden EF Core LINQ projection for `GetByNature` to return group DTOs with nested ledger DTO collections.
- [x] 2.2 Optimize in-memory ledger-to-group mapping logic for readability and predictable behavior when no ledgers exist.
- [x] 2.3 Add coverage for `GetByNature` scenarios including empty group sets, groups without ledgers, and mixed-nature filtering.

## 3. Service and API Compatibility

- [x] 3.1 Ensure `LedgerGroupService` preserves endpoint-facing DTO contracts and business-flow expectations across hybrid repository calls.
- [x] 3.2 Verify `LedgerGroupController` routes and response semantics remain backward compatible for existing consumers.
- [x] 3.3 Add/adjust integration or controller-level tests to confirm no contract regressions on CRUD and relational read endpoints.

## 4. Validation and Rollout Safety

- [x] 4.1 Add regression tests for SQL-backed CRUD operations and EF-backed `GetByNature` behavior.
- [x] 4.2 Run solution build and test suite; resolve any migration-introduced issues before merge.
- [x] 4.3 Document operational caveats for mixed SQL/EF access (transaction boundaries, future modernization path) in change notes.
