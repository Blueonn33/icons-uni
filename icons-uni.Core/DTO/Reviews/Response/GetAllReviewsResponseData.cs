namespace icons_uni.Core.DTO.Reviews.Response
{
    public class GetAllReviewsResponseData
    {
        public IEnumerable<GetReviewResponseData> Reviews { get; set; } = new List<GetReviewResponseData>();
    }
}
