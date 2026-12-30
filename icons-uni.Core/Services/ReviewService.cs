using icons_uni.Core.Contracts;
using icons_uni.Core.DTO.Reviews.Request;
using icons_uni.Core.DTO.Reviews.Response;
using icons_uni.Data.Common.Interfaces;
using icons_uni.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace icons_uni.Core.Services
{
    public class ReviewService(
        IReviewRepository reviewRepository,
        IIconRepository iconRepository,
        UserManager<ApplicationUser> userManager) : IReviewService
    {
        public async Task CreateReviewAsync(AddReviewRequestData requestData)
        {
            var icon = await iconRepository.GetIconWithReviewsByIdAsync(requestData.IconId);

            if (icon == null)
            {
                throw new KeyNotFoundException("Иконата не е открита");
            }

            var user = await userManager.FindByIdAsync(requestData.UserId);

            if (user == null)
            {
                throw new KeyNotFoundException("Потребителят не съществува");
            }

            var review = new Review()
            {
                Comment = requestData.Comment,
                IconId = requestData.IconId,
                UserId = requestData.UserId,
                Rating = requestData.Rating
            };

            var totalCount = icon.Reviews.Count + 1;
            var totalSum = icon.Reviews.Sum(r => (decimal)r.Rating) + (decimal)requestData.Rating;
            icon.Rating = Math.Round(totalSum / totalCount, 2);

            iconRepository.Update(icon);

            await reviewRepository.AddAsync(review);
            await reviewRepository.SaveAsync();
        }

        public async Task<GetAllReviewsResponseData> GetAllReviewsByIconIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new KeyNotFoundException("Иконата не е открита");
            }

            var icon = await iconRepository.GetByIdAsync(id);

            if (icon == null)
            {
                throw new KeyNotFoundException("Иконата не е открита");
            }

            var reviews = await reviewRepository.GetAllByIconIdAsync(id);

            GetAllReviewsResponseData allReviews = new GetAllReviewsResponseData()
            {
                Reviews = reviews.Select(r => new GetReviewResponseData()
                {
                    Id = r.Id,
                    Comment = r.Comment,
                    Rating = r.Rating,
                    IconId = r.IconId,
                    UserId = r.UserId,
                    UserProfilePic = r.User.ProfilePicUrl,
                    Username = r.User.Name
                })
            };

            return allReviews;
        }
    }
}
