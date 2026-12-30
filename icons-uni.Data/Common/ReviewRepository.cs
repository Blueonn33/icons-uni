using icons_uni.Data.Common.Interfaces;
using icons_uni.Data.Models;

namespace icons_uni.Data.Common
{
    public class ReviewRepository(ApplicationDbContext context) : Repository<Review>(context), IReviewRepository
    {
    }
}
