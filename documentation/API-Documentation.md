# SAMS API Documentation

## 1. Base URLs (Local Development)

- **Public ASP.NET Core Web API:** `http://localhost:5050/api`
- **Swagger UI:** `http://localhost:5050/swagger`
- **Internal Prisma Data Service (Internal Only):** `http://localhost:4001/internal`

---

## 2. Standard Public Response Format

All ASP.NET Core endpoints return a consistent JSON envelope:

### Success Response
```json
{
  "success": true,
  "message": "Operation completed successfully",
  "data": {}
}
```

### Error Response
```json
{
  "success": false,
  "message": "Validation failed",
  "errors": [
    "Field X is required."
  ]
}
```

### HTTP Status Codes
- `200 OK`: Successful read/update/operation
- `201 Created`: Resource created
- `400 Bad Request`: Validation or malformed request error
- `401 Unauthorized`: Missing, invalid, or expired JWT
- `403 Forbidden`: Authenticated user lacks required role
- `404 Not Found`: Requested resource does not exist
- `409 Conflict`: Unique constraint or state conflict
- `500 Internal Server Error`: Unexpected server or downstream error

---

## 3. Initial Foundation Endpoints

### 3.1 Health Check (Public)
- **GET** `/api/health`
- Verifies that the ASP.NET Core API is running and checks connectivity with the internal Prisma service and MySQL database.

### 3.2 Authentication Module (Member 1 — Foundation Stubs)
- **POST** `/api/auth/login` — Planned login endpoint (returns `501` or placeholder contract until implemented in `feature/authentication`).
- **GET** `/api/auth/me` — Protected endpoint returning current JWT claims (`[Authorize]`).
- **GET** `/api/roles` — Lists available system roles (`System Administrator`, `Department Head`, `Instructor`) retrieved from MySQL via the Prisma service.

### 3.3 Module Endpoint Prefixes (Reserved for Team Members)
- **Academic Structure (Member 2):** `/api/colleges`, `/api/departments`, `/api/academic-years`, `/api/semesters`, `/api/batches`, `/api/sections`
- **Students & Enrollments (Member 3):** `/api/students`, `/api/enrollments`
- **Courses & Schedules (Member 4):** `/api/instructors`, `/api/courses`, `/api/course-offerings`, `/api/class-schedules`
- **Attendance (Member 5):** `/api/attendance-sessions`, `/api/attendance-records`, `/api/attendance-changes`

---

## 4. Internal Prisma Service Contract

All `/internal/*` endpoints require header:
```http
X-Service-Key: <SERVICE_AUTH_SECRET>
```

### Health
- `GET /health` — Public lightweight liveness probe (no database credentials exposed).
- `GET /internal/health` — Authenticated readiness probe running `SELECT 1` against MySQL.

### Domain Route Groups
- `/internal/roles` — Role lookup endpoints (`GET /internal/roles`).
- `/internal/users` — Internal user/role data operations (Member 1).
- `/internal/academic` — Colleges, departments, academic years, semesters, batches, sections (Member 2).
- `/internal/students` — Students & enrollments (Member 3).
- `/internal/courses` — Instructors, courses, course offerings, schedules (Member 4).
- `/internal/attendance` — Attendance sessions, records, and audit changes (Member 5).

*(Each domain route validates request bodies with Zod and maps Prisma errors to `400`, `404`, `409`, or `500`.)*

