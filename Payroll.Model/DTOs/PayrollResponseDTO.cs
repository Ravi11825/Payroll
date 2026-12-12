using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Model.DTOs
{
    public class PayrollResponseDTO
    {
        public int PayrollRunId { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public DateTime RunDate { get; set; }

        public bool IsFinalized { get; set; }

        public int TotalEmployees { get; set; }

        public decimal TotalNetPay { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
