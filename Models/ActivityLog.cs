
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodBankManagementSystem.Models
{
    public class ActivityLog
    {
        [Key]
        public int ActivityLogId { get; set; }

        public string? UserId { get; set; }

        [StringLength(150)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Action { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Module { get; set; }

        [StringLength(100)]
        public string? EntityName { get; set; }

        public string? EntityId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(50)]
        public string? IpAddress { get; set; }

        public bool IsSuccessful { get; set; } = true;
    }
}
