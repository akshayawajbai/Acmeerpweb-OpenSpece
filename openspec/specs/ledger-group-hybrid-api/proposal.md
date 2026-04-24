# Proposal.md – Ledger Group API Migration (EF Core + Hybrid Query Approach)

## Overview

* Existing Ledger Group module was built in **.NET Framework 4 (VS 2010)** using **raw SQL queries**
* Initial migration plan reused full raw SQL in .NET 8
* Updated requirement introduces a **hybrid approach**:

  * Use **Entity Framework Core (LINQ)** where possible
  * Use **raw SQL (ADO.NET)** only where necessary
* Goal is to improve maintainability while preserving existing logic

---

## Updated Approach

* Use **EF Core (DbContext + LINQ)** for:

  * Read operations (Get, List, Relations)
* Use **Raw SQL (ADO.NET via DbConnection)** for:

  * Insert (Add)
  * Update
  * Delete
* Keep legacy SQL logic intact where required

---

## Goals

* Reduce dependency on raw SQL
* Improve readability using LINQ
* Maintain legacy behavior
* Follow clean architecture (Controller → Service → Repository)
* Optimize performance for relational data (Group + Ledger)

---

## Architecture Design

* Controller Layer → API endpoints
* Service Layer → Business logic
* Repository Layer:

  * EF Core (LINQ queries)
  * ADO.NET (for legacy SQL execution)
* Database → Existing schema (no changes)

---

## API Design

### 1. Add Ledger Group (Raw SQL)

* Uses ADO.NET
* Returns inserted ID

```id="addsql"
INSERT INTO MASTER_LEDGER_GROUP
(GROUP_CODE, LEDGER_GROUP, DISPLAY_LEDGER_GROUP, PARENT_GROUP_ID, NATURE_ID, MAIN_GROUP_ID, IMAGE_ID, SORT_ORDER)
VALUES
(@GROUP_CODE, @LEDGER_GROUP, @DISPLAY_LEDGER_GROUP, @PARENT_GROUP_ID, @NATURE_ID, @MAIN_GROUP_ID, @IMAGE_ID, @SORT_ORDER);
SELECT LAST_INSERT_ID();
```

---

### 2. Update Ledger Group (Raw SQL)

```id="updatesql"
UPDATE MASTER_LEDGER_GROUP
SET GROUP_CODE=@GROUP_CODE,
    LEDGER_GROUP=@LEDGER_GROUP,
    DISPLAY_LEDGER_GROUP=@DISPLAY_LEDGER_GROUP,
    PARENT_GROUP_ID=@PARENT_GROUP_ID,
    NATURE_ID=@NATURE_ID,
    MAIN_GROUP_ID=@MAIN_GROUP_ID,
    IMAGE_ID=@IMAGE_ID
WHERE GROUP_ID=@GROUP_ID
```

---

### 3. Delete Ledger Group (Raw SQL)

```id="deletesql"
DELETE FROM MASTER_LEDGER_GROUP
WHERE GROUP_ID=@GROUP_ID
```

---

### 4. Get Ledger Group by Id (Raw SQL)

* Still uses ADO.NET for exact legacy mapping

---

### 5. Get All Ledger Groups (Raw SQL)

* Keeps IFNULL + CASE logic for language handling

---

### 6. Get Ledger Groups with Ledgers (EF Core – NEW)

* Uses LINQ
* Handles relational mapping cleanly

```id="efquery"
var groups = await _context.LedgerGroup
    .Where(g => g.NatureId == natureId)
    .Select(g => new LedgerGroupWithLedgerDto
    {
        groupId = g.GroupId,
        groupName = g.LedgerGroups,
        ledgers = new List<LedgerDto>()
    })
    .ToListAsync();

var groupIds = groups.Select(g => g.groupId).ToList();

var ledgers = await _context.Ledgers
    .Where(l => groupIds.Contains(l.GroupId))
    .Select(l => new
    {
        l.GroupId,
        Ledger = new LedgerDto
        {
            LedgerId = l.LedgerId,
            LedgerName = l.LedgerName,
            GroupId = l.GroupId
        }
    })
    .ToListAsync();

foreach (var group in groups)
{
    group.ledgers = ledgers
        .Where(l => l.GroupId == group.groupId)
        .Select(l => l.Ledger)
        .ToList();
}
```

---

## Key Enhancements

* Introduced **EF Core LINQ queries**
* Reduced raw SQL usage
* Improved readability and maintainability
* Better handling of relationships (Group → Ledger)
* Keeps legacy SQL where critical

---

## Repository Strategy

### Hybrid Repository

* ADO.NET Methods:

  * AddAsync
  * UpdateAsync
  * DeleteAsync
  * GetByIdAsync
  * GetAllAsync

* EF Core Methods:

  * GetByNature
  * Future relational queries

---

## Helper Methods

```id="helper"
private static void AddParameter(IDbCommand command, string name, object? value)
{
    var parameter = command.CreateParameter();
    parameter.ParameterName = name;
    parameter.Value = value ?? DBNull.Value;
    command.Parameters.Add(parameter);
}

private static async Task OpenConnectionAsync(DbConnection connection)
{
    if (connection.State != ConnectionState.Open)
    {
        await connection.OpenAsync();
    }
}
```

---

## Benefits of This Approach

* Keeps **legacy stability**
* Introduces **modern EF Core practices**
* Flexible for future migration (full EF if needed)
* Cleaner code compared to full raw SQL
* Better performance control

---

## Risks

* Mixed approach increases complexity slightly
* Developers must understand both EF Core and ADO.NET
* Need consistent handling of transactions if mixed in same flow

---

## Future Improvements

* Gradually migrate remaining SQL queries to EF Core
* Introduce Unit of Work pattern
* Add caching for frequently used data
* Add validation layer

---

## Summary

* Migration now uses a **hybrid approach (EF Core + Raw SQL)**
* CRUD operations retain legacy SQL for safety
* New relational queries implemented using EF Core LINQ
* Improves maintainability without breaking existing logic
* Sets foundation for full modernization in future
