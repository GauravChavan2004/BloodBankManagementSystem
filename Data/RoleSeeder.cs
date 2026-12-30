using BloodBankManagementSystem.Models.Identity;
using Microsoft.AspNetCore.Identity;

namespace BloodBankManagementSystem.Data
{
    public static class RoleSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            // Create roles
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
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole(role));
                }
            }

            // Initial Super Admin account
            string adminEmail = "admin@bloodbank.com";
            string adminPassword = "Admin@12345";

            var adminUser = await userManager
                .FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    FullName = "System Administrator",
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(
                    adminUser, adminPassword);

                if (!result.Succeeded)
                {
                    var errors = string.Join(", ",
                        result.Errors.Select(e => e.Description));

                    throw new Exception(
                        "Super Admin creation failed: " + errors);
                }
            }

            // Assign SuperAdmin role
            if (!await userManager.IsInRoleAsync(
                adminUser, "SuperAdmin"))
            {
                await userManager.AddToRoleAsync(
                    adminUser, "SuperAdmin");
            }
        }
    }
}