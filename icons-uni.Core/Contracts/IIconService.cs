using icons_uni.Core.DTO.Icons.Request;
using icons_uni.Core.DTO.Icons.Response;

namespace icons_uni.Core.Contracts
{
    public interface IIconService
    {
        Task<GetTop3IconsResponseData> GetTop3IconsAsync();
        Task<GetAllIconsResponseData> GetAllIconsAsync();
        Task<GetIconResponseData?> GetIconByIdAsync(int id);
        Task<GetIconWithReviewsResponseData?> GetIconWithReviewsByIdAsync(int id);
        Task CreateIconAsync(AddIconRequestData requestData);
        Task<bool> UpdateIconAsync(int id, UpdateIconRequestData requestData);
        Task<bool> DeleteIconAsync(int id);
    }
}
