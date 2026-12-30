namespace icons_uni.Core.DTO.Icons.Response
{
    public class GetIconResponseData
    {
        public int Id
        {
            get; set;
        }

        public string Title
        {
            get;
            set;
        } = null!;

        public string ImageUrl
        {
            get;
            set;
        } = null!;

        public decimal Rating
        {
            get; set;
        }

        public string Description
        {
            get;
            set;
        } = null!;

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
