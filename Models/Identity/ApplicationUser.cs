using Microsoft.AspNetCore.Identity;

namespace BloodBankManagementSystem.Models.Identity
{
    public class ApplicationUser:IdentityUser
    {
        public String FullName { get; set; }= string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
