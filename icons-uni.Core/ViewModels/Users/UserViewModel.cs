namespace icons_uni.Core.ViewModels.Users
{
    public class UserViewModel
    {
        public string Id
        {
            get;
            set;
        } = null!;

        public string Name
        {
            get;
            set;
        } = null!;

        public string Email
        {
            get;
            set;
        } = null!;

        public bool IsDeleted
        {
            get; set;
        }

        public IEnumerable<string> Roles { get; set; } = new List<string>();
    }
}
