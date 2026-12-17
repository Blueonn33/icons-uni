using icons_uni.Core.Contracts;
using icons_uni.Core.DTO.Icons.Response;
using icons_uni.Core.DTO.Reviews.Response;
using icons_uni.Data.Common.Interfaces;

namespace icons_uni.Core.Services
{
    public class IconService(IIconRepository iconRepository) : IIconService
    {
        public async Task<GetAllIconsResponseData> GetAllIconsAsync()
        {
            var icons = await iconRepository.GetAllAsync();
            var iconsDto = icons.Select(i => new GetIconResponseData()
            {
                Id = i.Id,
                Title = i.Title,
                UserId = i.UserId,
                Username = i.User.Name,
                UserProfilePic = i.User.ProfilePicUrl
            });

            GetAllIconsResponseData data = new GetAllIconsResponseData()
            {
                Icons = iconsDto
            };

            return data;
        }

        public async Task<GetIconWithReviewsResponseData> GetIconWithReviewsByIdAsync(int id)
        {
            var icon = await iconRepository.GetByIdAsync(id);

            if (icon == null)
            {
                throw new KeyNotFoundException("Иконата не е открита");
            }

            GetIconWithReviewsResponseData data = new GetIconWithReviewsResponseData()
            {
                Id = icon.Id,
                Title = icon.Title,
                Description = icon.Description,
                Rating = icon.Rating,
                UserId = icon.UserId,
                Username = icon.User.Name,
                UserProfilePic = icon.User.ProfilePicUrl,
                Reviews = (GetAllReviewsResponseData)icon.Reviews.Select(r => new GetReviewResponseData()
                {
                    Id = r.Id,
                    Comment = r.Comment,
                    Review = r.Rating,
                    IconId = r.IconId,
                    UserId = r.UserId,
                    Username = r.User.Name,
                    UserProfilePic = r.User.ProfilePicUrl
                })
            };

            return data;
        }
    }
}
