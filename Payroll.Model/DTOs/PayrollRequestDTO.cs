using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Payroll.Model.DTOs
{
    public class PayrollRequestDTO
    {
        public int Month { get; set; }
        public int Year { get; set; }
    }
}
