# API Routes

Base URL: `/api/tasks` (e.g. `https://localhost:7095/api/tasks`)

All responses are JSON and follow the wrapper: `{ "success": boolean, "message": string | null, "data": T | null, "errors": string[] | null }`.

---

## Task endpoints

| Method | Route | Description |
|--------|--------|-------------|
| GET | `/api/tasks/summary` | Get task counts (total, pending, inProgress, completed). Returns 200. |
| GET | `/api/tasks` | Get paginated tasks. Query: `pageNumber`, `pageSize`, `searchTitle`, `status`, `dueDateFrom`, `dueDateTo`. Returns 200. |
| GET | `/api/tasks/{id}` | Get task by id. Returns 200 or 404. |
| POST | `/api/tasks` | Create task. Body: TaskCreateDto. Returns 201 or 400. |
| PUT | `/api/tasks/{id}` | Update task. Body: TaskUpdateDto. Returns 200, 400, or 404. |
| DELETE | `/api/tasks/{id}` | Delete task. Returns 200 or 404. |

---

## HTTP status codes

- **200 OK** – Success (GET, PUT, DELETE success).
- **201 Created** – Task created (POST); response includes created resource.
- **400 Bad Request** – Validation failed or invalid input.
- **404 Not Found** – Task or resource not found.
- **500 Internal Server Error** – Unhandled server error (via middleware).
