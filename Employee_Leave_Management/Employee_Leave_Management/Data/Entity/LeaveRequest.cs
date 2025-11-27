using System.ComponentModel.DataAnnotations;

namespace Employee_Leave_Management.Data.Entity
{
    public class LeaveRequest
    {
        [Key]
        public int LeaveRequestId { get; set; }

        public int EmployeeId { get; set; }
        public User? Employee { get; set; }

        public int LeaveTypeId { get; set; }
        public LeaveTypes? LeaveType { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public int Days { get; set; }

        public string Reason { get; set; }

        public string? Status { get; set; } 

        public int? ManagerId { get; set; }
        public User? Manager { get; set; }

        public string? ManagerComment { get; set; }

        public DateTime SubmittedOn { get; set; }

        public DateTime LastModifiedOn { get; set; }
    }
}
