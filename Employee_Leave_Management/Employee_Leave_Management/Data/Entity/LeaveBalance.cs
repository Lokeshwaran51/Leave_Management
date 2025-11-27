using System.ComponentModel.DataAnnotations;

namespace Employee_Leave_Management.Data.Entity
{
    public class LeaveBalance
    {
        [Key]
        public int LeaveBalanceId { get; set; }
        public int EmployeeId { get; set; }
        public User Employee { get; set; }

        public int LeaveTypeId { get; set; }
        public LeaveTypes LeaveType { get; set; }

        public int Year { get; set; }

        public decimal EntitlementDays { get; set; }

        public decimal UsedDays { get; set; }
    }
}
