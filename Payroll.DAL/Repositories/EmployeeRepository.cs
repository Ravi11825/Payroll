using Payroll.DAL.Interfaces;
using Payroll.Model.DTOs;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Payroll.DAL.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IConfiguration _configuration;

        public EmployeeRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IEnumerable<EmployeeDTO>> GetAllEmployeesAsync()
        {
            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            string query = @"
                SELECT
                    e.EmployeeId,
                    e.Name,
                    e.DepartmentId,
                    d.DepartmentName,
                    e.BasicSalary
                FROM Employees e
                INNER JOIN Departments d
                    ON e.DepartmentId = d.DepartmentId
                WHERE e.IsActive = 1
                ORDER BY e.EmployeeId;";

            var employees = await connection.QueryAsync<EmployeeDTO>(query);

            return employees;
        }
    }
}
