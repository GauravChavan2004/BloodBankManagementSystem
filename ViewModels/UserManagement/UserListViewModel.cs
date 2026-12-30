using System.ComponentModel.DataAnnotations;

namespace BloodBankManagementSystem.ViewModels.UserManagement
{
    public class UserListViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public string Role { get; set; } = string.Empty;
    }

    public class UserManagementIndexViewModel
    {
        public List<UserListViewModel> Users { get; set; } = new();

        public string SearchTerm { get; set; } = string.Empty;

        public string SelectedRole { get; set; } = string.Empty;

        public string SelectedStatus { get; set; } = string.Empty;
    }

    public class UpdateUserRoleViewModel
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string SelectedRole { get; set; } = string.Empty;
    }
}