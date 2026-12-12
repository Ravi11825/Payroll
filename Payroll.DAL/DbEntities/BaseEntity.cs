using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Payroll.DAL.DbEntities
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public int? CreatedBy { get; set; }
        public string? CreatedSource { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;

        public int? UpdatedBy { get; set; }
        public string? UpdatedSource { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
