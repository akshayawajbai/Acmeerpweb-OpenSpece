## ADDED Requirements

### Requirement: Create Ledger Group
The system SHALL provide an API operation to create a ledger group record in `MASTER_LEDGER_GROUP` using parameterized SQL with the same field semantics as the legacy add operation.

#### Scenario: Successful create with all required fields
- **WHEN** a client submits a valid create request with `groupCode`, `ledgerGroup`, `displayLedgerGroup`, `parentGroupId`, `natureId`, `mainGroupId`, `imageId`, and `sortOrder`
- **THEN** the system creates a new row in `MASTER_LEDGER_GROUP` with corresponding values and returns a successful response

#### Scenario: Create request uses parameterized SQL execution
- **WHEN** the create operation is executed
- **THEN** the system binds user-provided values as SQL parameters and MUST NOT concatenate raw values into the SQL statement

### Requirement: Update Ledger Group
The system SHALL provide an API operation to update an existing ledger group identified by `GROUP_ID` while preserving legacy update field behavior.

#### Scenario: Successful update by id
- **WHEN** a client sends a valid update request for an existing `GROUP_ID`
- **THEN** the system updates mapped columns (`GROUP_CODE`, `LEDGER_GROUP`, `DISPLAY_LEDGER_GROUP`, `PARENT_GROUP_ID`, `NATURE_ID`, `MAIN_GROUP_ID`, `IMAGE_ID`) and returns success

#### Scenario: Update target does not exist
- **WHEN** a client requests update for a `GROUP_ID` that is not present
- **THEN** the system returns a not-found result and does not create a new row

### Requirement: Delete Ledger Group
The system SHALL provide an API operation to delete a ledger group by `GROUP_ID`.

#### Scenario: Successful delete by id
- **WHEN** a client sends a delete request for an existing `GROUP_ID`
- **THEN** the system removes the corresponding row from `MASTER_LEDGER_GROUP` and returns success

#### Scenario: Delete target does not exist
- **WHEN** a client sends a delete request for a non-existent `GROUP_ID`
- **THEN** the system returns a not-found result

### Requirement: Fetch Ledger Group By Id
The system SHALL provide an API operation to fetch a single ledger group by `GROUP_ID`.

#### Scenario: Fetch existing ledger group
- **WHEN** a client requests a valid existing `GROUP_ID`
- **THEN** the system returns exactly one ledger group record with mapped fields from `MASTER_LEDGER_GROUP`

#### Scenario: Fetch non-existent ledger group
- **WHEN** a client requests a `GROUP_ID` that does not exist
- **THEN** the system returns a not-found result

### Requirement: Fetch All Ledger Groups
The system SHALL provide an API operation to fetch all ledger groups and preserve legacy display-language selection behavior.

#### Scenario: Fetch all returns language-aware display value
- **WHEN** a client requests the ledger group list with display language input enabled
- **THEN** the system returns each item with display text using legacy conditional behavior equivalent to `IFNULL(CASE WHEN DISPLAY_INPUT_LAN=1 THEN DISPLAY_LEDGER_GROUP ELSE LEDGER_GROUP END, LEDGER_GROUP)`

#### Scenario: Fetch all returns core listing fields
- **WHEN** a client requests all ledger groups
- **THEN** the system returns list items including `GROUP_ID`, resolved ledger group display value, `PARENT_GROUP_ID`, and `IMAGE_ID`
