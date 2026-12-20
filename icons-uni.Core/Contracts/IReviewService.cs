using icons_uni.Core.DTO.Reviews.Request;
using icons_uni.Core.DTO.Reviews.Response;

namespace icons_uni.Core.Contracts
{
    public interface IReviewService
    {
        Task<GetAllReviewsResponseData> GetAllReviewsByIconIdAsync(int id);
        Task CreateReviewAsync(AddReviewRequestData requestData);
    }
}
