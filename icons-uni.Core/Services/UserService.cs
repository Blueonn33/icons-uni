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
        public async Task DeleteUserAsync(string id)
        {
            var user = await userManager.FindByIdAsync(id);

            if (user == null)
            {
                throw new KeyNotFoundException("Потребителят не е открит");
            }

            user.IsDeleted = true;
            await userManager.UpdateAsync(user);
        }

        public async Task<IEnumerable<UserViewModel>> GetAllUsersAsync()
        {
            var users = await userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            var result = new List<UserViewModel>();

            foreach (var user in users)
            {
                if (user.IsDeleted)
                {
                    continue;
                }

                var roles = await userManager.GetRolesAsync(user);

                result.Add(new UserViewModel()
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email!,
                    IsDeleted = user.IsDeleted,
                    Roles = roles
                });
            }

            return result.Where(u => !u.Roles.Contains(Roles.Admin));
        }
    }
}
