# Student Attendance Management System (SAMS)

**Institution:** Haramaya University  
**Department:** Software Engineering  
**Team Size:** 5 Developers

---

## 1. Project Overview

The **Student Attendance Management System (SAMS)** is a modular, full-stack web application built for Haramaya University to manage academic structures, users, students, instructors, courses, class schedules, attendance sessions, attendance records, and attendance audit history.

This repository contains the initialized project foundation designed so all five team members can develop their assigned modules independently with minimal merge conflicts and clear architectural boundaries.

---

## 2. Technology Stack

| Layer | Technology |
| :--- | :--- |
| **Frontend** | React.js, Vite, JavaScript (JSX), React Router, Axios, CSS |
| **Main Backend API** | ASP.NET Core Web API (.NET 9 / C#), JWT Auth, Swagger / OpenAPI, `HttpClient` |
| **Database Access Service** | Node.js, TypeScript, Express.js, Prisma ORM, Zod |
| **Database** | MySQL Server 8.0+ (managed via Prisma Migrate) |
| **Collaboration** | Git, GitHub, Environment Variables, Postman-compatible REST APIs |

---

## 3. Architecture Overview

SAMS uses a strict three-tier + internal data-access service architecture:

```text
React Frontend (Vite)
        │  HTTPS / JSON + JWT Bearer Token
        ▼
ASP.NET Core Web API (Public API, Auth, RBAC, Business Rules, Validation)
        │  Internal HTTP + X-Service-Key Header
        ▼
Internal Prisma Service (Node.js + TypeScript + Express + Prisma ORM)
        │  MySQL Protocol
        ▼
MySQL Server (19 Approved Tables + SQL Constraints)
```

- **React** communicates **only** with the **ASP.NET Core Web API**.
- **ASP.NET Core Web API** owns authentication, authorization, business logic, input validation, API response formatting, and orchestration.
- **Prisma Service** is an internal-only microservice owning Prisma models, database queries, transactions, and migrations.

---

## 4. Repository Structure

```text
SAMS/
├── backend/                  # ASP.NET Core Clean Architecture solution (SAMS.sln)
│   ├── SAMS.API/             # Public REST API, controllers, middleware, Swagger
│   ├── SAMS.Core/            # Entities, enums, core DTOs, core interfaces
│   ├── SAMS.Application/     # Application services, DTOs, validators, mappings
│   ├── SAMS.Infrastructure/  # Typed Prisma HttpClient, JWT auth, DI
│   └── SAMS.Tests/           # Unit and integration tests
├── prisma-service/           # Internal Node.js + TypeScript + Prisma ORM service
│   ├── prisma/               # schema.prisma, SQL migrations, seed.ts
│   └── src/                  # Express app, routes, controllers, services, validators
├── frontend/                 # React + Vite JSX application
│   └── src/                  # Layout, shared components, context, routes, 5 feature modules
├── documentation/            # Architecture, API, Git workflow, team & module docs
├── .gitignore
└── README.md
```

---

## 5. Prerequisites

Ensure the following tools are installed locally before setting up the project:

- **Git** (2.40+)
- **.NET SDK** (9.0+)
- **Node.js** (20 LTS+ recommended) and **npm**
- **MySQL Server** (8.0.16+ required for `CHECK` constraints and stored generated columns)

---

## 6. Environment Configuration

Never commit `.env` files or secrets to Git. Copy the example configuration files and populate them with local credentials:

1. **Prisma Service (`prisma-service/.env`)**
   ```bash
   cp prisma-service/.env.example prisma-service/.env
   ```
   Configure `DATABASE_URL`, `PORT`, and `SERVICE_AUTH_SECRET`.

2. **ASP.NET Core (`backend/SAMS.API/appsettings.Development.json` or User Secrets)**
   Use `dotnet user-secrets` or an untracked `appsettings.Development.json` (excluded in `.gitignore`) based on `backend/SAMS.API/appsettings.json` to configure:
   - `JwtSettings:SecretKey`
   - `JwtSettings:Issuer`
   - `JwtSettings:Audience`
   - `PrismaService:BaseUrl`
   - `PrismaService:ServiceAuthSecret`
   - `Cors:AllowedOrigins`

   > **Important:** `PrismaService:ServiceAuthSecret` in ASP.NET Core must match `SERVICE_AUTH_SECRET` in `prisma-service/.env`.

3. **Frontend (`frontend/.env`)**
   ```bash
   cp frontend/.env.example frontend/.env
   ```
   Configure `VITE_API_BASE_URL` (default: `http://localhost:5050/api`).

---

## 7. Database Initialization

1. Ensure MySQL Server 8.0+ is running and an empty `sams_db` database exists (or let Prisma create it if the MySQL user has `CREATE` privileges).
2. Navigate to `prisma-service/` and install dependencies:
   ```bash
   cd prisma-service
   npm install
   ```
3. Generate Prisma Client:
   ```bash
   npx prisma generate
   ```
4. Apply the approved initial migration (includes all 19 tables, foreign keys, indexes, `CHECK` constraints, and single-current-year guard):
   ```bash
   npx prisma migrate deploy
   ```
   *(For local development where you want Prisma to track history: `npx prisma migrate dev` — only the Team Lead authors new migrations.)*
5. Seed initial roles (`System Administrator`, `Department Head`, `Instructor`):
   ```bash
   npx prisma db seed
   ```

---

## 8. Running All Three Services

Open three terminals from the repository root:

### Terminal 1 — Internal Prisma Data Service
```bash
cd prisma-service
npm install
npm run dev
```
Runs by default on `http://localhost:4001`. Health check: `GET http://localhost:4001/health`.

### Terminal 2 — ASP.NET Core Web API
```bash
cd backend
dotnet restore
dotnet run --project SAMS.API
```
Runs by default on `http://localhost:5050`.
- Swagger UI: `http://localhost:5050/swagger`
- Health check (verifies API + Prisma service connectivity): `GET http://localhost:5050/api/health`

### Terminal 3 — React Frontend
```bash
cd frontend
npm install
npm run dev
```
Runs by default on `http://localhost:5173`.

---

## 9. Team Collaboration Instructions

- Review [Architecture.md](documentation/Architecture.md), [Team-Guidelines.md](documentation/Team-Guidelines.md), [Git-Workflow.md](documentation/Git-Workflow.md), and [Module-Responsibilities.md](documentation/Module-Responsibilities.md) before writing code.
- Always branch off the latest `develop` branch using your assigned `feature/<module>` branch.
- Do not modify the 19-table schema, shared relationships, or cross-module contracts without Team Lead approval.

