using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using static icons_uni.Data.Constants.Roles;

namespace icons_uni.Data.Seed
{
    public class RoleSeeder
    {
        public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            if (!await roleManager.RoleExistsAsync(Admin))
            {
                var adminRole = new IdentityRole(Admin);
                await roleManager.CreateAsync(adminRole);
            }

            if (!await roleManager.RoleExistsAsync(Moderator))
            {
                var moderatorRole = new IdentityRole(Moderator);
                await roleManager.CreateAsync(moderatorRole);
            }

            if (!await roleManager.RoleExistsAsync(User))
            {
                var userRole = new IdentityRole(User);
                await roleManager.CreateAsync(userRole);
            }
        }
    }
}
