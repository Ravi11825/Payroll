# Employee Payroll Run Module

Monthly payroll run for employees: pick a month and year, run payroll, and read the saved result.
ASP.NET Core Web API (.NET 10), Dapper, SQL Server.

## 1. How to set up and run locally

1. Install the .NET 10 SDK and SQL Server (Express, LocalDB or full).
2. Set up the database (see section 2).
3. Open a terminal and go to the API folder:
   ```
   cd Payroll/Payroll
   ```
4. Start the API:
   ```
   dotnet run --launch-profile http
   ```
5. Open http://localhost:5056/swagger and test the endpoints from there:
   - `GET  /api/Employee/GetAllEmployees`
   - `POST /api/Payroll/RunPayroll` with body `{ "month": 12, "year": 2026 }`
   - `GET  /api/Payroll/GetPayrollByMonth/{month}/{year}`
   - `GET  /api/Payroll/GetPayslip/{runId}/slip/{employeeId}`

## 2. Database setup

### Connection string

Set it in `Payroll/Payroll/appsettings.json`:

```
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=PayrollDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Change `Server=` to your own instance. It uses Windows authentication, so there is no password in the code. For a SQL login, set the environment variable `ConnectionStrings__DefaultConnection` instead of editing the file.

### Scripts

In SSMS open a new query window and run the three scripts below **in this order**, on a fresh server. They are meant to run once. To start again, drop the `PayrollDb` database and run them again.

#### Script 1: schema (database, tables, triggers)

```sql
IF DB_ID('PayrollDb') IS NULL CREATE DATABASE PayrollDb;
GO
USE PayrollDb;
GO

