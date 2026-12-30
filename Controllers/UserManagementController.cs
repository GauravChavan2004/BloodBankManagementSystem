using BloodBankManagementSystem.Models.Identity;
using BloodBankManagementSystem.ViewModels.UserManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BloodBankManagementSystem.Services.Interfaces;

namespace BloodBankManagementSystem.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class UserManagementController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IActivityLogService _activityLogService;
        public UserManagementController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IActivityLogService activityLogService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _activityLogService = activityLogService;
        }

        // Display all users
        public async Task<IActionResult> Index(
            string? searchTerm,
            string? selectedRole,
            string? selectedStatus)
        {
            var users = await _userManager.Users
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            var model = new UserManagementIndexViewModel
            {
                SearchTerm = searchTerm ?? "",
                SelectedRole = selectedRole ?? "",
                SelectedStatus = selectedStatus ?? ""
            };

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                model.Users.Add(new UserListViewModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? "",
                    PhoneNumber = user.PhoneNumber ?? "",
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt,
                    Role = string.Join(", ", roles)
                });
            }

            // Search
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                model.Users = model.Users
                    .Where(u =>
                        u.FullName.Contains(searchTerm,
                            StringComparison.OrdinalIgnoreCase) ||
                        u.Email.Contains(searchTerm,
                            StringComparison.OrdinalIgnoreCase) ||
                        u.PhoneNumber.Contains(searchTerm,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Role filter
            if (!string.IsNullOrWhiteSpace(selectedRole))
            {
                model.Users = model.Users
                    .Where(u => u.Role.Split(", ")
                        .Contains(selectedRole))
                    .ToList();
            }

            // Status filter
            if (selectedStatus == "Active")
                model.Users = model.Users.Where(u => u.IsActive).ToList();

            if (selectedStatus == "Inactive")
                model.Users = model.Users.Where(u => !u.IsActive).ToList();

            return View(model);
        }

        // Activate or deactivate user

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            var currentUserId = _userManager.GetUserId(User);

            if (user.Id == currentUserId)
            {
                TempData["Error"] =
                    "You cannot deactivate your own account.";

                return RedirectToAction(nameof(Index));
            }

            user.IsActive = !user.IsActive;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                // Remove active sessions on the next validation
                await _userManager.UpdateSecurityStampAsync(user);

                // Record user status change in ActivityLogs
                await _activityLogService.LogAsync(
                    action: "Update",
                    description: $"User status changed for {user.Email}. New status: {(user.IsActive ? "Active" : "Inactive")}",
                    module: "User Management",
                    entityName: "ApplicationUser",
                    entityId: user.Id
                );

                TempData["Success"] = user.IsActive
                    ? "User activated successfully."
                    : "User deactivated successfully.";
            }
            else
            {
                TempData["Error"] =
                    string.Join(", ", result.Errors.Select(e => e.Description));
            }

            return RedirectToAction(nameof(Index));
        }


        // Display role assignment page
        [HttpGet]
        public async Task<IActionResult> EditRole(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Error"] =
                    "You cannot change your own role.";

                return RedirectToAction(nameof(Index));
            }

            var roles = await _userManager.GetRolesAsync(user);

            var model = new UpdateUserRoleViewModel
            {
                UserId = user.Id,
                SelectedRole = roles.FirstOrDefault() ?? ""
            };

            ViewBag.UserName = user.FullName;
            ViewBag.Roles = await _roleManager.Roles
                .Select(r => r.Name)
                .ToListAsync();

            return View(model);
        }

        // Save role assignment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRole(
            UpdateUserRoleViewModel model)
        {
            if (!ModelState.IsValid)
                return await ReloadRoleView(model);

            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user == null)
                return NotFound();

            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Error"] =
                    "You cannot change your own role.";

                return RedirectToAction(nameof(Index));
            }

            // Only allow assigning the predefined non-SuperAdmin roles.
            var allowedRoles = new[]
            {
                "Donor",
                "BloodBankAdmin",
                "BloodBankStaff",
                "HospitalStaff",
                "Patient"
            };

            if (!allowedRoles.Contains(model.SelectedRole))
            {
                ModelState.AddModelError(
                    nameof(model.SelectedRole),
                    "Selected role is not allowed.");

                return await ReloadRoleView(model);
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            var removeResult = await _userManager.RemoveFromRolesAsync(
                user, currentRoles);

            if (!removeResult.Succeeded)
            {
                ModelState.AddModelError(
                    "", "Unable to remove existing roles.");

                return await ReloadRoleView(model);
            }

            var addResult = await _userManager.AddToRoleAsync(
                user, model.SelectedRole);

            if (!addResult.Succeeded)
            {
                ModelState.AddModelError(
                    "", "Unable to assign the selected role.");

                return await ReloadRoleView(model);
            }


            await _userManager.UpdateSecurityStampAsync(user);

            // Record role change in ActivityLogs
            await _activityLogService.LogAsync(
                action: "Role Updated",
                description: $"Role changed for {user.Email}. New role: {model.SelectedRole}",
                module: "User Management",
                entityName: "ApplicationUser",
                entityId: user.Id
            );

            TempData["Success"] = "User role updated successfully.";

            return RedirectToAction(nameof(Index));

        }

        private async Task<IActionResult> ReloadRoleView(
            UpdateUserRoleViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);

            ViewBag.UserName = user?.FullName ?? "User";

            ViewBag.Roles = await _roleManager.Roles
                .Select(r => r.Name)
                .ToListAsync();

            return View("EditRole", model);
        }
        
    }
}