using System.Security.Claims;
using Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace Bll.Service
{
    public class IdentitySeeder(RoleManager<IdentityRole> roleManager, UserManager<User> userManager)
    {
        public async Task SeedRolesAsync()
        {
            string[] roles = ["Admin", "Manager", "User", "Misha"];
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 1. Адміністратор (може публікувати без додаткового клейму)
            if (await userManager.FindByNameAsync("admin") == null)
            {
                var admin = new User
                {
                    UserName = "admin",
                    Email = "admin@example.com",
                    DisplayName = "Administrator",
                    PhotoPath = ""
                };
                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            // 2. Менеджер із правом публікації (має клейм permission = movies.publish)
            if (await userManager.FindByNameAsync("manager_pub") == null)
            {
                var managerWithPerm = new User
                {
                    UserName = "manager_pub",
                    Email = "manager_pub@example.com",
                    DisplayName = "Publisher Manager",
                    PhotoPath = ""
                };
                var result = await userManager.CreateAsync(managerWithPerm, "Manager123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(managerWithPerm, "Manager");
                    await userManager.AddClaimAsync(managerWithPerm, new Claim("permission", "movies.publish"));
                }
            }

            // 3. Звичайний менеджер без клейму (отримає 403 при спробі публікації)
            if (await userManager.FindByNameAsync("manager") == null)
            {
                var regularManager = new User
                {
                    UserName = "manager",
                    Email = "manager@example.com",
                    DisplayName = "Regular Manager",
                    PhotoPath = ""
                };
                var result = await userManager.CreateAsync(regularManager, "Manager123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(regularManager, "Manager");
                }
            }
        }
    }
}