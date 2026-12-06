
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SSD_LAB1.Models;

namespace SSD_LAB1.Data
{
    public static class DbInitializer
    {
        public static async Task SeedUsersAndRoles(
            IServiceProvider serviceProvider)
        {
            var configuration =
                serviceProvider.GetRequiredService<IConfiguration>();

            var seedPassword = configuration["SeedUsers:Password"];

            if (string.IsNullOrWhiteSpace(seedPassword))
            {
                throw new InvalidOperationException(
                    "The seeded-user password has not been configured.");
            }

            var roleManager =
                serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Create Supervisor role if it does not exist
            if (!await roleManager.RoleExistsAsync("Supervisor"))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole("Supervisor"));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Could not create Supervisor role.");
                }
            }

            // Create Employee role if it does not exist
            if (!await roleManager.RoleExistsAsync("Employee"))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole("Employee"));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Could not create Employee role.");
                }
            }

            // Create Supervisor account if it does not exist
            var supervisorEmail = "supervisor@mohawkcollege.ca";

            var supervisorUser =
                await userManager.FindByEmailAsync(supervisorEmail);

            if (supervisorUser == null)
            {
                supervisorUser = new ApplicationUser
                {
                    UserName = supervisorEmail,
                    Email = supervisorEmail,
                    FirstName = "The",
                    LastName = "Supervisor",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    supervisorUser, seedPassword);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Could not create Supervisor account.");
                }
            }

            if (!await userManager.IsInRoleAsync(
                supervisorUser, "Supervisor"))
            {
                await userManager.AddToRoleAsync(
                    supervisorUser, "Supervisor");
            }

            // Create Employee account if it does not exist
            var employeeEmail = "employee@mohawkcollege.ca";

            var employeeUser =
                await userManager.FindByEmailAsync(employeeEmail);

            if (employeeUser == null)
            {
                employeeUser = new ApplicationUser
                {
                    UserName = employeeEmail,
                    Email = employeeEmail,
                    FirstName = "The",
                    LastName = "Employee",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    employeeUser, seedPassword);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Could not create Employee account.");
                }
            }

            if (!await userManager.IsInRoleAsync(
                employeeUser, "Employee"))
            {
                await userManager.AddToRoleAsync(
                    employeeUser, "Employee");
            }
        }
    }
}
