using Employee_Leave_Management.Data.Entity;

namespace Employee_Leave_Management.Models
{
    public class LeaveRequestViewModel
    {
        public List<LeaveRequest> Requests { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Status { get; set; }
        public string EmployeeName { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }

        // Sorting
        public string SortBy { get; set; }
        public string SortOrder { get; set; }
    }
}
