## ADDED Requirements

### Requirement: Hybrid data-access contract for ledger-group APIs
The ledger-group repository SHALL implement a hybrid data-access model where write-critical legacy operations use parameterized raw SQL through ADO.NET and relational nature-based reads use EF Core LINQ projections.

#### Scenario: Route CRUD operations through legacy-safe SQL paths
- **WHEN** clients invoke add, update, delete, get-by-id, or list-all ledger-group operations
- **THEN** the repository MUST execute parameterized SQL commands that preserve existing database behavior and output shape

#### Scenario: Route relational reads through EF Core
- **WHEN** clients request ledger groups by nature including related ledgers
- **THEN** the repository MUST use EF Core LINQ to fetch matching groups, map related ledgers, and return grouped DTO results

### Requirement: Backward-compatible API behavior during migration
The ledger-group feature SHALL preserve externally observable behavior while introducing the hybrid repository implementation.

#### Scenario: Preserve response contracts for existing endpoints
- **WHEN** any existing ledger-group endpoint is called
- **THEN** the response contract MUST remain compatible with current DTO structure and null-handling semantics

#### Scenario: Preserve display-language fallback logic for listing
- **WHEN** list-all ledger groups is requested with a display language input
- **THEN** the system MUST preserve fallback behavior equivalent to legacy IFNULL/CASE logic for name selection

### Requirement: Non-invasive migration boundaries
This migration SHALL avoid database schema changes and confine behavior changes to repository implementation details required by the hybrid model.

#### Scenario: Keep database schema unchanged
- **WHEN** the hybrid migration is implemented
- **THEN** no new tables, columns, or schema migrations MUST be required

#### Scenario: Keep layered architecture intact
- **WHEN** migration changes are introduced
- **THEN** controller, service, and repository responsibilities MUST remain separated without bypassing service-layer orchestration
