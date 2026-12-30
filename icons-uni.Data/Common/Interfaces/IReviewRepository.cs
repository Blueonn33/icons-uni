using icons_uni.Data.Models;

namespace icons_uni.Data.Common.Interfaces
{
    public interface IReviewRepository : IRepository<Review>
    {
        Task<IEnumerable<Review>> GetAllByIconIdAsync(int iconId);
    }
}
