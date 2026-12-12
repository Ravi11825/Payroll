using Payroll.Model.Common;
using Payroll.Model.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.BAL.IServices
{
    public interface IPayrollService
    {
        Task<ResponseModel> RunPayrollAsync(PayrollRequestDTO request);
        Task<ResponseModel> GetPayrollByMonthAsync(int month, int year);
        Task<ResponseModel> GetPayslipAsync(int runId, int employeeId);
    }
}
