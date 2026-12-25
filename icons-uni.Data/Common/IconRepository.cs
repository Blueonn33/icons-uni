using icons_uni.Data.Common.Interfaces;
using icons_uni.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace icons_uni.Data.Common
{
    public class IconRepository : Repository<Icon>, IIconRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public IconRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager) : base(context)
        {
            _context = context;
            _userManager = userManager;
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
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                throw new KeyNotFoundException("Потребителят не е открит");
            }

            return await _context.Icons
                .Where(i => i.UserId == userId)
                .ToListAsync();
        }

        public async Task<Icon> GetIconWithReviewsByIdAsync(int id)
        {
            var icon = await _context.Icons
                .FindAsync(id);

            if (icon == null)
            {
                throw new KeyNotFoundException("Иконата не е открита");
            }

            return icon;
        }
    }
}
