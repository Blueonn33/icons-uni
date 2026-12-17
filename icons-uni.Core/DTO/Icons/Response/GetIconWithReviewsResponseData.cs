using icons_uni.Core.DTO.Reviews.Response;

namespace icons_uni.Core.DTO.Icons.Response
{
    public class GetIconWithReviewsResponseData : GetIconResponseData
    {
        public string Description
        {
            get;
            set;
        } = null!;

        public decimal Rating
        {
            get; set;
        }

        public GetAllReviewsResponseData Reviews
        {
            get;
            set;
        } = null!;
    }
}
