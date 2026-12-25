using icons_uni.Data.Models;

namespace icons_uni.Data.Common.Interfaces
{
    public interface IIconRepository : IRepository<Icon>
    {
        Task<IEnumerable<Icon>> GetTop3IconsAsync();
        Task<IEnumerable<Icon>> GetAllIconsAsync();
        Task<IEnumerable<Icon>> GetAllIconsByUserIdAsync(string userId);
        Task<Icon?> GetIconByIdAsync(int id);
        Task<Icon?> GetIconWithReviewsByIdAsync(int id);
    }
}
