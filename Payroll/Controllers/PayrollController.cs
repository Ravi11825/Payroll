using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Payroll.BAL.IServices;
using Payroll.Model.Common;
using Payroll.Model.DTOs;

namespace Payroll.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService _payrollService;

        public PayrollController(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        [HttpPost("RunPayroll")]
        public async Task<ResponseModel> RunPayroll([FromBody] PayrollRequestDTO request)
        {
            ResponseModel response = await _payrollService.RunPayrollAsync(request);

            return response;
        }

        [HttpGet("GetPayrollByMonth/{month}/{year}")]
        public async Task<ResponseModel> GetPayrollByMonth(int month, int year)
        {
            ResponseModel response = await _payrollService.GetPayrollByMonthAsync(month, year);

            return response;
        }

        [HttpGet("GetPayslip/{runId}/slip/{employeeId}")]
        public async Task<ResponseModel> GetPayslip(int runId, int employeeId)
        {
            ResponseModel response = await _payrollService.GetPayslipAsync(runId, employeeId);

            return response;
        }
    }
}
