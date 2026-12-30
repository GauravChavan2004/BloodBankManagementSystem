using System.ComponentModel.DataAnnotations;

namespace BloodBankManagementSystem.ViewModels.Account
{
    public class RegisterViewModel
    {
        //Full Name
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, MinimumLength = 2,
    ErrorMessage = "Full name must be between 2 and 100 characters.")]
        [RegularExpression(@"^[a-zA-Z ]+$",
    ErrorMessage = "Full name can contain only letters and spaces.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        //Email
        [Required(ErrorMessage = "Email address is required.")]
        [RegularExpression(
    @"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$",
    ErrorMessage = "Enter a valid email address, e.g. user@gmail.com.")]
        [StringLength(256)]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        //Phone Number
        [Required(ErrorMessage = "Mobile number is required.")]
        [RegularExpression(@"^[6-9][0-9]{9}$",
    ErrorMessage = "Enter a valid 10-digit Indian mobile number.")]
        [Display(Name = "Mobile Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        //Password
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must contain at least 8 characters.")]
        [DataType(DataType.Password)]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).+$",
            ErrorMessage = "Password must include uppercase, lowercase, number and special character.")]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        //Confirm Password
        [Required(ErrorMessage = "Please confirm your password.")]
        [DataType(DataType.Password)]
        [Compare("Password",
            ErrorMessage = "Password and confirm password do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}