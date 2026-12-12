using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Payroll.DAL.Interfaces;
using Payroll.Model.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Payroll.DAL.Repositories
{
    public class PayrollRepository : IPayrollRepository
    {
        private readonly IConfiguration _configuration;

        public PayrollRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // 1. Run Monthly Payroll
        public async Task<PayrollResponseDTO> RunPayrollAsync(
            int month, int year)
        {
            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            var parameters = new
            {
                Month = month,
                Year = year
            };

            var result = await connection.QuerySingleAsync<PayrollResponseDTO>(
                "usp_RunPayroll",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        // 2. Get Monthly Payroll Details
        public async Task<IEnumerable<PayrollDetailDTO>> GetPayrollByMonthAsync(
            int month, int year)
        {
            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            string query = @"
                SELECT
                    pd.EmployeeId,
                    pd.EmployeeName AS Name,
                    pd.BasicSalary,
                    pd.WorkingDays,
                    pd.DaysPresent,
                    pd.GrossPay,
                    pd.PFDeduction,
                    pd.ProfessionalTax,
                    pd.NetPay
                FROM PayrollDetails pd
                INNER JOIN PayrollRuns pr
                    ON pd.PayrollRunId = pr.PayrollRunId
                WHERE pr.Month = @Month
                  AND pr.Year = @Year
                ORDER BY pd.EmployeeId;";

            var parameters = new
            {
                Month = month,
                Year = year
            };

            var result = await connection.QueryAsync<PayrollDetailDTO>(
                query, parameters);

            return result;
        }

        // 3. Get Employee Payslip
        public async Task<PayslipDTO?> GetPayslipAsync(
            int runId, int employeeId)
        {
            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            string query = @"
                SELECT
                    pr.PayrollRunId,
                    pd.EmployeeId,
                    pd.EmployeeName AS EmployeeName,
                    d.DepartmentName,
                    pr.Month,
                    pr.Year,
                    pd.BasicSalary,
                    pd.WorkingDays,
                    pd.DaysPresent,
                    pd.GrossPay,
                    pd.PFDeduction,
                    pd.ProfessionalTax,
                    pd.NetPay,
                    pr.RunDate AS PayrollDate
                FROM PayrollDetails pd
                INNER JOIN PayrollRuns pr
                    ON pd.PayrollRunId = pr.PayrollRunId
                INNER JOIN Employees e
                    ON pd.EmployeeId = e.EmployeeId
                INNER JOIN Departments d
                    ON e.DepartmentId = d.DepartmentId
                WHERE pd.PayrollRunId = @RunId
                  AND pd.EmployeeId = @EmployeeId;";

            var parameters = new
            {
                RunId = runId,
                EmployeeId = employeeId
            };

            var result = await connection.QueryFirstOrDefaultAsync<PayslipDTO>(
                query, parameters);

            return result;
        }
    }
}
