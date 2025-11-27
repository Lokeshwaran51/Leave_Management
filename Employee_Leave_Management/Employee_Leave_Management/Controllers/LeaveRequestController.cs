using Employee_Leave_Management.Data.Context;
using Employee_Leave_Management.Data.Entity;
using Employee_Leave_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
namespace Employee_Leave_Management.Controllers
    {
        public class LeaveRequestController : Controller
        {
            private readonly UserDbContext _context;

            public LeaveRequestController(UserDbContext context)
            {
                _context = context;
            }

        public async Task<IActionResult> CreateLeaveRequest(int? UserId)
        {
            LeaveRequest model = new LeaveRequest();
           // int currentUserId = GetCurrentUserId();
           string FullName= HttpContext.Session.GetString("FullName");
            string userIdStr = HttpContext.Session.GetString("UserId");
            int currentUserId = int.Parse(userIdStr);
            var currentUser = await _context.Users.FindAsync(currentUserId);
            string userRole = HttpContext.Session.GetString("Role") ?? "Employee";
            bool isManager = userRole.Equals("Manager", StringComparison.OrdinalIgnoreCase);
            ViewBag.IsManager = isManager;
            var leaveTypes = await _context.LeaveTypes.ToListAsync();
            ViewBag.LeaveTypes = leaveTypes;

            if (isManager)
            {
                var employees = await _context.Users
                    .Where(u => u.IsActive)
                    .ToListAsync();
                ViewBag.Employees = employees ?? new List<User>();
            }

            if (UserId.HasValue)
            {
                model = await _context.LeaveRequests.FindAsync(UserId.Value);
                if (model == null) return NotFound();
                if (model.Status != "Pending") return BadRequest("Only pending requests can be edited.");
            }

            ViewBag.Employees = ViewBag.IsManager
                ? await _context.Users.ToListAsync()
                : new List<User> { await _context.Users.FindAsync(GetCurrentUserId()) };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateLeaveRequest(LeaveRequest model)
        {
            // Get current user ID & role from session
            string userIdStr = HttpContext.Session.GetString("UserId");
            int currentUserId = int.TryParse(userIdStr, out var id) ? id : 0;
            string userRole = HttpContext.Session.GetString("Role") ?? "Employee";
            bool isManager = userRole.Equals("Manager", StringComparison.OrdinalIgnoreCase);
            ViewBag.IsManager = isManager;

            // Prepare employee list for dropdown
            ViewBag.Employees = isManager
                ? await _context.Users.ToListAsync()
                : new List<User> { await _context.Users.FindAsync(currentUserId) };

            var leaveTypes = await _context.LeaveTypes.ToListAsync();
            ViewBag.LeaveTypes = leaveTypes;

            // Validation
            if (!isManager && model.FromDate < DateTime.Today)
                ModelState.AddModelError("FromDate", "From Date cannot be in the past.");
            if (model.ToDate < model.FromDate)
                ModelState.AddModelError("ToDate", "To Date must be after From Date.");
            if (string.IsNullOrWhiteSpace(model.Reason) || model.Reason.Length < 10)
                ModelState.AddModelError("Reason", "Reason must be at least 10 characters.");

            var calculatedDays = (model.ToDate - model.FromDate).Days + 1;
            if (model.Days != calculatedDays && string.IsNullOrWhiteSpace(model.ManagerComment))
                ModelState.AddModelError("Days", "Days do not match date range; please provide explanation in Comments.");

            var employeeId = isManager ? model.EmployeeId : currentUserId;
            model.EmployeeId = employeeId;

            var overlap = await _context.LeaveRequests
                .Where(l => l.EmployeeId == employeeId &&
                           (l.Status == "Approved" || l.Status == "Pending") &&
                           l.LeaveRequestId != model.LeaveRequestId &&
                           l.FromDate.Date <= model.ToDate.Date &&
                           l.ToDate.Date >= model.FromDate.Date)
                .ToListAsync();

            if (overlap.Any())
                ModelState.AddModelError("", $"Overlaps with approved leave(s): {string.Join(", ", overlap.Select(l => l.LeaveRequestId))}");

            if (!ModelState.IsValid) return View(model);

            if (model.LeaveRequestId == 0)
            {
                model.Status = "Pending";
                model.SubmittedOn = DateTime.Now;
                model.ManagerComment = model.ManagerComment ?? "";
                _context.LeaveRequests.Add(model);
            }
            else
            {
                var existing = await _context.LeaveRequests.FindAsync(model.LeaveRequestId);
                existing.LeaveTypeId = model.LeaveTypeId;
                existing.FromDate = model.FromDate;
                existing.ToDate = model.ToDate;
                existing.Days = model.Days;
                existing.Reason = model.Reason;
                existing.ManagerComment = model.ManagerComment ?? "";
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Leave request submitted successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditLeaveRequest(int id)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            if (leaveRequest == null)
                return NotFound();

            string userIdStr = HttpContext.Session.GetString("UserId");
            int currentUserId = int.TryParse(userIdStr, out var idVal) ? idVal : 0;
            string userRole = HttpContext.Session.GetString("Role") ?? "Employee";
            bool isManager = userRole.Equals("Manager", StringComparison.OrdinalIgnoreCase);
            ViewBag.IsManager = isManager;

            ViewBag.Employees = isManager
                ? await _context.Users.ToListAsync()
                : new List<User> { await _context.Users.FindAsync(currentUserId) };

            ViewBag.LeaveTypes = await _context.LeaveTypes.ToListAsync();

            return View("CreateLeaveRequest", leaveRequest); 
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WithdrawLeave(int id)
        {
            string userIdStr = HttpContext.Session.GetString("UserId");
            int currentUserId = int.TryParse(userIdStr, out var uid) ? uid : 0;

            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            if (leaveRequest == null)
                return NotFound();

            string userRole = HttpContext.Session.GetString("Role") ?? "Employee";
            bool isManager = userRole.Equals("Manager", StringComparison.OrdinalIgnoreCase);

            if (!isManager && leaveRequest.EmployeeId != currentUserId)
                return Forbid(); 
            if (leaveRequest.Status == "Withdrawn")
            {
                TempData["ErrorMessage"] = "Leave request is already withdrawn.";
                return RedirectToAction("Index");
            }

            leaveRequest.Status = "Withdrawn";
            leaveRequest.ManagerComment = leaveRequest.ManagerComment ?? "";
            leaveRequest.SubmittedOn = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Leave request withdrawn successfully!";
            return RedirectToAction("Index");
        }



        public IActionResult Index(
                int page = 1,
                int pageSize = 10,
                string status = "All",
                string employeeName = "",
                DateTime? fromDate = null,
                DateTime? toDate = null,
                string sortBy = "SubmittedOn",
                string sortOrder = "desc")
            {
                var query = _context.LeaveRequests
                                    .Include(x => x.Employee)
                                    .Include(x => x.LeaveType)
                                    .AsQueryable();

                
                if (status != "All")
                    query = query.Where(x => x.Status == status);

                if (!string.IsNullOrEmpty(employeeName))
                    query = query.Where(x => x.Employee.FullName.Contains(employeeName));

                if (fromDate.HasValue)
                    query = query.Where(x => x.FromDate >= fromDate);

                if (toDate.HasValue)
                    query = query.Where(x => x.ToDate <= toDate);


               
                switch (sortBy)
                {
                    case "FromDate":
                        query = (sortOrder == "asc") ? query.OrderBy(x => x.FromDate) : query.OrderByDescending(x => x.FromDate);
                        break;
                    case "SubmittedOn":
                    default:
                        query = (sortOrder == "asc") ? query.OrderBy(x => x.SubmittedOn) : query.OrderByDescending(x => x.SubmittedOn);
                        break;
                }

                // TOTAL
                int totalRecords = query.Count();

                // PAGINATION
                var list = query.Skip((page - 1) * pageSize)
                                .Take(pageSize)
                                .ToList();

                var vm = new LeaveRequestViewModel
                {
                    Requests = list,
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    Status = status,
                    EmployeeName = employeeName,
                    FromDate = fromDate,
                    ToDate = toDate,
                    SortBy = sortBy,
                    SortOrder = sortOrder
                };

                return View(vm);
            }

        private int GetCurrentUserId()
        {
            var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            var userIdStr = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("Role");
            var userName = HttpContext.Session.GetString("FullName");
           
            return claim != null ? int.Parse(claim.Value) : 0;
        }

    }
}
