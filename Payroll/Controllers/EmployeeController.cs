using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Payroll.BAL.IServices;
using Payroll.Model.Common;

namespace Payroll.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet("GetAllEmployees")]
        public async Task<ResponseModel> GetAllEmployees()
        {
            ResponseModel response = await _employeeService.GetAllEmployeesAsync();

            return response;
        }
    }
}
