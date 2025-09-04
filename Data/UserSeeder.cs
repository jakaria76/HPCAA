using HPCAA.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

namespace HPCAA.Data
{
    public static class UserSeeder
    {
        public static async Task AssignAdminRoleAsync(IServiceProvider serviceProvider, string userNameOrEmail)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // role নিশ্চিত করো
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            // user খুঁজো (username or email)
            var user = await userManager.FindByNameAsync(userNameOrEmail)
                       ?? await userManager.FindByEmailAsync(userNameOrEmail);

            if (user != null && !await userManager.IsInRoleAsync(user, "Admin"))
            {
                await userManager.AddToRoleAsync(user, "Admin");
            }
            else if (user == null)
            {
                Console.WriteLine($"User '{userNameOrEmail}' not found.");
            }
        }
    }
}
