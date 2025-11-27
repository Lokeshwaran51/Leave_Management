using System.ComponentModel.DataAnnotations;

namespace Employee_Leave_Management.Data.Entity
{
    public class LeaveTypes
    {
        [Key]
        public int LeaveTypeId { get; set; }

        public string Name { get; set; }  

        public int DefaultEntitlementDaysPerYear { get; set; }
    }
}
