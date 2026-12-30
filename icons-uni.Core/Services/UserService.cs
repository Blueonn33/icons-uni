using icons_uni.Core.Contracts;
using icons_uni.Core.ViewModels.Users;
using icons_uni.Data.Constants;
using icons_uni.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace icons_uni.Core.Services
{
    public class UserService(UserManager<ApplicationUser> userManager) : IUserService
    {
        public async Task<bool> DeleteUserAsync(string id)
        {
            var user = await userManager.FindByIdAsync(id);

            if (user == null)
            {
                return false;
            }

            user.IsDeleted = true;
            await userManager.UpdateAsync(user);

            return true;
        }

        public async Task<IEnumerable<UserViewModel>> GetAllUsersAsync()
        {
            var users = await userManager.Users
                .Where(u => !u.IsDeleted)
                .OrderBy(u => u.Email)
                .ToListAsync();

            var result = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roles = await userManager.GetRolesAsync(user);

                result.Add(new UserViewModel()
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email!,
                    Roles = roles
                });
            }

            return result.Where(u => !u.Roles.Contains(Roles.Admin));
        }
    }
}
