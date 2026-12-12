# SAMS Module Responsibilities

Each of the five team members owns full-stack implementation (React feature folder, ASP.NET Core controllers/services/DTOs, and Prisma service routes/services/validators) for their assigned module.

---

## Member 1 — Team Lead (Authentication, Users & Integration)

- **Branch:** `feature/authentication`
- **Assigned Tables:** `Users`, `Roles`, `UserRoles`
- **Backend Ownership:**
  - `AuthController`, `UsersController`, `RolesController`
  - JWT generation/validation, password hashing, RBAC policies
  - `PrismaService` internal `/internal/users` & `/internal/roles` endpoints
- **Frontend Ownership:**
  - `frontend/src/features/authentication/`
  - Login flow, `AuthContext`, user administration screens
- **Cross-Cutting Responsibilities:**
  - Repository administration, PR reviews, release merges to `main`
  - Prisma schema & migration coordination
  - Shared architecture & integration testing

---

## Member 2 — Academic Structure Management

- **Branch:** `feature/academic`
- **Assigned Tables:** `Colleges`, `Departments`, `AcademicYears`, `Semesters`, `Batches`, `Sections`
- **Backend Ownership:**
  - Academic structure controllers, services, DTOs, and validators
  - Enforcing date range rules (`EndDate > StartDate`) and active/current academic year business rules
  - `prisma-service` `/internal/academic` endpoints
- **Frontend Ownership:**
  - `frontend/src/features/academic/`
  - College, department, academic year, semester, batch, and section management UIs

---

## Member 3 — Student and Enrollment Management

- **Branch:** `feature/students`
- **Assigned Tables:** `Students`, `Enrollments`
- **Backend Ownership:**
  - `StudentsController`, `EnrollmentsController`
  - Student registration, profile updates, section assignment, enrollment status transitions (`Enrolled`, `Dropped`, `Completed`)
  - `prisma-service` `/internal/students` endpoints
- **Frontend Ownership:**
  - `frontend/src/features/students/`
  - Student directory, search/filtering, registration forms, course enrollment screens

---

## Member 4 — Course and Schedule Management

- **Branch:** `feature/courses`
- **Assigned Tables:** `Instructors`, `Courses`, `CourseOfferings`, `CourseOfferingInstructors`, `ClassSchedules`
- **Backend Ownership:**
  - Instructors, courses, course offerings, instructor assignments, and timetable/class schedule controllers & services
  - Schedule time & day-of-week validation (`1..7`, `EndTime > StartTime`, `EffectiveTo >= EffectiveFrom`)
  - `prisma-service` `/internal/courses` endpoints
- **Frontend Ownership:**
  - `frontend/src/features/courses/`
  - Instructor profiles, course catalog, offering setup, timetable views

---

## Member 5 — Attendance Management

- **Branch:** `feature/attendance`
- **Assigned Tables:** `AttendanceSessions`, `AttendanceRecords`, `AttendanceChanges`
- **Backend Ownership:**
  - Attendance session creation/closing, attendance marking (`Present`, `Absent`, `Late`), correction workflows with mandatory audit trail (`AttendanceChanges`), and attendance reporting
  - `prisma-service` `/internal/attendance` transactional endpoints
- **Frontend Ownership:**
  - `frontend/src/features/attendance/`
  - Session launcher, roll-call marking interface, correction modal, audit history & reports

---

## Shared Responsibilities (Team-Wide)

- Shared UI shell (`components/layout`, `components/common`), `apiClient`, and `SAMS.Core` shared contracts are coordinated with the Team Lead before editing.
- Cross-module queries (e.g., Attendance reading Enrollments and ClassSchedules) must use agreed service interfaces rather than bypassing module boundaries.

