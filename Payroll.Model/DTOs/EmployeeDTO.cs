using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Model.DTOs
{
    public class EmployeeDTO
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public decimal BasicSalary { get; set; }
    }
}
