using icons_uni.Core.ViewModels.Reviews;

namespace icons_uni.Core.ViewModels.Icons
{
    public class IconDetailsViewModel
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

        public string Description
        {
            get;
            set;
        } = null!;

        public string ImageUrl
        {
            get;
            set;
        } = null!;

        public string Rating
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

        public IEnumerable<ReviewViewModel> Reviews { get; set; } = new List<ReviewViewModel>();
    }
}
