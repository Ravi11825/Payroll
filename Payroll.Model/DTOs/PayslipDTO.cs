using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Model.DTOs
{
    public class PayslipDTO
    {
        public int PayrollRunId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BasicSalary { get; set; }
        public int WorkingDays { get; set; }
        public int DaysPresent { get; set; }
        public decimal GrossPay { get; set; }
        public decimal PFDeduction { get; set; }
        public decimal ProfessionalTax { get; set; }
        public decimal NetPay { get; set; }
        public DateTime PayrollDate { get; set; }
    }

}
