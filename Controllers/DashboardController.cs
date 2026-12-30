using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloodBankManagementSystem.Models.Identity;
using BloodBankManagementSystem.ViewModels.Dashboard;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BloodBankManagementSystem.Services.Interfaces;

namespace BloodBankManagementSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IActivityLogService _activityLogService;
        public DashboardController(
            UserManager<ApplicationUser> userManager,
            IActivityLogService activityLogService)
        {
            _userManager = userManager;
            _activityLogService = activityLogService;
        }
        public IActionResult Index()
        {
            if (User.IsInRole("SuperAdmin"))
                return RedirectToAction(nameof(SuperAdmin));

            if (User.IsInRole("BloodBankAdmin"))
                return RedirectToAction(nameof(BloodBankAdmin));

            if (User.IsInRole("BloodBankStaff"))
                return RedirectToAction(nameof(BloodBankStaff));

            if (User.IsInRole("Donor"))
                return RedirectToAction(nameof(Donor));

            if (User.IsInRole("HospitalStaff"))
                return RedirectToAction(nameof(HospitalStaff));

            if (User.IsInRole("Patient"))
                return RedirectToAction(nameof(Patient));

            return RedirectToAction("AccessDenied", "Account");
        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> SuperAdmin()
        {
            await _activityLogService.LogAsync(
                action: "Dashboard Access",
                description: "SuperAdmin accessed the administration dashboard.",
                module: "Dashboard",
                entityName: "Dashboard",
                entityId: "SuperAdmin"
            );

            var users = _userManager.Users;

            var model = new AdminDashboardViewModel
            {
                TotalUsers = await users.CountAsync(),
                ActiveUsers = await users.CountAsync(u => u.IsActive),
                InactiveUsers = await users.CountAsync(u => !u.IsActive)
            };

            // Donor count
            var donors = await _userManager.GetUsersInRoleAsync("Donor");
            model.TotalDonors = donors.Count;

            // Blood Bank Admin count
            var admins = await _userManager
                .GetUsersInRoleAsync("BloodBankAdmin");

            model.TotalBloodBankAdmins = admins.Count;

            // Role-wise user statistics
            string[] roles =
            {
                "SuperAdmin",
                "BloodBankAdmin",
                "BloodBankStaff",
                "Donor",
                "HospitalStaff",
                "Patient"
            };

            foreach (var role in roles)
            {
                var roleUsers = await _userManager.GetUsersInRoleAsync(role);

                model.RoleLabels.Add(role);
                model.RoleCounts.Add(roleUsers.Count);
            }

            // Active and inactive user statistics
            model.UserStatusLabels.AddRange(
                new[] { "Active Users", "Inactive Users" });

            model.UserStatusCounts.AddRange(
                new[] { model.ActiveUsers, model.InactiveUsers });

            return View(model);
        }

        [Authorize(Roles = "BloodBankAdmin")]
        public IActionResult BloodBankAdmin()
        {
            var model = new BloodBankDashboardViewModel();

            return View(model);
        }

        [Authorize(Roles = "BloodBankStaff")]
        public IActionResult BloodBankStaff()
        {
            return View();
        }

        [Authorize(Roles = "Donor")]
        public IActionResult Donor()
        {
            return View();
        }

        [Authorize(Roles = "HospitalStaff")]
        public IActionResult HospitalStaff()
        {
            return View();
        }

        [Authorize(Roles = "Patient")]
        public IActionResult Patient()
        {
            return View();
        }
    }
}