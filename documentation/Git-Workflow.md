# SAMS Git Workflow

**Repository Name:** `SAMS-Haramaya-University`

---

## 1. Branch Structure

| Branch | Purpose | Protection Rule |
| :--- | :--- | :--- |
| `main` | Production-ready, tested releases | No direct commits; Team Lead merges from `develop` |
| `develop` | Shared team integration branch | No direct commits (PR only, except authorized shared setup) |
| `feature/authentication` | Member 1 — Auth & Users | Branched from `develop` |
| `feature/academic` | Member 2 — Academic Structure | Branched from `develop` |
| `feature/students` | Member 3 — Students & Enrollments | Branched from `develop` |
| `feature/courses` | Member 4 — Courses & Schedules | Branched from `develop` |
| `feature/attendance` | Member 5 — Attendance & Reports | Branched from `develop` |

---

## 2. Initial Setup & Cloning

```bash
git clone <repository-url> SAMS-Haramaya-University
cd SAMS-Haramaya-University
git checkout develop
git pull origin develop
```

Switch to your assigned feature branch (or create a sub-branch from `develop`):

```bash
git checkout feature/academic
git merge develop
```

For a specific task sub-branch:

```bash
git checkout develop
git pull origin develop
git checkout -b feature/academic-colleges-crud
```

---

## 3. Commit Message Convention

Follow Conventional Commits:

- `feat: <short description>` — new feature or endpoint
- `fix: <short description>` — bug fix
- `refactor: <short description>` — code restructuring without behavior change
- `docs: <short description>` — documentation updates
- `chore: <short description>` — configuration, dependencies, tooling
- `test: <short description>` — unit/integration tests

Examples:
- `feat: implement student registration`
- `fix: correct attendance validation`
- `refactor: improve authentication service`
- `docs: update API documentation`
- `chore: configure project environment`

---

## 4. Pull Request Workflow

1. Pull the latest `develop` and merge/rebase onto your feature branch:
   ```bash
   git checkout develop
   git pull origin develop
   git checkout feature/<your-module>
   git merge develop
   ```
2. Run verification checks:
   - `dotnet build` in `backend/`
   - `npm run build` in `prisma-service/`
   - `npm run build` in `frontend/`
3. Push your branch and open a Pull Request targeting `develop`.
4. Request review from at least one team member (and the Team Lead for shared/cross-module changes).
5. Address review comments and merge only after approval.

---

## 5. Resolving Merge Conflicts

1. Never force-push shared branches (`main`, `develop`).
2. Pull `develop` into your feature branch locally and inspect conflicts.
3. Coordinate with the relevant module owner before modifying files outside your module.
4. Re-run builds and tests after resolving conflicts before pushing.

