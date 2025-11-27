using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee_Leave_Management.Data.Entity
{
    public class AuditLog
    {
        [Key]
        public int AuditId { get; set; }  

        public string Entity { get; set; }

        public int EntityId { get; set; }

        public string Action { get; set; } 
      
        [ForeignKey("User")]
        public int PerformedBy { get; set; }

        public User User { get; set; }

        public DateTime PerformedOn { get; set; }

        public string Details { get; set; }
    }
}
