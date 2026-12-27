# Employee Leave Management System

A full-stack web application for managing employees, departments, leave requests, leave balances, and approval workflows.

The system is designed to simplify employee administration and leave management while providing role-based access control and audit tracking.

## Tech Stack

### Backend
- **ASP.NET Core Web API (.NET 10)**
- **Entity Framework Core**
- **SQLite**
- **JWT Authentication**
- Clean Architecture

### Frontend
- React
- TypeScript

## Architecture

The backend follows Clean Architecture principles, separating business rules, application logic, infrastructure concerns, and API endpoints.

```text
Employee-Leave-Management-System/
│
├── backend/
│   ├── EmployeeLeaveManagement.Domain/
│   ├── EmployeeLeaveManagement.Application/
│   ├── EmployeeLeaveManagement.Infrastructure/
│   └── EmployeeLeaveManagement.Api/
│       ├── Controllers/
│       ├── Errors/
│       ├── Properties/
│       ├── Program.cs
│       ├── appsettings.json
│       └── appsettings.Development.json
│
├── frontend/
│
├── EmployeeLeaveManagement.slnx
└── README.md
```

### Backend Layers

| Layer | Responsibility |
|---|---|
| Domain | Core entities, business rules, and domain abstractions |
| Application | Use cases, application services, and interfaces |
| Infrastructure | Database access, persistence, authentication, and external implementations |
| API | HTTP endpoints, controllers, middleware, and application startup |

## Main Features

The application is intended to support:

- Employee management (create, view, update, and deactivate employees).
- Department management.
- Employee and manager relationships.
- Leave type management.
- Leave request submission and cancellation.
- Manager approval and rejection workflows.
- Leave balance tracking.
- Role-based authorization.
- Dashboard statistics.
- Audit logs and activity tracking.

## User Roles

| Role | Responsibilities |
|---|---|
| Employee | View information and submit or manage personal leave requests |
| Manager | Review and process employee leave requests |
| Administrator | Manage employees, departments, and system configuration |

## Business Rules

- Friday and Saturday are considered weekends.
- Leave balances follow a calendar-year period.
- Every employee belongs to a department.
- Manager assignment is optional.
- Leave requests follow an approval workflow.

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Node.js and npm (for the frontend)
- Git

### 1. Clone the repository

```bash
git clone <repository-url>
cd Employee-Leave-Management-System
```

### 2. Restore backend dependencies

```bash
dotnet restore EmployeeLeaveManagement.slnx
```

### 3. Configure environment variables

Configure the JWT signing key before running the API.

PowerShell example for local development:

```powershell
$env:Jwt__Key = [Convert]::ToBase64String(
    [Security.Cryptography.RandomNumberGenerator]::GetBytes(32)
)
```

Do not commit secrets or production credentials to source control.

### 4. Run the API

```bash
dotnet run --project backend/EmployeeLeaveManagement.Api/EmployeeLeaveManagement.Api.csproj
```

The API will print its local listening URL in the terminal.

### 5. Run the frontend

Frontend setup and run instructions will be added when the React application is implemented.

## Development

The project uses feature branches for development.

Example:

```bash
git switch main
git pull origin main
git switch -c feature/your-feature-name
```

After implementation:

```bash
git add .
git commit -m "Describe your changes"
git push -u origin feature/your-feature-name
```

Changes are merged into `main` through Pull Requests.

## Project Status

The project is under active development.

Current focus:
- Backend architecture and project setup.
- Domain and application layers.
- API configuration and integration.
- Authentication and authorization.
- Frontend implementation.
- Testing and documentation.

## License

This project is currently developed for educational and portfolio purposes.