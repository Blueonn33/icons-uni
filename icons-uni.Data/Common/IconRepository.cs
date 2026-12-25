using icons_uni.Data.Common.Interfaces;
using icons_uni.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace icons_uni.Data.Common
{
    public class IconRepository : Repository<Icon>, IIconRepository
    {
        private readonly ApplicationDbContext _context;

        public IconRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Icon>> GetTop3IconsAsync()
        {
            return await _context.Icons
                .OrderByDescending(i => i.Rating)
                .Take(3)
                .Include(i => i.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<Icon>> GetAllIconsAsync()
        {
            return await _context.Icons
                .OrderByDescending(i => i.Id)
                .Include(i => i.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<Icon>> GetAllIconsByUserIdAsync(string userId)
        {
            return await _context.Icons
                .Where(i => i.UserId == userId)
                .ToListAsync();
        }

        public async Task<Icon?> GetIconWithReviewsByIdAsync(int id)
        {
            return await _context.Icons
                .Include(i => i.User)
                .Include(i => i.Reviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Icon?> GetIconByIdAsync(int id)
        {
            return await _context.Icons
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == id);
        }
    }
}
