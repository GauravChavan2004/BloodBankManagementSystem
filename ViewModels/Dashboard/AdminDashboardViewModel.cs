namespace BloodBankManagementSystem.ViewModels.Dashboard
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int TotalDonors { get; set; }
        public int TotalBloodBankAdmins { get; set; }

        public int InactiveUsers { get; set; }

        public List<string> RoleLabels { get; set; } = new();
        public List<int> RoleCounts { get; set; } = new();

        public List<string> UserStatusLabels { get; set; } = new();
        public List<int> UserStatusCounts { get; set; } = new();

        public int TotalBloodUnits { get; set; }
        public int TotalBloodRequests { get; set; }
        public int TotalHospitals { get; set; }
    }
}