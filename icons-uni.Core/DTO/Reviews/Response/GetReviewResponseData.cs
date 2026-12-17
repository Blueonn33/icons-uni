using icons_uni.Data.Enums;

namespace icons_uni.Core.DTO.Reviews.Response
{
    public class GetReviewResponseData
    {
        public int Id
        {
            get; set;
        }

        public string Comment
        {
            get;
            set;
        } = null!;

        public ReviewRatingEnum Review
        {
            get; set;
        }

        public int IconId
        {
            get; set;
        }

        public string UserId
        {
            get;
            set;
        } = null!;

        public string Username
        {
            get;
            set;
        } = null!;

        public string UserProfilePic
        {
            get;
            set;
        } = null!;
    }
}
