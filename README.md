# Employee Management & Payroll

[![CI](https://github.com/eslamee1/EmployeeManagement/actions/workflows/ci.yml/badge.svg)](https://github.com/eslamee1/EmployeeManagement/actions/workflows/ci.yml)

Repository: <https://github.com/eslamee1/EmployeeManagement>

A full-stack employee management and monthly payroll application built for the 2026 engineering
assessment: an ASP.NET Core Web API with SQL Server + EF Core on the backend, and a React +
TypeScript dashboard on the frontend.

The payroll engine is a pure, deterministic function of employee data plus configuration — no
HTTP, database or UI code participates in the calculation, so every rule is unit-tested directly.

---

## Contents

- [Quick start](#quick-start)
- [Docker quick start](#docker-quick-start)
- [Architecture](#architecture)
- [Authentication and roles](#authentication-and-roles)
- [API reference](#api-reference)
- [Employee field rules](#employee-field-rules)
- [Payroll rules](#payroll-rules)
- [Rounding policy](#rounding-policy)
- [Edge cases and behaviour](#edge-cases-and-behaviour)
- [Configuration](#configuration)
- [Structured logging and health](#structured-logging-and-health)
- [Testing](#testing)
- [Frontend](#frontend)
- [Project layout](#project-layout)
- [Detailed documentation](#detailed-documentation)
- [Assumptions](#assumptions)
- [Limitations and future work](#limitations-and-future-work)
- [AI usage](#ai-usage)

---

## Quick start

### Prerequisites

| Requirement | Version used |
|---|---|
| .NET SDK | 10.0 (any .NET 8+ SDK with a matching target works) |
| SQL Server | LocalDB / Developer / Express, Windows authentication |
| Node.js | 20+ (built with Node 22) |

### 1. Backend

```powershell
cd EmployeeManagement

# Restore, build and run the API on http://localhost:5080
dotnet run --project src\EmployeeManagement.API --urls http://localhost:5080
```

On startup the API validates the payroll and JWT configuration, applies EF Core migrations and
seeds 14 sample employees (2 of them inactive) when the table is empty. Both behaviours are
controlled by `Database:AutoMigrate` and `Database:Seed` in `appsettings.json`.

- Swagger UI: <http://localhost:5080/swagger> — use **Authorize** and paste a token from
  `POST /api/auth/login`.
- Health check: <http://localhost:5080/health>
- Demo accounts in `Development`: `hr` / `Demo.HR.2026!` (HR) and `emp` /
  `Demo.Employee.2026!` (Employee, linked to employee id `8`). These are development-only values,
  not production secrets.

All `/api/employees` endpoints now require a Bearer token. `HR` can use every endpoint; `Employee`
can only call `GET /api/employees/{id}/payslip` for its own linked `employeeId`.

If your SQL Server instance is not `localhost`, override the connection string without touching
source control:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=.\SQLEXPRESS;Database=EmployeeManagement;Trusted_Connection=True;TrustServerCertificate=True"
```

### 2. Frontend

```powershell
cd frontend
npm install
npm run dev
```

The dev server runs on <http://localhost:5173> and calls the API at `http://localhost:5080`
(configurable through `frontend/.env.local`, see `frontend/.env.example`).

### 3. Tests

```powershell
dotnet test
```

---

## Docker quick start

Docker is optional for local development, but it reproduces the whole stack without a local SQL
Server or Node installation:

```powershell
docker compose up --build
```

| Service | URL | Notes |
|---|---|---|
| Frontend | <http://localhost:3000> | nginx serves the built SPA and proxies `/api` to the API |
| API | <http://localhost:5080> | Swagger and `/health` available directly |
| SQL Server | `localhost,1433` | SA password is a development-only value in `docker-compose.yml` |

Compose waits for the SQL Server health check before starting the API. The API image is a
multi-stage build, runs as a non-root user and has its own Docker `HEALTHCHECK`. CI validates the
Compose file and builds both images; it does not run the full stack.

---

## Architecture

Four projects with dependencies pointing strictly inward:

```
EmployeeManagement.API  ──────────────►  Application  ──────────►  Domain
        │                                    ▲
        └──────────►  Infrastructure  ───────┘
```

| Project | Responsibility |
|---|---|
| **Domain** | Entities (`Employee`, `AppUser`), value objects (`Money`, `PayrollMonth`, `TaxBracket`), `PayrollConfiguration` + its validation, domain exceptions, `IClock`, repository/user contracts. No framework dependencies. |
| **Application** | Use cases (`EmployeeService`, `PayrollService`, `AuthService`), pure `PayrollCalculator`, DTOs, `EmployeeValidator`, password hashing, auth options. Depends only on Domain. |
| **Infrastructure** | EF Core `AppDbContext`, entity configuration (constraints, unique index), `EmployeeRepository`, `DbSeeder`, `SystemClock`, payroll configuration provider, configured user store, JWT token generator, database health check, design-time factory. |
| **API** | Thin controllers, RFC 7807 exception/status middleware, JWT authentication, Serilog request logging, Swagger bearer security, CORS, health endpoint, startup wiring. |

Design choices worth calling out:

- **Payroll math is a pure static function.** `PayrollCalculator.Calculate(employee, month, config)`
  takes plain inputs and returns a fully itemised payslip. `PayrollService` only resolves the
  employee, parses the month and applies the inactive-employee rule. This is why the payroll tests
  need no database, network or clock.
- **Validation is layered.** `EmployeeValidator` is a pure request validator (all field rules).
  Uniqueness is a persistence concern handled by `EmployeeService` (409) *and* a database unique
  index (`UX_Employees_Email`) that closes the race-condition window.
- **Errors are uniform.** Every failure — validation, not found, conflict, authentication,
  authorization and unhandled exceptions — is returned as RFC 7807 `application/problem+json`
  with a `traceId` extension for support.
- **Authorization stays in the API.** The React route guards are convenience only; every command
  and query is enforced by `[Authorize]` metadata and, for payslips, an explicit ownership check
  against the `employeeId` claim.
- **Logging is structured.** Serilog enriches request logs with user id and client IP, and services
  log named properties rather than interpolated strings.
- **Health is observable.** `/health` checks the SQL Server connection and Docker uses it for the
  API container health check.

For the full design rationale, alternatives and step-by-step frontend notes, see
[`docs/EXPLANATION.md`](docs/EXPLANATION.md).

---

## Authentication and roles

`POST /api/auth/login` accepts a username and password, verifies the password with PBKDF2 (salted,
100,000 iterations) and returns a signed HMAC-SHA256 JWT containing the role and, for Employee
accounts, the linked `employeeId`.

| Role | Allowed operations |
|---|---|
| `HR` | Employee list/detail/create/update/delete/departments, any employee's payslip |
| `Employee` | Only `GET /api/employees/{ownId}/payslip?month=YYYY-MM` |

Requests without a token receive `401`; a valid token with the wrong role, or an Employee asking
for another employee's payslip, receives `403`. Both are Problem Details responses. Tokens expire
after `Auth:ExpiryMinutes` (default 60), with zero clock skew.

The development signing key and demo accounts are in `appsettings.Development.json`. Production
must supply `Auth__Key` (at least 32 characters) and `Auth__Users__*` from a secret store; the API
fails fast at startup if these are missing or invalid.

---

## API reference

Base URL: `http://localhost:5080`

| Method | Route | Roles | Success | Errors |
|---|---|---|---|---|
| `POST` | `/api/auth/login` | Anonymous | `200` signed JWT session | `400` validation, `401` bad credentials |
| `GET` | `/api/employees?pageNumber=1&pageSize=10&search=&department=&status=` | HR | `200` paged result | `400`, `401`, `403` |
| `GET` | `/api/employees/{id}` | HR | `200` employee | `404`, `401`, `403` |
| `POST` | `/api/employees` | HR | `201` + `Location` | `400`, `409`, `401`, `403` |
| `PUT` | `/api/employees/{id}` | HR | `200` employee | `400`, `404`, `409`, `401`, `403` |
| `DELETE` | `/api/employees/{id}` | HR | `204` | `404`, `401`, `403` |
| `GET` | `/api/employees/departments` | HR | `200` string[] | `401`, `403` |
| `GET` | `/api/employees/{id}/payslip?month=2026-03` | HR or owning Employee | `200` payslip | `400`, `403`, `404`, `409` |
| `GET` | `/health` | Anonymous | `200` | — |

`search` matches the full name (case-insensitive contains). `status` accepts `Active` or
`Inactive` (enum serialised as a string; numeric values are rejected). `pageSize` is capped at 100.
Protected requests must send `Authorization: Bearer <token>`; the examples below assume that
header is present.

### Example: payslip

```json
GET /api/employees/8/payslip?month=2026-03
```

```json
{
  "employeeId": 8,
  "employeeName": "Ahmed Tarek",
  "department": "Finance",
  "payrollMonth": "2026-03",
  "baseSalary": 19500.00,
  "allowances": [
    { "code": "TRANSPORT", "description": "Transport allowance", "amount": 1200.00 },
    { "code": "HOUSING", "description": "Housing allowance", "amount": 2500.00 }
  ],
  "totalAllowances": 3700.00,
  "grossSalary": 23200.00,
  "taxableIncome": 23200.00,
  "taxBreakdown": [
    { "label": "0 - 10,000 (0%)", "fromAmount": 0, "toAmount": 10000, "rate": 0, "taxableAmount": 10000.00, "taxAmount": 0.00 },
    { "label": "10,000 - 20,000 (10%)", "fromAmount": 10000, "toAmount": 20000, "rate": 0.10, "taxableAmount": 10000.00, "taxAmount": 1000.00 },
    { "label": "Above 20,000 (20%)", "fromAmount": 20000, "toAmount": null, "rate": 0.20, "taxableAmount": 3200.00, "taxAmount": 640.00 }
  ],
  "totalIncomeTax": 1640.00,
  "insuranceRate": 0.11,
  "insuranceBasis": 19500.00,
  "insuranceCap": 2500.00,
  "insuranceCapReached": false,
  "socialInsurance": 2145.00,
  "otherDeductions": [
    { "code": "LOAN", "description": "Monthly loan repayment", "amount": 500.00 }
  ],
  "totalOtherDeductions": 500.00,
  "netSalary": 18915.00
}
```

### Example: validation error

```json
POST /api/employees
{
  "fullName": "", "email": "bad", "jobTitle": "", "department": "",
  "hireDate": "2099-01-01", "baseMonthlySalary": 0, "status": "Active"
}
```

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "See the errors field for details.",
  "instance": "/api/employees",
  "errors": {
    "FullName": ["Full name is required."],
    "Email": ["Email format is invalid."],
    "JobTitle": ["Job title is required."],
    "Department": ["Department is required."],
    "HireDate": ["Hire date cannot be in the future."],
    "BaseMonthlySalary": ["Base monthly salary must be greater than zero."]
  },
  "traceId": "0HNQDA1I5CKP7:00000001"
}
```

Duplicate email returns `409 Conflict` with the same `errors` shape (`"email": [...]`) so the UI
can highlight the field while still treating it as a conflict rather than a format error.

---

## Employee field rules

Every rule is enforced server-side in `EmployeeValidator` (the client repeats them for UX only).

| Field | Rule |
|---|---|
| `fullName` | Required, 3–100 chars, at least two words separated by a single space, letters with optional `-` or `'` |
| `email` | Required, valid address (parsed via `System.Net.Mail.MailAddress`), max 254 chars, no consecutive dots, **normalised** to trimmed lowercase and **unique** (case-insensitive) |
| `jobTitle` | Required, 2–100 chars, letters/numbers/spaces and limited punctuation (`& . , / + -`) |
| `department` | Required, 2–100 chars, letters/spaces and limited punctuation (`& ' -`) |
| `hireDate` | Required, not before `1900-01-01`, not in the future (compared against the server's local date via `IClock`) |
| `baseMonthlySalary` | Required, `> 0`, max 1,000,000,000, at most 2 decimal places |
| `status` | Must be `Active` or `Inactive` |

---

## Payroll rules

All inputs come from configuration (`appsettings.json` → `Payroll`), not hard-coded constants.

```
grossSalary      = baseSalary + Σ allowances
taxableIncome    = grossSalary                      (allowances are taxable — see assumptions)
incomeTax        = Σ marginal tax per bracket
insuranceBasis   = baseSalary                       (not gross)
socialInsurance  = min(insuranceBasis × rate, cap)  (cap optional)
netSalary        = grossSalary − incomeTax − socialInsurance − Σ otherDeductions
```

**Progressive marginal tax.** Brackets are half-open intervals `[from, to)`. Each rate applies only
to the slice of income inside its bracket, so crossing into a higher bracket never retroactively
taxes the whole salary. The default configuration is 0% up to 10,000, 10% from 10,000 to 20,000,
and 20% above 20,000.

**Social insurance.** A single configurable rate applied to the base salary, with an optional
monthly cap. The cap is considered *reached* only when the uncapped contribution is **strictly
greater** than the cap; equality is a normal, uncapped result. The payslip reports the basis, the
cap, and whether the cap was applied so the figure is auditable.

**Allowances and deductions.** Both are lists of `{ code, description, amount }` items, itemised
on the payslip and totalled. They are configuration-driven, so adding a line item requires no code
change.

Configuration is validated at startup (`PayrollConfiguration.Validate()`): brackets must be
ordered, contiguous, start at 0, have exactly one open-ended final bracket, and use rates in
`[0, 1]`; the insurance rate must be in `[0, 1]` and the cap non-negative when present. An invalid
configuration fails fast instead of silently producing wrong payslips.

---

## Rounding policy

- All arithmetic uses `decimal` at full precision.
- Each monetary component is rounded **once**, to **2 decimal places**, using
  **`MidpointRounding.AwayFromZero`** (commercial rounding: 0.005 → 0.01).
- Totals are built from the already-rounded components, and net salary is computed from the
  rounded gross, tax, insurance and deductions.
- Consequence: the payslip **reconciles exactly**. `gross − tax − insurance − deductions` equals
  `net` with no hidden residual, and the sum of the displayed lines equals the displayed total.

---

## Edge cases and behaviour

| Case | Behaviour |
|---|---|
| Inactive employee requests a payslip | `409 Conflict` — payslips are only generated for active employees. Reactivate first. |
| Unknown employee id | `404` for every route, including payslip. |
| Missing `month` | `400` with a field error on `month`. |
| Invalid `month` (`2026-13`, `2026-3`, `March`) | `400` with a field error on `month`. |
| Employee hired after the payroll month | Payslip is still generated from current data; the calculator does not pro-rate (see limitations). |
| Salary below the first bracket | Zero tax, no error. |
| Salary exactly at a bracket boundary | The boundary amount is taxed at the lower bracket only (half-open intervals). |
| Insurance contribution exactly equal to the cap | Not flagged as capped; contribution equals the cap. |
| Insurance contribution above the cap | Contribution equals the cap, `insuranceCapReached: true`. |
| No cap configured | Full contribution, `insuranceCap: null`. |
| Empty database | List returns an empty page, not an error; the UI shows an empty state. |
| Duplicate email (same or different case) | `409 Conflict` plus the unique index as a backstop. |
| Concurrency on duplicate email | Database unique violation is translated to the same `409` response. |
| Invalid payroll configuration | Startup fails with a clear message. |
| Unexpected exception | `500` Problem Details with a generic message; details stay in server logs. |

---

## Structured logging and health

- Serilog writes structured console logs and enriches each request log with `UserId` and
  `ClientIp`. Service logs use named properties such as `{EmployeeId}`, `{Role}`, `{Username}` and
  `{Department}` instead of interpolated strings.
- `/health` is an anonymous liveness/readiness probe that checks the database can connect. Docker
  uses the same endpoint in the API container health check.

## Configuration

`src/EmployeeManagement.API/appsettings.json`:

```jsonc
{
  "ConnectionStrings": { "DefaultConnection": "Server=localhost;Database=EmployeeManagement;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True" },
  "Auth": {
    "Key": "<32+ chars, secret store in production>",
    "Issuer": "EmployeeManagement.Api",
    "Audience": "EmployeeManagement.Client",
    "ExpiryMinutes": 60
  },
  "Cors": { "AllowedOrigins": ["http://localhost:5173"] },
  "Database": { "AutoMigrate": true, "Seed": true },
  "Logging": { "MinimumLevel": "Information" },
  "Payroll": {
    "TaxBrackets": [
      { "fromAmount": 0, "toAmount": 10000, "rate": 0, "label": "0 - 10,000 (0%)" },
      { "fromAmount": 10000, "toAmount": 20000, "rate": 0.10, "label": "10,000 - 20,000 (10%)" },
      { "fromAmount": 20000, "toAmount": null, "rate": 0.20, "label": "Above 20,000 (20%)" }
    ],
    "insuranceRate": 0.11,
    "insuranceCap": 2500,
    "allowances": [
      { "code": "TRANSPORT", "description": "Transport allowance", "amount": 1200 },
      { "code": "HOUSING", "description": "Housing allowance", "amount": 2500 }
    ],
    "otherDeductions": [
      { "code": "LOAN", "description": "Monthly loan repayment", "amount": 500 }
    ]
  }
}
```

No secrets are committed. Use environment variables (`ConnectionStrings__DefaultConnection`,
`Auth__Key`, `Auth__Users__*`) or user-secrets for anything sensitive; `.env.example` documents
the available keys.

### Migrations

The design-time factory lives in the Infrastructure project, so migrations are created and applied
against it directly:

```powershell
dotnet ef migrations add <Name> --project src\EmployeeManagement.Infrastructure --startup-project src\EmployeeManagement.Infrastructure
dotnet ef database update --project src\EmployeeManagement.Infrastructure --startup-project src\EmployeeManagement.Infrastructure
```

---

## Testing

```powershell
dotnet test
```

**138 unit tests, all passing.** They run with no database, no network and no clock dependency
(a `FixedClock` fake supplies "today"). Coverage focuses on the risky logic:

- **Payroll calculator** — bracket boundaries, zero/low/high income, cap equality vs. excess,
  rounding half-away-from-zero, exact reconciliation, multiple allowances/deductions.
- **Payroll configuration validation** — gaps, overlaps, unsorted brackets, missing open-ended
  bracket, bad rates, negative cap.
- **Payroll service** — month parsing, unknown employee, inactive employee, correct delegation.
- **Employee validator** — every field rule, stricter name/title/department/date rules, boundary
  lengths, email formats and normalisation.
- **Employee service** — pagination limits, status filter, duplicate email on create/update,
  update keeping its own email, not-found handling.
- **Auth** — valid login, role/employee claims, wrong password, unknown user, missing credentials,
  and PBKDF2 password verification.
- **Payroll month** — parsing and formatting.

---

## Frontend

React 19 + TypeScript + Vite, React Router, hand-written CSS (no UI framework).

- **Authentication** — login page, token/session storage, protected routes and role-aware
  navigation. The UI hides HR-only screens, but the API remains the authority.
- **Employees** — searchable, filterable (department, status), paginated table with create/edit
  modal, delete confirmation, inline field errors and success notices.
- **Payslips** — HR selects any employee and month; Employee accounts can only generate their own
  payslip. Every amount is rendered directly from the API response.
- **States** — explicit loading, empty, and error states everywhere; errors surface the API's
  Problem Details message and trace id.

```powershell
cd frontend
npm install
npm run dev      # http://localhost:5173
npm run build    # type-check + production bundle
npm run lint
```

---

## Project layout

```
EmployeeManagement/
├─ src/
│  ├─ EmployeeManagement.Domain/          # entities, value objects, auth/payroll contracts
│  ├─ EmployeeManagement.Application/     # services, calculator, DTOs, validation, auth
│  ├─ EmployeeManagement.Infrastructure/  # EF Core, repositories, auth, health, migrations
│  └─ EmployeeManagement.API/             # controllers, middleware, Serilog, Swagger, Program.cs
├─ tests/
│  └─ EmployeeManagement.UnitTests/       # xUnit: 138 tests + fakes
├─ frontend/                              # React + TypeScript dashboard
├─ docs/                                  # bilingual deep-dive and Q&A
├─ .github/workflows/ci.yml               # build, test, lint, Docker validation
├─ docker-compose.yml
├─ Dockerfile
├─ ai-usage/                              # prompt, approach and tool disclosure
├─ .env.example
└─ README.md
```

---

## Assumptions

1. **Allowances are taxable**, so taxable income equals gross salary. If an allowance should be
   tax-exempt, it must be excluded from `taxableIncome` in `PayrollCalculator`.
2. **Insurance is based on base salary**, not gross, and the cap applies to the monthly
   contribution amount (not the insurable wage).
3. **Tax brackets are monthly**, applied to one month's taxable income, not annualised.
4. **"Today" for the hire-date rule is the server's local date**, injected through `IClock` so it
   is deterministic in tests.
5. **Case-insensitive name search relies on the database collation.** The default SQL Server
   installation is case-insensitive; a case-sensitive collation would need `LOWER()` or an explicit
   CI collation in `EmployeeRepository.GetPagedAsync`.
6. **Currency is a single, unspecified unit.** Amounts are formatted with two decimals and a
   thousands separator; no currency symbol is assumed.
7. **Employees are hard-deleted.** There is no soft-delete or audit trail.
8. **A payslip is computed from the employee's current salary**; there is no salary history or
   effective-dated compensation.

---

## Limitations and future work

- Demo users are config-backed for assessment convenience; production should move users to a
  persistent store, add password rotation and consider refresh/revocation.
- No salary history, so historical payslips recompute from today's salary rather than the salary
  in effect for that month.
- No pro-rating for mid-month hires/terminations and no leave or overtime handling.
- No pagination on the payslip page's employee picker beyond the first 100 employees.
- Payroll configuration is file-based; it is validated but not editable at runtime.
- No integration tests against a real SQL Server in CI (unit tests intentionally avoid a database);
  adding a Testcontainers-based suite would be the next step.
- No export (PDF/CSV) of payslips.
- Frontend has no component/E2E tests committed; flows were verified manually and through targeted
  live API probes.

## Detailed documentation

- [`docs/EXPLANATION.md`](docs/EXPLANATION.md) — bilingual Arabic/English deep dive covering how
  every point is implemented, why, before/after, alternatives and frontend step-by-step details.
- [`docs/Q_AND_A.md`](docs/Q_AND_A.md) — bilingual Arabic/English question-and-answer reference
  with suggested discussion questions and answers.

---

## AI usage

See [`ai-usage/README.md`](ai-usage/README.md) for the summary, [`ai-usage/transcript.md`](ai-usage/transcript.md)
for the exported full prompt/chat sessions, and [`ai-usage/approach.md`](ai-usage/approach.md) for
how AI was used, which parts were AI-assisted, and the tools/skills involved.