CREATE TABLE Departments (
    DepartmentId   INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Employees (
    EmployeeId   INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(150) NOT NULL,
    DepartmentId INT NOT NULL REFERENCES Departments(DepartmentId),
    BasicSalary  DECIMAL(18,2) NOT NULL CHECK (BasicSalary >= 0),
    IsActive     BIT NOT NULL DEFAULT 1
);
CREATE INDEX IX_Employees_DepartmentId ON Employees(DepartmentId);

CREATE TABLE Attendance (
    AttendanceId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId   INT NOT NULL REFERENCES Employees(EmployeeId),
    [Month]      INT NOT NULL CHECK ([Month] BETWEEN 1 AND 12),
    [Year]       INT NOT NULL CHECK ([Year] BETWEEN 2000 AND 2100),
    WorkingDays  INT NOT NULL CHECK (WorkingDays > 0),
    DaysPresent  INT NOT NULL,
    CONSTRAINT CK_Attendance_Days CHECK (DaysPresent >= 0 AND DaysPresent <= WorkingDays),
    CONSTRAINT UQ_Attendance UNIQUE (EmployeeId, [Year], [Month])
);
CREATE INDEX IX_Attendance_Year_Month ON Attendance([Year], [Month]);

CREATE TABLE PayrollRuns (
    PayrollRunId INT IDENTITY(1,1) PRIMARY KEY,
    [Month]      INT NOT NULL,
    [Year]       INT NOT NULL,
    RunDate      DATETIME NOT NULL DEFAULT GETDATE(),
    IsFinalized  BIT NOT NULL DEFAULT 1,
    CONSTRAINT UQ_PayrollRuns UNIQUE ([Year], [Month])      -- one run per month
);

CREATE TABLE PayrollDetails (
    PayrollDetailId INT IDENTITY(1,1) PRIMARY KEY,
    PayrollRunId    INT NOT NULL REFERENCES PayrollRuns(PayrollRunId),
    EmployeeId      INT NOT NULL REFERENCES Employees(EmployeeId),
    EmployeeName    NVARCHAR(150) NOT NULL,                 -- copy, so old payslips never change
    BasicSalary     DECIMAL(18,2) NOT NULL,
    WorkingDays     INT NOT NULL,
    DaysPresent     INT NOT NULL,
    GrossPay        DECIMAL(18,2) NOT NULL,
    PFDeduction     DECIMAL(18,2) NOT NULL,
    ProfessionalTax DECIMAL(18,2) NOT NULL,
    NetPay          DECIMAL(18,2) NOT NULL,
    CONSTRAINT UQ_PayrollDetails UNIQUE (PayrollRunId, EmployeeId)
);
GO

-- Immutability: a finalised payroll run cannot be edited or deleted
CREATE TRIGGER trg_PayrollRuns_Locked ON PayrollRuns
INSTEAD OF UPDATE, DELETE
AS
    THROW 50010, 'A finalised payroll run cannot be edited or deleted.', 1;
GO
CREATE TRIGGER trg_PayrollDetails_Locked ON PayrollDetails
INSTEAD OF UPDATE, DELETE
AS
    THROW 50010, 'A finalised payroll run cannot be edited or deleted.', 1;
GO
```

#### Script 2: seed data (2 departments, 7 employees, attendance for the current month)

```sql
USE PayrollDb;
GO

INSERT INTO Departments (DepartmentName) VALUES ('Engineering'), ('Human Resources');

INSERT INTO Employees (Name, DepartmentId, BasicSalary) VALUES
('Ravi Sharma',  1, 30000),   -- 1  example from the brief
('Anita Verma',  1, 45000),   -- 2
('Karan Mehta',  1, 52000),   -- 3
('Sneha Iyer',   2, 28000),   -- 4
('Mohit Gupta',  2, 35500),   -- 5
('Priya Nair',   1, 40000),   -- 6  edge case: 0 days present
('Deepak Rawat', 2, 32000);   -- 7  edge case: no attendance row (skipped)

DECLARE @Month INT = MONTH(GETDATE());
DECLARE @Year  INT = YEAR(GETDATE());

INSERT INTO Attendance (EmployeeId, [Month], [Year], WorkingDays, DaysPresent) VALUES
(1, @Month, @Year, 26, 24),
(2, @Month, @Year, 26, 26),
(3, @Month, @Year, 26, 22),
(4, @Month, @Year, 26, 25),
(5, @Month, @Year, 26, 20),
(6, @Month, @Year, 26, 0);
GO
```

#### Script 3: stored procedures (including `usp_RunPayroll`)

```sql
USE PayrollDb;
GO

CREATE PROCEDURE usp_GetEmployees
AS
BEGIN
    SELECT e.EmployeeId, e.Name, e.DepartmentId, d.DepartmentName, e.BasicSalary
    FROM Employees e
    JOIN Departments d ON d.DepartmentId = e.DepartmentId
    ORDER BY e.EmployeeId;
END
GO

-- run summary for a month (no row = payroll not run yet)
CREATE PROCEDURE usp_GetPayrollRun @Month INT, @Year INT
AS
BEGIN
    SELECT r.PayrollRunId, r.[Month], r.[Year], r.RunDate, r.IsFinalized,
           COUNT(d.PayrollDetailId) AS TotalEmployees,
           SUM(d.NetPay)            AS TotalNetPay
    FROM PayrollRuns r
    JOIN PayrollDetails d ON d.PayrollRunId = r.PayrollRunId
    WHERE r.[Month] = @Month AND r.[Year] = @Year
    GROUP BY r.PayrollRunId, r.[Month], r.[Year], r.RunDate, r.IsFinalized;
END
GO

CREATE PROCEDURE usp_GetPayrollDetails @PayrollRunId INT
AS
BEGIN
    SELECT EmployeeId, EmployeeName AS Name, BasicSalary, WorkingDays, DaysPresent,
           GrossPay, PFDeduction, ProfessionalTax, NetPay
    FROM PayrollDetails
    WHERE PayrollRunId = @PayrollRunId
    ORDER BY EmployeeId;
END
GO

CREATE PROCEDURE usp_GetPayslip @PayrollRunId INT, @EmployeeId INT
AS
BEGIN
    SELECT d.PayrollRunId, d.EmployeeId, d.EmployeeName, dep.DepartmentName,
           r.[Month], r.[Year], d.BasicSalary, d.WorkingDays, d.DaysPresent,
           d.GrossPay, d.PFDeduction, d.ProfessionalTax, d.NetPay,
           r.RunDate AS PayrollDate
    FROM PayrollDetails d
    JOIN PayrollRuns r    ON r.PayrollRunId = d.PayrollRunId
    JOIN Employees e      ON e.EmployeeId = d.EmployeeId
    JOIN Departments dep  ON dep.DepartmentId = e.DepartmentId
    WHERE d.PayrollRunId = @PayrollRunId AND d.EmployeeId = @EmployeeId;
END
GO

/*
  Gross = Basic * DaysPresent / WorkingDays   (rounded to the rupee)
  PF    = 12% of Basic                        (rounded to the rupee)
  PT    = 200
  Net   = Gross - PF - PT, never below 0
  Employees with no attendance row are skipped. If nobody has attendance,
  nothing is saved and no row is returned.
*/
CREATE PROCEDURE usp_RunPayroll @Month INT, @Year INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF EXISTS (SELECT 1 FROM PayrollRuns WHERE [Month] = @Month AND [Year] = @Year)
        THROW 50001, 'Payroll already exists for this month and year.', 1;

    IF NOT EXISTS (SELECT 1
                   FROM Attendance a
                   JOIN Employees e ON e.EmployeeId = a.EmployeeId
                   WHERE a.[Month] = @Month AND a.[Year] = @Year AND e.IsActive = 1)
        RETURN;

    BEGIN TRANSACTION;

        INSERT INTO PayrollRuns ([Month], [Year]) VALUES (@Month, @Year);
        DECLARE @RunId INT = SCOPE_IDENTITY();

        INSERT INTO PayrollDetails
            (PayrollRunId, EmployeeId, EmployeeName, BasicSalary, WorkingDays, DaysPresent,
             GrossPay, PFDeduction, ProfessionalTax, NetPay)
        SELECT @RunId, e.EmployeeId, e.Name, e.BasicSalary, a.WorkingDays, a.DaysPresent,
               x.Gross, x.PF, 200,
               CASE WHEN x.Gross - x.PF - 200 < 0 THEN 0 ELSE x.Gross - x.PF - 200 END
        FROM Employees e
        JOIN Attendance a ON a.EmployeeId = e.EmployeeId
        CROSS APPLY (SELECT ROUND(e.BasicSalary * a.DaysPresent / a.WorkingDays, 0) AS Gross,
                            ROUND(e.BasicSalary * 0.12, 0)                          AS PF) x
        WHERE a.[Month] = @Month AND a.[Year] = @Year AND e.IsActive = 1;

    COMMIT TRANSACTION;

    EXEC usp_GetPayrollRun @Month, @Year;
END
GO
```

### Quick check

Call `POST /api/Payroll/RunPayroll` for the current month. The seed data should give 6 employees, and Ravi Sharma should be: Gross 27,692, PF 3,600, Professional Tax 200, Net 23,892.

## 3. Assumptions (not covered by the brief)

- **Running payroll finalises it immediately.** The brief does not describe a draft step, so there is none. There are no edit or delete endpoints, and database triggers also block UPDATE and DELETE on the payroll tables.
- **Amounts are rounded to the nearest rupee.** This is what makes the brief's example come out as 27,692 / 3,600 / 200 / 23,892.
- **Net Pay is never below 0.** With 0 days present, Gross is 0 and Gross - PF - Tax would be negative, so Net Pay is set to 0.
- **Missing attendance:** employees with no attendance row for the month are skipped. Employees with a row but 0 days present are processed. If nobody has attendance, nothing is saved and an error is returned.

## 4. What I did not complete, and what I would add next

- **Frontend page.** `wwwroot/index.html` is an empty placeholder. Use Swagger to run and view payroll. Next step: a simple page with a month picker, a Run Payroll button, a loading state, error messages and a results table.
- **HTTP status codes.** The status is inside the `ResponseModel` body and the HTTP code is always 200. Next step: return 201 for a run, 404 when nothing is found.
- **HTTP 409 for a duplicate run.** A second run for the same month is blocked by the stored procedure, but the API returns an error message instead of 409.
- **Endpoint names** follow my controller actions (for example `/api/Payroll/RunPayroll`) and differ from the routes in the brief (for example `/api/payroll/run`). Next step: change the routes to match the brief.
- **Stored procedures.** The API calls only `usp_RunPayroll`. The read queries use inline SQL in the repositories, and the other stored procedures in Script 3 are not used yet. Next step: call them from the repositories.
- **Unit tests** for the net pay calculation, **pagination** on the payroll list, and a **printable payslip** view.