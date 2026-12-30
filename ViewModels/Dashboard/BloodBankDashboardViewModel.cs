namespace BloodBankManagementSystem.ViewModels.Dashboard
{
    public class BloodBankDashboardViewModel
    {
        public string BloodBankName { get; set; } = "My Blood Bank";

        public int TotalBloodUnits { get; set; }

        public int TotalDonors { get; set; }

        public int TotalBloodRequests { get; set; }

        public int PendingRequests { get; set; }

        public int TotalStaff { get; set; }
    }
}