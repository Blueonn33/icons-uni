using icons_uni.Data.Common.Interfaces;
using icons_uni.Data.Models;

namespace icons_uni.Data.Common
{
    public class ReviewRepository : Repository<Review>, IReviewRepository
    {
        private readonly ApplicationDbContext _context;

        public ReviewRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
