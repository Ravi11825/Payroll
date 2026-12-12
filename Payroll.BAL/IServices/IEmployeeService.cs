using Payroll.Model.Common;
using Payroll.Model.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.BAL.IServices
{
    public interface IEmployeeService
    {
        Task<ResponseModel> GetAllEmployeesAsync();
    }
}
