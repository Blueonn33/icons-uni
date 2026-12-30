using icons_uni.Data.Common.Interfaces;
using icons_uni.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace icons_uni.Data.Common
{
    public class ReviewRepository(ApplicationDbContext context) : Repository<Review>(context), IReviewRepository
    {
        public async Task<IEnumerable<Review>> GetAllByIconIdAsync(int iconId)
        {
            return await context.Reviews
                .Where(r => r.IconId == iconId)
                .Include(r => r.User)
                .ToListAsync();
        }
    }
}
