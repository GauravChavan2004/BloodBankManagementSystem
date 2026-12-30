
using BloodBankManagementSystem.Data;
using BloodBankManagementSystem.ViewModels.ActivityLog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BloodBankManagementSystem.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class ActivityLogController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ActivityLogController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? searchTerm,
            string? selectedModule,
            string? selectedAction,
            string? selectedStatus,
            DateTime? fromDate,
            DateTime? toDate,
            int page = 1)
        {
            var query = _context.ActivityLogs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(a =>
                    a.UserName.Contains(searchTerm) ||
                    a.Description.Contains(searchTerm) ||
                    a.Action.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(selectedModule))
                query = query.Where(a => a.Module == selectedModule);

            if (!string.IsNullOrWhiteSpace(selectedAction))
                query = query.Where(a => a.Action == selectedAction);

            if (selectedStatus == "Success")
                query = query.Where(a => a.IsSuccessful);

            if (selectedStatus == "Failed")
                query = query.Where(a => !a.IsSuccessful);

            var istOffset = TimeSpan.FromHours(5.5);

            if (fromDate.HasValue)
            {
                var startIst = DateTime.SpecifyKind(
                    fromDate.Value.Date,
                    DateTimeKind.Unspecified);

                var startUtc = startIst.Subtract(istOffset);

                query = query.Where(a => a.CreatedAt >= startUtc);
            }

            if (toDate.HasValue)
            {
                var endIst = DateTime.SpecifyKind(
                    toDate.Value.Date.AddDays(1),
                    DateTimeKind.Unspecified);

                var endUtc = endIst.Subtract(istOffset);

                query = query.Where(a => a.CreatedAt < endUtc);
            }

            const int pageSize = 10;

            var totalActivities = await query.CountAsync();

            var totalPages = (int)Math.Ceiling(
                totalActivities / (double)pageSize
            );

            page = Math.Max(1, page);

            if (totalPages > 0)
                page = Math.Min(page, totalPages);
            else
                page = 1;

            var activities = await query
                .OrderByDescending(a => a.CreatedAt)
                .ThenByDescending(a => a.ActivityLogId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new ActivityLogItemViewModel
                {
                    ActivityLogId = a.ActivityLogId,
                    UserName = a.UserName,
                    Action = a.Action,
                    Description = a.Description,
                    Module = a.Module ?? "",
                    CreatedAt = a.CreatedAt,
                    IpAddress = a.IpAddress,
                    IsSuccessful = a.IsSuccessful
                })
                .ToListAsync();
            var availableModules = await _context.ActivityLogs
            .Where(a => a.Module != null && a.Module != "")
            .Select(a => a.Module!)
            .Distinct()
            .OrderBy(m => m)
            .ToListAsync();
            var model = new ActivityLogListViewModel
            {
                SearchTerm = searchTerm ?? "",
                SelectedModule = selectedModule ?? "",
                SelectedAction = selectedAction ?? "",
                SelectedStatus = selectedStatus ?? "",
                FromDate = fromDate,
                ToDate = toDate,

                TotalActivities = totalActivities,
                CurrentPage = page,
                PageSize = pageSize,
                TotalPages = totalPages,
                AvailableModules = availableModules,
                Activities = activities
            };

            return View(model);
        }

        //Export Activity Logs to CSV

        [HttpGet]
        public async Task<IActionResult> Export(
            string? searchTerm,
            string? selectedModule,
            string? selectedAction,
            string? selectedStatus,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var query = _context.ActivityLogs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(a =>
                    a.UserName.Contains(searchTerm) ||
                    a.Description.Contains(searchTerm) ||
                    a.Action.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(selectedModule))
                query = query.Where(a => a.Module == selectedModule);

            if (!string.IsNullOrWhiteSpace(selectedAction))
                query = query.Where(a => a.Action == selectedAction);

            if (selectedStatus == "Success")
                query = query.Where(a => a.IsSuccessful);

            if (selectedStatus == "Failed")
                query = query.Where(a => !a.IsSuccessful);

            if (fromDate.HasValue)
                query = query.Where(a => a.CreatedAt >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(a =>
                    a.CreatedAt < toDate.Value.Date.AddDays(1));

            var activities = await query
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.ActivityLogId)
            .ToListAsync();

            var csv = new System.Text.StringBuilder();

            csv.AppendLine(
                "ID,User,Action,Module,Description,Date (IST),IP Address,Status");

            foreach (var activity in activities)
            {
                var istTime = TimeZoneInfo.ConvertTimeFromUtc(
                    DateTime.SpecifyKind(
                        activity.CreatedAt,
                        DateTimeKind.Utc),
                    TimeZoneInfo.FindSystemTimeZoneById(
                        "India Standard Time"));

                string Escape(string? value)
                {
                    return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
                }

                csv.AppendLine(string.Join(",",
                    activity.ActivityLogId,
                    Escape(activity.UserName),
                    Escape(activity.Action),
                    Escape(activity.Module),
                    Escape(activity.Description),
                    Escape(istTime.ToString("dd MMM yyyy hh:mm tt")),
                    Escape(activity.IpAddress),
                    Escape(activity.IsSuccessful ? "Success" : "Failed")
                ));
            }

            var bytes = System.Text.Encoding.UTF8.GetPreamble()
                .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString()))
                .ToArray();

            return File(
                bytes,
                "text/csv",
                $"ActivityLogs_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv"
            );
        }
     
    }
}
