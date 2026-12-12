# Employee Payroll Management System

A full-stack Employee Payroll Management System built using ASP.NET Core Web API, .NET 10, PostgreSQL, Dapper, stored procedures, and HTML, CSS, and JavaScript.

The application supports employee management viewing, monthly payroll processing, payroll history, employee payslips, and downloadable PDF payslips.

## 1. Technology Stack

### Backend

- **Framework:** ASP.NET Core Web API (.NET 10)
- **Database:** PostgreSQL
- **Data Access:** Dapper and Npgsql
- **API Documentation:** Swagger / OpenAPI
- **PDF Generation:** QuestPDF
- **Unit Testing:** xUnit
- **Architecture:** Controller → Service → Repository → Database

### Frontend

- **HTML5:** Application structure
- **CSS3:** Styling and responsive layout
- **JavaScript:** API integration and application functionality
- **HTTP Communication:** Fetch API

## 2. Project Structure

```text
EmployeePayrollManagement
├── Database
│   ├── 01_CreateTables.sql.txt
│   ├── 02_ConstraintsAndIndexes.sql.txt
│   ├── 03_StoredProcedures.sql.txt
│   └── 04_SeedData.sql.txt
│
├── Payroll.Api
│   ├── Controllers
│   ├── Data
│   ├── Exceptions
│   ├── Helpers
│   ├── Models
│   │   ├── DTOs
│   │   └── Entities
│   ├── Repositories
│   │   ├── Implementations
│   │   └── Interfaces
│   ├── Services
│   │   ├── Implementations
│   │   └── Interfaces
│   ├── Program.cs
│   ├── appsettings.example.json
│   └── Payroll.Api.csproj
│
├── Payroll.Api.Tests
│   ├── PayrollCalculatorTests.cs
│   └── Payroll.Api.Tests.csproj
│
├── Payroll.Web
│   ├── assets
│   ├── css
│   │   └── style.css
│   ├── js
│   │   └── app.js
│   └── index.html
│
├── EmployeePayrollManagement.slnx
├── .gitignore
└── README.md
```

## 3. Prerequisites

Install the following:

- .NET 10 SDK
- PostgreSQL
- Visual Studio 2026 or another compatible IDE
- pgAdmin (optional)
- Python 3 (for running the frontend using a local HTTP server)

## 4. Database Setup

1. Install and start PostgreSQL.
2. Create a PostgreSQL database for the application.
3. Open the database using pgAdmin.
4. Execute the SQL scripts in the following order:

   - `01_CreateTables.sql.txt`
   - `02_ConstraintsAndIndexes.sql.txt`
   - `03_StoredProcedures.sql.txt`
   - `04_SeedData.sql.txt`

The scripts create the required tables, relationships, foreign keys, constraints, indexes, triggers, payroll stored procedure, and sample records.

The seed script inserts sample departments, employees, and attendance records for testing payroll processing.

## 5. Configure Database Connection

The application requires a PostgreSQL connection string.

Create your local configuration file by copying:

`Payroll.Api/appsettings.example.json`

to:

`Payroll.Api/appsettings.json`

Update the `DefaultConnection` value with your PostgreSQL database details.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=YOUR_DATABASE;Username=YOUR_USERNAME;Password=YOUR_PASSWORD"
  }
}
```

Alternatively, configure the connection string using .NET User Secrets:

```powershell
dotnet user-secrets init --project Payroll.Api
```

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=YOUR_DATABASE;Username=YOUR_USERNAME;Password=YOUR_PASSWORD" --project Payroll.Api
```

Replace the placeholders with your PostgreSQL database details.

**Important:** Do not commit database passwords or other sensitive credentials to source control.

## 6. Run the Application

The backend API and frontend must run separately.

### Step 1: Start the Backend API

Open PowerShell in the solution directory:

```powershell
dotnet restore
dotnet build
dotnet run --project Payroll.Api
```

The API runs at:

`https://localhost:7078`

Open Swagger to explore and test the API:

`https://localhost:7078/swagger`

If HTTPS certificate warnings appear during local development, trust the .NET development certificate:

```powershell
dotnet dev-certs https --trust
```

### Step 2: Start the Frontend

Open a second PowerShell terminal:

```powershell
cd Payroll.Web
py -m http.server 5500
```

Open the frontend in your browser:

`http://localhost:5500`

Keep both the backend API and frontend HTTP server running while using the application.

### Step 3: Use the Application

The frontend provides the following functionality:

- View the employee list.
- Run monthly payroll by selecting a month and year.
- View payroll execution results.
- View payroll history with pagination.
- Retrieve an employee's payslip.
- Download employee payslips as PDF files.

## 7. API Endpoints

| Method | Endpoint                                       | Description                      |
| ------ | ---------------------------------------------- | -------------------------------- |
| GET    | `/api/employees`                             | Retrieve employees               |
| POST   | `/api/payroll/run`                           | Run monthly payroll              |
| GET    | `/api/payroll/{month}/{year}`                | Retrieve payroll with pagination |
| GET    | `/api/payroll/{runId}/slip/{employeeId}`     | Retrieve employee payslip        |
| GET    | `/api/payroll/{runId}/slip/{employeeId}/pdf` | Download PDF payslip             |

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
- The frontend communicates with the backend using REST API calls.

## 13. Assumptions and Limitations

### Assumptions

- PostgreSQL is available and running before the application starts.
- The database scripts are executed before running the application.
- Attendance records are available for the selected payroll period.
- Payroll is processed once per month and year.

### Limitations

- Authentication and role-based authorization are not implemented.
- Employee creation, update, and deletion APIs are not included.
- Automated database integration tests are not included.
- CI/CD deployment is not configured.

## 14. Future Improvements

- Database integration tests for stored procedures.
- Authentication and role-based authorization.
- Employee management APIs.
- Automated CI/CD pipeline.
- Additional payroll reports and exports.

---

**Project:** Employee Payroll Management System
**Framework:** .NET 10
**Database:** PostgreSQL
**Frontend:** HTML, CSS, JavaScript
**Architecture:** ASP.NET Core Web API with Service and Repository layers
