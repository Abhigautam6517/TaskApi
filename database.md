# Database Documentation

## Database Name

**TaskListDb**

Default connection is configured in `TaskApi/appsettings.json`. You can use SQL Server LocalDB, Express, or a named instance.

---

## Tables

### Tasks

Stores task records for the Task Management application.

| Column           | Type         | Nullable | Description                                      |
|-----------------|--------------|----------|--------------------------------------------------|
| Id              | int          | No       | Primary key, identity (auto-increment)          |
| Title           | nvarchar(200)| No       | Task title (required)                           |
| Description     | nvarchar(max)| Yes      | Optional description                            |
| DueDate         | datetime2    | Yes      | Due date and time                               |
| Status          | int          | No       | 0 = Pending, 1 = InProgress, 2 = Completed      |
| Remarks         | nvarchar(max)| Yes      | Optional remarks                                |
| CreatedOn       | datetime2    | No       | Set automatically on insert                     |
| LastUpdatedOn   | datetime2    | Yes      | Set on update                                   |
| CreatedBy       | nvarchar(100)| No       | User who created the record                     |
| LastUpdatedBy   | nvarchar(100)| Yes      | User who last updated the record                |

#### Indexes

| Index Name     | Column(s) | Purpose                    |
|----------------|-----------|----------------------------|
| IX_Tasks_Title | Title     | Search and filter by title |
| IX_Tasks_Status| Status    | Filter by status           |
| IX_Tasks_DueDate | DueDate | Filter by due date range   |

#### Status Enum (stored as int)

| Value | Name       |
|-------|------------|
| 0     | Pending    |
| 1     | InProgress |
| 2     | Completed  |

---

## Connection String Examples

**LocalDB (default):**
```
Server=(localdb)\mssqllocaldb;Database=TaskListDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;
```

**SQL Server Express:**
```
 "ConnectionStrings": {
   "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=TaskListDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
 },

**Named instance with credentials:**
```
 "ConnectionStrings": {
   "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=TaskListDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
 },
```

---

## EF Core Migrations

- Migrations folder: `TaskApi/Migrations/`
- Initial migration: `InitialCreate` creates the `Tasks` table and indexes.
- Apply: `dotnet ef database update` (from `TaskApi` directory).
- Add new migration: `dotnet ef migrations add YourMigrationName`.
