using icons_uni.Core.ViewModels.Users;

namespace icons_uni.Core.Contracts
{
    public interface IUserService
    {
        Task<IEnumerable<UserViewModel>> GetAllUsersAsync();
        Task<bool> DeleteUserAsync(string id);
    }
}
