using BloodBankManagementSystem.Models.Identity;
using BloodBankManagementSystem.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BloodBankManagementSystem.Services.Interfaces;

namespace BloodBankManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IActivityLogService _activityLogService;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            IActivityLogService activityLogService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _activityLogService = activityLogService;
        }

        // GET: Login
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);

                if (user != null)
                    return await RedirectToRoleDashboard(user);
            }

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }


        // POST: Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model,
            string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);


            if (user == null || !user.IsActive)
            {
                await _activityLogService.LogAsync(
                    action: "Login Failed",
                    description: "Login attempt with invalid credentials or inactive account.",
                    module: "Authentication",
                    entityName: "ApplicationUser",
                    entityId: user?.Id,
                    isSuccessful: false
                );

                ModelState.AddModelError(
                    string.Empty,
                    "Invalid login credentials or inactive account."
                );

                return View(model);
            }


            var result = await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true
            );

            if (result.Succeeded)
            {
                await _activityLogService.LogAsync(
                    action: "Login",
                    description: $"User {user.Email} logged in successfully.",
                    module: "Authentication",
                    entityName: "ApplicationUser",
                    entityId: user.Id
                );
                if (!string.IsNullOrEmpty(returnUrl) &&
                    Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl);
                }

                return await RedirectToRoleDashboard(user);

            }


            if (result.IsLockedOut)
            {
                await _activityLogService.LogAsync(
                    action: "Login Failed",
                    description: $"Login attempt failed because the account is locked. Email: {user.Email}",
                    module: "Authentication",
                    entityName: "ApplicationUser",
                    entityId: user.Id,
                    isSuccessful: false
                );

                ModelState.AddModelError(
                    string.Empty,
                    "Your account is temporarily locked. Try again later."
                );
            }
            else if (result.IsNotAllowed)
            {
                await _activityLogService.LogAsync(
                    action: "Login Failed",
                    description: $"Login attempt was not allowed for email: {user.Email}",
                    module: "Authentication",
                    entityName: "ApplicationUser",
                    entityId: user.Id,
                    isSuccessful: false
                );

                ModelState.AddModelError(
                    string.Empty,
                    "Login is not currently allowed for this account."
                );
            }
            else
            {
                await _activityLogService.LogAsync(
                    action: "Login Failed",
                    description: $"Invalid password entered for email: {user.Email}",
                    module: "Authentication",
                    entityName: "ApplicationUser",
                    entityId: user.Id,
                    isSuccessful: false
                );

                ModelState.AddModelError(
                    string.Empty,
                    "Invalid login credentials."
                );
            }


            return View(model);
        }

        // GET: Register
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);

                if (user != null)
                    return await RedirectToRoleDashboard(user);
            }

            return View();
        }

        // POST: Register

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!await _roleManager.RoleExistsAsync("Donor"))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Donor role is not configured."
                );

                return View(model);
            }

            var user = new ApplicationUser
            {
                FullName = model.FullName,
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(
                user,
                model.Password
            );

            if (result.Succeeded)
            {
                var roleResult = await _userManager.AddToRoleAsync(
                    user,
                    "Donor"
                );

                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);

                    foreach (var error in roleResult.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View(model);
                }

                // Record successful registration after role assignment
                await _activityLogService.LogAsync(
                    action: "Register",
                    description: $"New donor account registered: {user.Email}",
                    module: "Authentication",
                    entityName: "ApplicationUser",
                    entityId: user.Id
                );

                await _signInManager.SignInAsync(
                    user,
                    isPersistent: false
                );

                return await RedirectToRoleDashboard(user);
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description
                );
            }

            return View(model);
        }


        // POST: Logout

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user != null)
            {
                await _activityLogService.LogAsync(
                    action: "Logout",
                    description: $"User {user.Email} logged out successfully.",
                    module: "Authentication",
                    entityName: "ApplicationUser",
                    entityId: user.Id
                );
            }

            await _signInManager.SignOutAsync();

            return RedirectToAction("Login", "Account");
        }


        // Access Denied
        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        
        private async Task<IActionResult> RedirectToRoleDashboard(
    ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("SuperAdmin"))
                return RedirectToAction("SuperAdmin", "Dashboard");

            if (roles.Contains("BloodBankAdmin"))
                return RedirectToAction("BloodBankAdmin", "Dashboard");

            if (roles.Contains("BloodBankStaff"))
                return RedirectToAction("BloodBankStaff", "Dashboard");

            if (roles.Contains("Donor"))
                return RedirectToAction("Donor", "Dashboard");

            if (roles.Contains("HospitalStaff"))
                return RedirectToAction("HospitalStaff", "Dashboard");

            if (roles.Contains("Patient"))
                return RedirectToAction("Patient", "Dashboard");

            return RedirectToAction("AccessDenied", "Account");
        }

    }
}