
using System.Security.Claims;
using BloodBankManagementSystem.Data;
using BloodBankManagementSystem.Models;
using BloodBankManagementSystem.Services.Interfaces;

namespace BloodBankManagementSystem.Services.Implementations
{
    public class ActivityLogService : IActivityLogService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ActivityLogService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogAsync(
            string action,
            string description,
            string module,
            string? entityName = null,
            string? entityId = null,
            bool isSuccessful = true)
        {
            var httpContext = _httpContextAccessor.HttpContext;

            var user = httpContext?.User;

            var userId = user?.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var userName = user?.Identity?.Name ?? "Anonymous";

            var ipAddress = httpContext?
                .Connection.RemoteIpAddress?
                .MapToIPv4()
                .ToString();

            var activity = new ActivityLog
            {
                UserId = userId,
                UserName = userName,
                Action = action,
                Description = description,
                Module = module,
                EntityName = entityName,
                EntityId = entityId,
                IpAddress = ipAddress,
                CreatedAt = DateTime.UtcNow,
                IsSuccessful = isSuccessful
            };

            _context.ActivityLogs.Add(activity);

            await _context.SaveChangesAsync();
        }
    }
}
