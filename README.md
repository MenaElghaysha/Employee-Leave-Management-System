# Employee Leave Management System

ASP.NET Core Web API (.NET 10), React with TypeScript, SQLite.

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and Node.js 22.12 or newer.

```bash
# Terminal 1: API on http://localhost:5080
cd backend
dotnet run --project src/EmployeeLeaveManagement.Api

# Terminal 2: web app on http://localhost:5173
cd frontend
npm install
npm run dev
```

The database and demo data are created on the first start. To reset them, delete `employees.db` and restart the API.

| Role | Email | Password |
| --- | --- | --- |
| Administrator | `admin@company.com` | `Password123!` |
| Manager (IT) | `manager@company.com` | `Password123!` |
| Manager (Sales) | `manager2@company.com` | `Password123!` |
| Employee | `employee@company.com` | `Password123!` |

Run the unit tests:

```bash
cd backend
dotnet test
```

## Architecture

```text
backend/src
  EmployeeLeaveManagement.Domain          Entities and business rules. No dependencies.
  EmployeeLeaveManagement.Application     Use cases (services), DTOs and interfaces.
  EmployeeLeaveManagement.Infrastructure  EF Core, JWT, password hashing, seed data.
  EmployeeLeaveManagement.Api             Controllers and error handling.
backend/tests
  EmployeeLeaveManagement.UnitTests       Tests of the leave rules.
frontend/src
  api          HTTP client and types
  auth         Signed-in user and role check
  components   Reusable UI
  hooks        useApi (loading), useSubmit (saving), useListQuery (filters, sorting, paging)
  pages        One component per screen
```

Dependencies point inwards: Api → Infrastructure → Application → Domain.

- **Leave rules** are in `LeaveRequest` and `LeaveBalance`, so they can be tested without a database.
- **Controllers** only receive the request and call a service.
- **Services** use EF Core through `IAppDbContext`. There is no extra repository layer, because `DbSet` already is one.

## API

All endpoints need a token except `/api/auth/*`. Lists support `page`, `pageSize`, `search`, `sortBy` and `sortDesc`.

| Endpoint | Access |
| --- | --- |
| `POST /api/auth/login`, `/refresh`, `/logout` | Public |
| `GET /api/dashboard` | Everyone, content depends on the role |
| `GET /api/employees` | Administrator: all. Manager: own team |
| `GET /api/employees/me` | Everyone |
| `GET /api/employees/{id}`, `/{id}/leave-balances` | Administrator, the person's manager, the person |
| `GET /api/employees/managers` | Administrator |
| `POST /api/employees`, `PUT /{id}`, `DELETE /{id}`, `POST /{id}/activate` | Administrator |
| `GET /api/leave-requests` | Administrator: all. Manager: own team |
| `GET /api/leave-requests/mine`, `/working-days` | Everyone |
| `POST /api/leave-requests`, `POST /{id}/cancel` | Everyone, for themselves |
| `POST /api/leave-requests/{id}/approve`, `/{id}/reject` | Administrator, the employee's manager |
| `GET /api/departments`, `GET /api/leave-types` | Everyone |
| `POST`, `PUT /api/departments` and `/api/leave-types` | Administrator |
| `DELETE /api/departments/{id}` | Administrator |
| `GET /api/audit-logs` | Administrator |

Errors always look like this. `errors` is only present for invalid fields.

```json
{ "message": "The requested dates overlap with an existing leave request." }
```

| Status | When |
| --- | --- |
| 400 | Invalid input or a broken business rule |
| 401 | Not signed in |
| 403 | Signed in, but not allowed |
| 404 | Not found |
| 409 | Conflict with existing data or with a change made at the same time |
| 500 | Unexpected error. Details are only written to the log |

## Authentication

- The **access token** (JWT) lives 15 minutes and is kept in memory by the web app.
- The **refresh token** lives 7 days in an HttpOnly cookie that scripts cannot read. It works once and is replaced on every refresh. The database stores only its hash.
- Every request checks that the user is still active and has the same role, so deactivation and role changes take effect immediately.

## Concurrency

**Two managers decide on the same request at the same time.**

`LeaveRequest` and `LeaveBalance` have a `Version` that changes on every save (optimistic concurrency).

EF Core updates a row only if its version is still the one that was read. The first decision is saved. The second one changes nothing and gets `409 Conflict`.

**Two different requests of the same employee are approved at the same time.**

Both change the same balance row, so the same check applies. One may get `409` and can simply be tried again.

The balance cannot go below zero, because the days are already reserved as *pending* when a request is submitted.

**An employee submits two overlapping requests at the same time.**

Submitting runs in a serializable transaction. The overlap check, the balance check and the insert cannot be interleaved, so only one request is accepted.

The request, the balance and the audit entry are always saved together or not at all.

## Decisions

- **Delete means deactivate.** The task first asks to remove employees from the database and later asks to keep their history. The later rule is applied.
- **Weekend is Friday and Saturday.** Change `WeekendDays` in `appsettings.json` if needed.
- **Days are working days.** The task's example "Sep 10-14, 5 days" counts every day. With Rule 4 applied it is 3 days in 2026.
- **Administrators can also approve and reject.** Otherwise nobody could decide on the leave of a manager without a manager. Nobody can decide on their own request.
- **Deactivating an employee cancels their pending requests.** A manager with active team members must hand over the team first.
- **A request must stay within one year**, because balances are yearly. It can be for this year or the next.
- **Changing the days of a leave type** also updates balances from the current year onwards.

## Before production

- Set the environment variable `Jwt__Key` to a secret of at least 32 characters. The API does not start without it.
- Demo data is only created in development. Create the first administrator in your own setup script.
- The tables are created with `EnsureCreated`, which keeps the project simple but cannot update an existing database. Switch to EF Core migrations before the first release.
- To use SQL Server, replace the Sqlite package with `Microsoft.EntityFrameworkCore.SqlServer`, and `UseSqlite` with `UseSqlServer` in `Infrastructure/DependencyInjection.cs`.
