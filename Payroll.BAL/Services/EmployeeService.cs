
using Payroll.BAL.IServices;
using Payroll.DAL.Interfaces;
using Payroll.Model.Common;
using Payroll.Model.DTOs;
using System.Net;

namespace Payroll.BAL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<ResponseModel> GetAllEmployeesAsync()
        {
            var response = new ResponseModel();

            try
            {
                var employees = await _employeeRepository.GetAllEmployeesAsync();

                response.StatusCode = HttpStatusCode.OK;
                response.Message = "Employees fetched successfully.";
                response.Data = employees;
                response.DataLength = employees.Count();
                response.TotalRecords = employees.Count();
                response.Error = false;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = "Something went wrong.";
                response.Error = true;
                response.ErrorDetail = ex.Message;
            }

            return response;
        }
    }
}
