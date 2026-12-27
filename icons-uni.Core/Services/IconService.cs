using icons_uni.Core.Contracts;
using icons_uni.Core.DTO.Icons.Request;
using icons_uni.Core.DTO.Icons.Response;
using icons_uni.Core.DTO.Reviews.Response;
using icons_uni.Data.Common.Interfaces;
using icons_uni.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace icons_uni.Core.Services
{
    public class IconService(
        IIconRepository iconRepository,
        UserManager<ApplicationUser> userManager) : IIconService
    {
        public async Task CreateIconAsync(AddIconRequestData requestData)
        {
            var user = await userManager.FindByIdAsync(requestData.UserId);

            if (user == null)
            {
                throw new KeyNotFoundException("Потребителят не съществува");
            }

            var icon = new Icon()
            {
                Title = requestData.Title,
                Description = requestData.Description,
                ImageUrl = requestData.ImageUrl,
                Rating = 0,
                UserId = requestData.UserId
            };

            await iconRepository.AddAsync(icon);
            await iconRepository.SaveAsync();
        }

        public async Task<bool> DeleteIconAsync(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            var icon = await iconRepository.GetByIdAsync(id);

            if (icon == null)
            {
                return false;
            }

            iconRepository.Delete(icon);
            await iconRepository.SaveAsync();

            return true;
        }

        public async Task<GetTop3IconsResponseData> GetTop3IconsAsync()
        {
            var icons = await iconRepository.GetTop3IconsAsync();
            var iconsDto = icons.Select(i => new GetIconTop3ResponseData()
            {
                Id = i.Id,
                Title = i.Title,
                Rating = i.Rating,
                ImageUrl = i.ImageUrl,
                UserId = i.UserId,
                Username = i.User.Name,
                UserProfilePic = i.User.ProfilePicUrl
            });

            GetTop3IconsResponseData top3Icons = new GetTop3IconsResponseData()
            {
                Top3Icons = iconsDto
            };

            return top3Icons;
        }

        public async Task<GetAllIconsResponseData> GetAllIconsAsync()
        {
            var icons = await iconRepository.GetAllIconsAsync();
            var iconsDto = icons.Select(i => new GetIconResponseData()
            {
                Id = i.Id,
                Title = i.Title,
                ImageUrl = i.ImageUrl,
                Description = i.Description,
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

        public async Task<GetIconResponseData> GetIconByIdAsync(int id)
        {
            var icon = await iconRepository.GetByIdAsync(id);

            if (icon == null)
            {
                throw new KeyNotFoundException("Иконата не е открита");
            }

            GetIconResponseData data = new GetIconResponseData()
            {
                Id = icon.Id,
                Title = icon.Title,
                Description = icon.Description,
                ImageUrl = icon.ImageUrl,
                UserId = icon.UserId,
                UserProfilePic = icon.User?.ProfilePicUrl ?? string.Empty,
                Username = icon.User?.Name ?? string.Empty
            };

            return data;
        }

        public async Task<GetIconWithReviewsResponseData> GetIconWithReviewsByIdAsync(int id)
        {
            var icon = await iconRepository.GetIconWithReviewsByIdAsync(id);

            if (icon == null)
            {
                throw new KeyNotFoundException("Иконата не е открита");
            }

            var reviewsList = icon.Reviews.Select(r => new GetReviewResponseData
            {
                Id = r.Id,
                Comment = r.Comment,
                Rating = r.Rating,
                IconId = r.IconId,
                UserId = r.UserId,
                Username = r.User?.Name ?? string.Empty,
                UserProfilePic = r.User?.ProfilePicUrl ?? string.Empty
            }).ToList();

            GetIconWithReviewsResponseData data = new GetIconWithReviewsResponseData
            {
                Id = icon.Id,
                Title = icon.Title,
                ImageUrl = icon.ImageUrl,
                Description = icon.Description,
                Rating = icon.Rating,
                UserId = icon.UserId,
                Username = icon.User?.Name ?? string.Empty,
                UserProfilePic = icon.User?.ProfilePicUrl ?? string.Empty,
                Reviews = new GetAllReviewsResponseData
                {
                    Reviews = reviewsList
                }
            };

            return data;
        }

        public async Task<bool> UpdateIconAsync(int id, UpdateIconRequestData requestData)
        {
            if (id <= 0)
            {
                return false;
            }

            var icon = await iconRepository.GetByIdAsync(id);

            if (icon == null)
            {
                return false;
            }

            icon.ImageUrl = requestData.ImageUrl;
            icon.Title = requestData.Title;
            icon.Description = requestData.Description;

            iconRepository.Update(icon);
            await iconRepository.SaveAsync();

            return true;
        }
    }
}
