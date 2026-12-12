using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.DAL.DbEntities
{
    public class PayrollRun : BaseEntity
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public DateTime RunDate { get; set; }
        public bool IsFinalized { get; set; }
    }

}
