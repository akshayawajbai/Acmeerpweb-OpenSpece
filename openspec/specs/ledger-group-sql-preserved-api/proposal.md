# Proposal.md – Ledger Group API Migration (.NET 8 with SQL Preserved Approach)

---

## Overview

* Existing Ledger Group module is built in **.NET Framework 4 (VS 2010)** using **raw SQL queries**
* Business logic and queries are tightly coupled with legacy system
* Requirement is to migrate functionality to **.NET 8 Web API**
* Scope limited to:

  * Add Ledger Group
  * Edit Ledger Group
  * Delete Ledger Group
  * Get Ledger Group (Single & List)

---

## Key Decision

✅ **All existing SQL queries will be preserved exactly**
✅ **No conversion to LINQ / EF queries**
✅ **Repository logic will NOT be modified**

* Only minimal syntax adjustments applied:

  * `?PARAM` → `@PARAM`
* Execution handled using:

  * `DbContext.Database.GetDbConnection()` (EF Core connection only)

---

## Goals

* Migrate to .NET 8 without breaking existing behavior
* Preserve legacy SQL logic completely
* Introduce API layer for external consumption
* Improve structure without changing core logic

---

## Scope

* Convert existing operations into REST APIs
* No UI migration
* No database schema changes
* No ORM-based query rewrite

---

## Architecture Design

* Controller Layer → Handles HTTP requests
* Service Layer → Calls repository (no business change)
* Repository Layer → Executes **existing SQL queries (unchanged)**
* Database → Existing tables (MASTER_LEDGER_GROUP)

---

## Repository Strategy

* Continue using **ADO.NET style commands**
* Use EF Core only for:

  * Connection management
* Queries remain exactly as legacy logic

---

## API Endpoints

### 1. Add Ledger Group

* Method: POST

* URL: /api/ledger-group

* Uses existing INSERT query

* Returns newly created GROUP_ID

---

### 2. Update Ledger Group

* Method: PUT

* URL: /api/ledger-group/{id}

* Uses existing UPDATE query

* Returns success/failure

---

### 3. Delete Ledger Group

* Method: DELETE

* URL: /api/ledger-group/{id}

* Uses existing DELETE query

---

### 4. Get Ledger Group by Id

* Method: GET

* URL: /api/ledger-group/{id}

* Uses existing SELECT query

---

### 5. Get All Ledger Groups

* Method: GET

* URL: /api/ledger-group

* Uses existing SELECT with IFNULL + CASE logic

* Supports language-based display

---

## Database Mapping

* Table: MASTER_LEDGER_GROUP

**Columns:**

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

### Step 1: Create .NET 8 Web API

* ASP.NET Core Web API project

### Step 2: Create DTOs

* LedgerGroupCreateRequestDto
* LedgerGroupUpdateRequestDto
* LedgerGroupResponseDto
* LedgerGroupListItemDto

### Step 3: Use Existing Repository

* Keep repository exactly as implemented:

  * Raw SQL queries
  * Parameter handling
  * Data reader mapping

### Step 4: Service Layer

* Call repository methods
* No additional logic changes

### Step 5: Controller Layer

* Expose endpoints
* Handle HTTP responses

---

## Key Considerations

* Do NOT modify SQL queries
* Maintain parameterized queries
* Ensure NULL handling remains same
* Keep language logic intact:

  * `IFNULL + CASE` condition
* Ensure connection handling is async

---

## Risks

* Legacy SQL complexity remains
* Limited flexibility for future changes
* Tight coupling with database structure

---

## Benefits

* Zero risk to existing business logic
* Fast migration to .NET 8
* Minimal development effort
* Stable and predictable behavior

---

## Summary

* Migrated Ledger Group module to .NET 8 Web API
* Preserved all existing SQL queries without modification
* Used EF Core only for database connection
* Implemented clean API architecture without changing legacy logic
* Ensured backward compatibility and system stability
