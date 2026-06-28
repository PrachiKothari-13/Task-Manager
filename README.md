# TaskManager — Internal Team Task Tracker

A full-stack task management system built with **.NET 8 Web API**, **React**, and **SQL Server**.

---

## Architecture

```
taskmanager/
├── TaskManager.API/          # .NET 8 Web API (EF Core, controllers, services)
│   ├── Controllers/          # TasksController
│   ├── Data/                 # DbContext + seed data
│   ├── DTOs/                 # Request/response models
│   ├── Middleware/           # Global exception handler
│   ├── Migrations/           # EF Core code-first migrations
│   ├── Models/               # TaskItem entity
│   └── Services/             # ITaskService / TaskService
├── TaskManager.Shared/       # .NET Standard 2.1 shared library (enums)
├── frontend/                 # React + Vite SPA
│   └── src/
│       ├── api/              # API client (fetch wrapper)
│       ├── components/       # TaskForm, SummaryPanel
│       └── types/            # Constants (status/priority metadata)
├── docker-compose.yml        # Full-stack Docker Compose
├── Dockerfile.api            # API container
├── Dockerfile.frontend       # Nginx + React container
├── seed.sql                  # Standalone SQL seed + summary query
└── README.md
```

---

## Prerequisites

| Tool | Version |
|---|---|
| .NET SDK | 8.0+ |
| Node.js | 18+ |
| SQL Server | LocalDB, Docker, or full install |
| Docker (optional) | 24+ |

---

## Option A — Run locally (LocalDB)

### 1. Database

The API auto-applies EF migrations on startup, including the 12 seed tasks. If you're using LocalDB the connection string in `appsettings.json` already points to `(localdb)\mssqllocaldb`.

To run migrations manually:

```bash
cd TaskManager.API
dotnet ef database update
```

### 2. API

```bash
cd TaskManager.API
dotnet run
# API: https://localhost:7001
# Swagger: https://localhost:7001/swagger
```

### 3. Frontend

```bash
cd frontend
npm install
npm run dev
# App: http://localhost:3000
```

The Vite dev server proxies `/api/*` → `https://localhost:7001/api/*`.

---

## Option B — Docker Compose (SQL Server in container)

```bash
docker compose up --build
```

| Service | URL |
|---|---|
| Frontend | http://localhost:3000 |
| API | http://localhost:8080 |
| SQL Server | localhost:1433 |

> Migrations and seed data run automatically when the API container starts.

---

## API Endpoints

| Method | Path | Description |
|---|---|---|
| `GET` | `/api/tasks` | List all tasks (optional `?status=0&priority=2`) |
| `GET` | `/api/tasks/{id}` | Get a single task |
| `GET` | `/api/tasks/summary` | Count grouped by status × priority (raw SQL) |
| `POST` | `/api/tasks` | Create a new task |
| `PUT` | `/api/tasks/{id}` | Update an existing task |
| `DELETE` | `/api/tasks/{id}` | Soft-delete a task |

### Enums

**Status:** `0` = To Do · `1` = In Progress · `2` = Done · `3` = Blocked

**Priority:** `0` = Low · `1` = Medium · `2` = High · `3` = Critical

### Example — Create a task

```json
POST /api/tasks
{
  "title": "Fix login bug",
  "description": "Users on iOS 17 can't log in with biometrics.",
  "status": 0,
  "priority": 2,
  "assignedTo": "Alice Chen"
}
```

### Example — Filter tasks

```
GET /api/tasks?status=1&priority=3
```

---

## Key design decisions

### Shared library
`TaskManager.Shared` targets `netstandard2.1` and houses the `TaskStatus` and `TaskPriority` enums. This demonstrates cross-framework awareness — the same enum definitions can be consumed by .NET Framework, .NET Core, or Xamarin projects without retargeting.

### Soft delete
`TaskItem.IsDeleted` is backed by a **global query filter** in EF Core (`HasQueryFilter(e => !e.IsDeleted)`). All EF queries automatically exclude deleted records; the raw SQL summary endpoint filters manually with `WHERE IsDeleted = 0`.

### LINQ filtering + sorting
`TaskService.GetAllTasksAsync` builds a composable `IQueryable`, applies optional `Where` predicates, then sorts by priority descending and creation date ascending — all translated to a single SQL statement.

### Raw SQL summary
`GET /api/tasks/summary` executes a `SqlCommand` directly against ADO.NET (no EF), returning `COUNT(*)` grouped by `Status` and `Priority`.

### Global exception handler
`GlobalExceptionHandlerMiddleware` catches any unhandled exception and returns a consistent JSON error envelope:

```json
{
  "message": "Task 99 not found",
  "details": "KeyNotFoundException",
  "statusCode": 404,
  "timestamp": "2024-07-01T12:00:00Z"
}
```

---

## Running the summary SQL manually

```sql
SELECT
    CASE Status WHEN 0 THEN 'To Do' WHEN 1 THEN 'In Progress'
                WHEN 2 THEN 'Done'  WHEN 3 THEN 'Blocked' END AS Status,
    CASE Priority WHEN 0 THEN 'Low' WHEN 1 THEN 'Medium'
                  WHEN 2 THEN 'High' WHEN 3 THEN 'Critical' END AS Priority,
    COUNT(*) AS Count
FROM Tasks
WHERE IsDeleted = 0
GROUP BY Status, Priority
ORDER BY Status, Priority;
```

---

## Frontend features

- **Kanban board** — four columns (To Do / In Progress / Done / Blocked), cards sorted by priority
- **Priority colour-coding** — Critical (red), High (amber), Medium (blue), Low (grey)
- **Inline status change** — dropdown on each card, immediate API call
- **Create / edit modal** — full validation with inline field errors
- **Filter bar** — filter by status and/or priority, with active filter count
- **Summary modal** — fetches `GET /api/tasks/summary` and renders a cross-tab matrix
- **Toast notifications** — success/error feedback for every mutation
- **Empty + error states** — retry button on API failure

---

## Bonus features implemented

| Feature | Location |
|---|---|
| Shared .NET Standard library | `TaskManager.Shared/` |
| Docker Compose full stack | `docker-compose.yml` |
| Swagger/OpenAPI | `https://localhost:7001/swagger` |
| Summary raw SQL endpoint | `GET /api/tasks/summary` |
