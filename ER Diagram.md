# ER Diagram & Data Model

## Entity Relationship Diagram

```mermaid
erDiagram
    Tasks {
        int Id PK "Identity"
        nvarchar(200) Title "Required"
        nvarchar_max Description "Optional"
        datetime2 DueDate "Nullable"
        int Status "0=Pending, 1=InProgress, 2=Completed"
        nvarchar_max Remarks "Optional"
        datetime2 CreatedOn "Required, auto"
        datetime2 LastUpdatedOn "Nullable"
        nvarchar(100) CreatedBy "Required"
        nvarchar(100) LastUpdatedBy "Nullable"
    }
```

---

## Diagram (ASCII)

```
┌─────────────────────────────────────────────────────────────────┐
│                          Tasks                                    │
├─────────────────────────────────────────────────────────────────┤
│ PK  Id                 (int, Identity)                            │
│     Title              (nvarchar(200), NOT NULL)                   │
│     Description        (nvarchar(max), NULL)                      │
│     DueDate            (datetime2, NULL)                           │
│     Status             (int, NOT NULL)  -- 0/1/2                  │
│     Remarks            (nvarchar(max), NULL)                      │
│     CreatedOn          (datetime2, NOT NULL)                      │
│     LastUpdatedOn      (datetime2, NULL)                          │
│     CreatedBy          (nvarchar(100), NOT NULL)                  │
│     LastUpdatedBy      (nvarchar(100), NULL)                      │
├─────────────────────────────────────────────────────────────────┤
│ Indexes: IX_Tasks_Title, IX_Tasks_Status, IX_Tasks_DueDate        │
└─────────────────────────────────────────────────────────────────┘
```

---

## Status Enum

| Value | Enum Name  | Description   |
|-------|------------|---------------|
| 0     | Pending    | Not started   |
| 1     | InProgress | In progress   |
| 2     | Completed  | Done          |

---

## Relationships

- **Tasks** is the only table in this database (no foreign keys to other tables).
- Future extensions could add User, Project, or Category tables and link them via foreign keys to `Tasks`.

---

## API ↔ Database Mapping

| API (DTO) / JSON     | Database Column   |
|----------------------|-------------------|
| id                   | Id                |
| title                | Title             |
| description          | Description       |
| dueDate              | DueDate           |
| status               | Status            |
| remarks              | Remarks           |
| createdOn            | CreatedOn         |
| lastUpdatedOn        | LastUpdatedOn     |
| createdBy            | CreatedBy         |
| lastUpdatedBy        | LastUpdatedBy     |

All API responses use **camelCase** for JSON property names.
