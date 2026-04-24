## ADDED Requirements

### Requirement: Ledger group CRUD API preserves legacy SQL behavior
The system SHALL expose create, update, delete, get-by-id, and list ledger group API operations in .NET 8 while preserving the existing SQL query semantics and repository-side behavior.

#### Scenario: Create ledger group
- **WHEN** a client sends a valid create request to the ledger group create endpoint
- **THEN** the system MUST execute the preserved legacy INSERT SQL path and return the created `GROUP_ID`

#### Scenario: Update ledger group
- **WHEN** a client sends a valid update request for an existing ledger group
- **THEN** the system MUST execute the preserved legacy UPDATE SQL path and return a success result when the record is updated

#### Scenario: Delete ledger group
- **WHEN** a client requests deletion of an existing ledger group
- **THEN** the system MUST execute the preserved legacy DELETE SQL path and return a success result when deletion completes

#### Scenario: Get ledger group by identifier
- **WHEN** a client requests a specific ledger group by `GROUP_ID`
- **THEN** the system MUST execute the preserved legacy single-record SELECT SQL path and return the matching ledger group details

#### Scenario: Get all ledger groups with display logic
- **WHEN** a client requests the ledger group list
- **THEN** the system MUST execute the preserved legacy list SELECT SQL path, including language-aware display selection and null-handling behavior

### Requirement: SQL-preservation constraints are enforced in migration
The system MUST keep legacy ledger group SQL logic unchanged during migration, allowing only parameter placeholder adaptation needed for .NET provider compatibility.

#### Scenario: Query text parity
- **WHEN** repository methods are migrated to .NET 8
- **THEN** the SQL logic MUST remain semantically equivalent to legacy behavior, with no LINQ or ORM query rewrite

#### Scenario: Parameter adaptation only
- **WHEN** legacy SQL parameters use `?PARAM` style placeholders
- **THEN** the migration MUST adapt placeholders to provider-compatible parameter syntax without changing query intent
