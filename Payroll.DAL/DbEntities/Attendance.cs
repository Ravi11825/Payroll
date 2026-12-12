using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.DAL.DbEntities
{
    public class Attendance : BaseEntity
    {
        public int EmployeeId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int WorkingDays { get; set; }
        public int DaysPresent { get; set; }
    }

}
