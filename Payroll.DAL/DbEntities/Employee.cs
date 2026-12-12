using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.DAL.DbEntities
{

    public class Employee : BaseEntity
    {
        public string Name { get; set; }
        public int DepartmentId { get; set; }
        public decimal BasicSalary { get; set; }
    }

}
