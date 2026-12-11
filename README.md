# Employee Payroll Management System

A backend Employee Payroll Management System built using ASP.NET Core Web API, .NET 10, PostgreSQL, Dapper, and stored procedures.

## 1. Technology Stack

- **Backend:** ASP.NET Core Web API (.NET 10)
- **Database:** PostgreSQL
- **Data Access:** Dapper and Npgsql
- **API Documentation:** Swagger / OpenAPI
- **PDF Generation:** QuestPDF
- **Unit Testing:** xUnit
- **Architecture:** Controller → Service → Repository → Database

## 2. Project Structure

```text
EmployeePayrollManagement
├── Database
│   ├── 01_CreateTables.sql
│   ├── 02_ConstraintsAndIndexes.sql
│   ├── 03_StoredProcedures.sql
│   └── 04_SeedData.sql
├── Payroll.Api
│   ├── Controllers
│   ├── Data
│   ├── Exceptions
│   ├── Helpers
│   ├── Models
│   ├── Repositories
│   ├── Services
│   ├── Program.cs
│   └── appsettings.json
├── Payroll.Api.Tests
│   └── PayrollCalculatorTests.cs
└── EmployeePayrollManagement.sln
```

## 3. Prerequisites

Install the following:

- .NET 10 SDK
- PostgreSQL
- Visual Studio 2026 or compatible IDE
- pgAdmin (optional)

## 4. Database Setup

1. Create a PostgreSQL database for the application.
2. Open the database using pgAdmin.
3. Execute the SQL scripts in the following order:

   - `01_CreateTables.sql`
   - `02_ConstraintsAndIndexes.sql`
   - `03_StoredProcedures.sql`
   - `04_SeedData.sql`

The scripts create the required tables, constraints, indexes, triggers, payroll stored procedure, and sample records.

## 5. Configure Database Connection

Configure the `DefaultConnection` connection string using .NET User Secrets.

From the solution directory, run:

```powershell
dotnet user-secrets init --project Payroll.Api
```

Then configure your PostgreSQL connection string:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=YOUR_DATABASE;Username=YOUR_USERNAME;Password=YOUR_PASSWORD" --project Payroll.Api
```

Replace the placeholders with your PostgreSQL database details.

Do not commit database passwords or other secrets to source control.

## 6. Run the Application

From the solution directory:

```powershell
dotnet restore
dotnet build
dotnet run --project Payroll.Api
```

Open Swagger using the HTTPS URL displayed in the application output.

## 7. API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/employees` | Retrieve employees |
| POST | `/api/payroll/run` | Run monthly payroll |
| GET | `/api/payroll/{month}/{year}` | Retrieve payroll with pagination |
| GET | `/api/payroll/{runId}/slip/{employeeId}` | Retrieve employee payslip |
| GET | `/api/payroll/{runId}/slip/{employeeId}/pdf` | Download PDF payslip |

### Run Payroll

Request:

```json
{
  "month": 1,
  "year": 2027
}
```

### Retrieve Payroll with Pagination

Example:

```http
GET /api/payroll/1/2027?pageNumber=1&pageSize=2
```

The response includes:

- PageNumber
- PageSize
- TotalRecords
- TotalPages
- Data

### Download Payslip PDF

Example:

```http
GET /api/payroll/2/slip/1/pdf
```

Returns a downloadable PDF payslip.

## 8. Payroll Calculation

The application follows these payroll rules:

**Gross Pay**

`(Basic Salary / Total Working Days) * Days Present`

**Provident Fund (PF)**

`12% of Basic Salary`

**Professional Tax**

`₹200 per month`

**Net Pay**

`Gross Pay - PF Deduction - Professional Tax`

All monetary calculations use decimal precision and are rounded to two decimal places in the database calculation.

## 9. Business Rules

- Payroll is generated for a specified month and year.
- Only eligible active employees are included.
- Employee attendance must exist for the payroll period.
- Duplicate payroll runs for the same month and year are prevented.
- Finalized payroll records cannot be modified or deleted.
- Database triggers enforce payroll immutability.
- Payroll processing is protected against concurrent duplicate runs for the same period.

## 10. Error Handling

Global exception middleware handles application and database errors.

Examples:

- `400 Bad Request` — Invalid input.
- `404 Not Found` — Payroll or payslip not found.
- `409 Conflict` — Duplicate payroll.
- `422 Unprocessable Entity` — Payroll validation failure.
- `500 Internal Server Error` — Unexpected server error.

Error responses include a trace ID for troubleshooting.

## 11. Unit Testing

The solution includes an xUnit test project.

Run tests using:

```powershell
dotnet test
```

Current tests cover:

- Normal Net Pay calculation.
- Negative Net Pay calculation when deductions exceed gross pay.

These are unit tests of the C# calculation helper. They do not execute the PostgreSQL stored procedure.

## 12. Technical Implementation Notes

The original assessment specifies SQL Server and .NET 6+. This implementation uses PostgreSQL and .NET 10 instead.

Key implementation choices:

- Dapper is used for database access.
- PostgreSQL stored procedures handle payroll processing.
- Npgsql provides PostgreSQL connectivity.
- Database triggers enforce finalized payroll immutability.
- QuestPDF generates downloadable employee payslips.
- xUnit is used for unit testing.

## 13. Future Improvements

- Database integration tests for stored procedures.
- Authentication and role-based authorization.
- Employee management APIs.
- Automated CI/CD pipeline.
- Additional payroll reports and exports.

---

**Project:** Employee Payroll Management System  
**Framework:** .NET 10  
**Database:** PostgreSQL