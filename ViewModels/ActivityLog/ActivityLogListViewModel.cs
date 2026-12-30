using BloodBankManagementSystem.Models;
namespace BloodBankManagementSystem.ViewModels.ActivityLog
{
    public class ActivityLogListViewModel
    {
        public List<ActivityLogItemViewModel> Activities { get; set; } = new();

        public string SearchTerm { get; set; } = string.Empty;

        public string SelectedModule { get; set; } = string.Empty;

        public string SelectedAction { get; set; } = string.Empty;

        public string SelectedStatus { get; set; } = string.Empty;

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public int TotalActivities { get; set; }
        public int CurrentPage { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public int TotalPages { get; set; }
        public List<string> AvailableModules { get; internal set; }
    }

    public class ActivityLogItemViewModel
    {
        public int ActivityLogId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Module { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public string? IpAddress { get; set; }

        public bool IsSuccessful { get; set; }
    }
}
