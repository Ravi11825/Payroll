using Payroll.Model.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.DAL.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<EmployeeDTO>> GetAllEmployeesAsync();
    }
}
