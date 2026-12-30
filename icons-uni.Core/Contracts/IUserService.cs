using icons_uni.Core.ViewModels.Users;

namespace icons_uni.Core.Contracts
{
    public interface IUserService
    {
        Task<IEnumerable<UserViewModel>> GetAllUsersAsync();
        Task DeleteUserAsync(string id);
    }
}
