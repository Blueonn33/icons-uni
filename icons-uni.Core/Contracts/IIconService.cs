using icons_uni.Core.DTO.Icons.Response;

namespace icons_uni.Core.Contracts
{
    public interface IIconService
    {
        Task<GetAllIconsResponseData> GetAllIconsAsync();
        Task<GetIconWithReviewsResponseData> GetIconWithReviewsByIdAsync(int id);
    }
}
