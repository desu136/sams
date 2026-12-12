# SAMS System Architecture

## 1. Architectural Overview

The Student Attendance Management System (SAMS) implements a strict layered architecture separating presentation, business logic/security, data-access persistence, and relational storage:

```text
┌──────────────────────────────────────────────────────────────────┐
│  1. React Frontend (Vite + React Router + Axios)                 │
│     Public SPA — No direct database or Prisma access             │
└───────────────────────────────┬──────────────────────────────────┘
                                │ HTTP/HTTPS + JSON + JWT Bearer
                                ▼
┌──────────────────────────────────────────────────────────────────┐
│  2. ASP.NET Core Web API (Public Backend & Orchestrator)         │
│     • SAMS.API (Controllers, Middleware, Swagger, JWT, CORS)     │
│     • SAMS.Application (Services, DTOs, Validators, Mappings)    │
│     • SAMS.Core (Domain Entities, Enums, Interfaces)             │
│     • SAMS.Infrastructure (Typed HttpClient, Auth Providers)     │
└───────────────────────────────┬──────────────────────────────────┘
                                │ Internal HTTP + X-Service-Key
                                ▼
┌──────────────────────────────────────────────────────────────────┐
│  3. Internal Prisma Data-Access Service (Node.js + TS + Express) │
│     • Service-to-service auth middleware (constant-time check)   │
│     • Domain-scoped internal endpoints + Zod validation          │
│     • Prisma Client + Transaction support                        │
└───────────────────────────────┬──────────────────────────────────┘
                                │ MySQL Protocol
                                ▼
┌──────────────────────────────────────────────────────────────────┐
│  4. MySQL Server 8.0+ (19 Approved Tables + SQL Constraints)     │
└──────────────────────────────────────────────────────────────────┘
```

---

## 2. Component Responsibilities

### 2.1 React Frontend (`frontend/`)
- Renders the responsive user interface and manages client-side navigation via React Router.
- Uses a single centralized Axios client (`src/services/apiClient.js`) configured via `VITE_API_BASE_URL`.
- Attaches JWT access tokens to outgoing requests to ASP.NET Core and handles `401` responses consistently.
- **Never** communicates directly with MySQL or the internal Prisma service.

### 2.2 ASP.NET Core Web API (`backend/`)
- **Primary Public API**: The sole entry point for frontend and Postman clients.
- **Authentication & Authorization**: Issues and validates JWTs, hashes passwords, and enforces role-based policies (`System Administrator`, `Department Head`, `Instructor`).
- **Business Logic & Validation**: Owns domain rules (e.g., attendance correction permissions, schedule conflict checks, academic year state rules).
- **Standard Response Envelope**: Wraps all responses in `ApiResponse<T>` (`success`, `message`, `data` / `errors`) with consistent HTTP status codes.
- **Global Exception Handling**: Catches unhandled exceptions and translates downstream `PrismaServiceException` errors into clean public API responses without leaking secrets or stack traces.

### 2.3 Internal Prisma Data-Access Service (`prisma-service/`)
- **Internal Only**: Binds to localhost/internal network and rejects requests lacking a valid `X-Service-Key` matching `SERVICE_AUTH_SECRET`.
- **Database Ownership**: Owns `prisma/schema.prisma`, SQL migrations, and `prisma/seed.ts`.
- **Domain-Scoped Endpoints**: Exposes structured internal routes (`/internal/health`, `/internal/auth`, `/internal/academic`, `/internal/students`, `/internal/courses`, `/internal/attendance`) validated with Zod.
- **No Arbitrary SQL**: Does not expose raw SQL execution endpoints.
- **No Duplicated Business Rules**: Performs persistence, relational queries, transactions, and database error mapping (`P2002` unique conflict, `P2003` foreign key violation, `P2025` not found).

### 2.4 MySQL Database
- Enforces relational integrity across the 19 approved tables using foreign keys, composite unique constraints, indexes, `CHECK` constraints (MySQL 8.0.16+), and a stored generated guard column enforcing at most one current `AcademicYear`.

---

## 3. Security Boundaries

1. **Network Exposure**: Only the React frontend and ASP.NET Core API are user-facing. The Prisma service must run on an internal port/network not exposed to external clients.
2. **Service-to-Service Authentication**: Every `/internal/*` route on the Prisma service requires the `X-Service-Key` header verified with `crypto.timingSafeEqual`.
3. **Credential Hygiene**: Password hashes (`PasswordHash`), JWT signing keys, and `SERVICE_AUTH_SECRET` are never returned in public API responses or committed to Git.
4. **CORS Restriction**: ASP.NET Core explicitly restricts cross-origin requests to configured `Cors:AllowedOrigins` (default `http://localhost:5173`).

---

## 4. Error Translation Flow (Prisma → ASP.NET Core → React)

1. Prisma throws a known error (e.g., `P2002` unique constraint violation).
2. Prisma service error middleware maps `P2002` → HTTP `409 Conflict`, `P2025` → HTTP `404 Not Found`, `P2003` → HTTP `400 Bad Request` / `409 Conflict`, Zod validation errors → HTTP `400 Bad Request`, returning `{ success: false, message, errors }`.
3. `PrismaApiClient` in `SAMS.Infrastructure` inspects non-2xx responses and throws `PrismaServiceException` preserving the HTTP status code and error payload.
4. `GlobalExceptionMiddleware` in `SAMS.API` translates `PrismaServiceException` into the standardized public `ApiResponse` with the matching HTTP status code (400/404/409/500).

