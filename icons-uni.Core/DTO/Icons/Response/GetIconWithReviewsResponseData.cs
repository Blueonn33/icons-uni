using icons_uni.Core.DTO.Reviews.Response;

namespace icons_uni.Core.DTO.Icons.Response
{
    public class GetIconWithReviewsResponseData : GetIconResponseData
    {
        public GetAllReviewsResponseData Reviews
        {
            get;
            set;
        } = null!;
    }
}
