# Proposal.md – Ledger Group API Migration (.NET Framework 4 → .NET 8)

## Overview

* Existing Ledger Group module is built in **.NET Framework 4 (VS 2010)** using **raw SQL queries**
* Logic is tightly coupled with UI forms and backend system classes
* Requirement is to **migrate only core operations** to **.NET 8 Web API**
* Scope limited to:

  * Add Ledger Group
  * Edit Ledger Group
  * Delete Ledger Group
  * Get Ledger Group (Single & List)
* Existing SQL logic must be **retained (no business logic change)**

---

## Goals

* Create clean REST APIs in .NET 8
* Reuse existing SQL queries with minimal modification
* Maintain backward compatibility in logic
* Improve structure (Controller → Service → Repository)

---

## Scope

* Convert legacy SQL-based operations into API endpoints
* No UI migration included
* No major database schema changes
* No ORM rewrite (keep raw SQL or lightweight approach like Dapper)

---

## Architecture Design

* Controller Layer → Handles HTTP requests
* Service Layer → Business logic (same as old logic)
* Repository Layer → Executes SQL queries
* Database → Existing tables (MASTER_LEDGER_GROUP)

---

## API Endpoints

### 1. Add Ledger Group

* Method: POST
* URL: /api/ledger-group
* Description:

  * Inserts new ledger group using existing SQL logic
* SQL Used:

  * Same as `SQLCommand.LedgerGroup.Add`
* Request Body:

```
{
  "groupCode": "LG001",
  "ledgerGroup": "Assets",
  "displayLedgerGroup": "Assets",
  "parentGroupId": 1,
  "natureId": 2,
  "mainGroupId": 1,
  "imageId": 0,
  "sortOrder": 1
}
```

---

### 2. Update Ledger Group

* Method: PUT
* URL: /api/ledger-group/{id}
* Description:

  * Updates ledger group details
* SQL Used:

  * Same as `SQLCommand.LedgerGroup.Update`

---

### 3. Delete Ledger Group

* Method: DELETE
* URL: /api/ledger-group/{id}
* Description:

  * Deletes ledger group by GROUP_ID
* SQL Used:

  * Same as `SQLCommand.LedgerGroup.Delete`

---

### 4. Get Ledger Group by Id

* Method: GET
* URL: /api/ledger-group/{id}
* Description:

  * Fetch single ledger group
* SQL Used:

  * Same as `SQLCommand.LedgerGroup.Fetch`

---

### 5. Get All Ledger Groups

* Method: GET
* URL: /api/ledger-group
* Description:

  * Fetch all ledger groups
* SQL Used:

  * Same as `SQLCommand.LedgerGroup.FetchAll`

---

## Database Mapping

* Table: MASTER_LEDGER_GROUP
* Columns Used:

  * GROUP_ID
  * GROUP_CODE
  * LEDGER_GROUP
  * DISPLAY_LEDGER_GROUP
  * PARENT_GROUP_ID
  * NATURE_ID
  * MAIN_GROUP_ID
  * IMAGE_ID
  * SORT_ORDER

---

## Implementation Plan

### Step 1: Create .NET 8 Web API Project

* Use ASP.NET Core Web API template

### Step 2: Create Models (DTOs)

* LedgerGroupRequest
* LedgerGroupResponse

### Step 3: Repository Layer

* Execute raw SQL using:

  * ADO.NET OR Dapper
* Keep parameterized queries (same as legacy)

### Step 4: Service Layer

* Wrap repository calls
* Maintain validation if required

### Step 5: Controller Layer

* Expose endpoints
* Handle request/response

---

## Sample Code Structure

### Controller

```
LedgerGroupController.cs
```

### Service

```
ILedgerGroupService.cs
LedgerGroupService.cs
```

### Repository

```
ILedgerGroupRepository.cs
LedgerGroupRepository.cs
```

---

## Key Considerations

* Keep SQL parameters unchanged (?GROUP_ID style can be converted to @GROUP_ID)
* Ensure SQL injection protection (parameterized queries)
* Maintain same logic for DISPLAY language handling
* Handle NULL values properly (IFNULL logic retained)

---

## Risks

* Legacy SQL tightly coupled → may require small adjustments
* Parameter syntax differences between old provider and .NET 8
* Testing required for all CRUD operations

---

## Benefits

* Modern API-based architecture
* Easier integration with frontend/mobile apps
* Better maintainability
* Scalable for future enhancements

---

## Summary

* Migrate only core Ledger Group CRUD operations to .NET 8 APIs
* Reuse existing SQL queries without changing business logic
* Implement clean layered architecture
* Ensure compatibility and stability with minimal changes
