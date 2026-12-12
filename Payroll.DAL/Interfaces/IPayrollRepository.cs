using Payroll.Model.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.DAL.Interfaces
{
    public interface IPayrollRepository
    {
        Task<PayrollResponseDTO> RunPayrollAsync(int month, int year);
        Task<IEnumerable<PayrollDetailDTO>> GetPayrollByMonthAsync(int month, int year);

        Task<PayslipDTO?> GetPayslipAsync(int runId, int employeeId);
    }
}
