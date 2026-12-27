using icons_uni.Data.Enums;
using System.ComponentModel.DataAnnotations;
using static icons_uni.Data.Constants.ApplicationConstants;

namespace icons_uni.Core.ViewModels.Reviews
{
    public class AddReviewInputModel
    {
        [Required]
        [StringLength(ReviewCommentMaxLength, MinimumLength = ReviewCommentMinLength, ErrorMessage = "Дължината на оценката трябва да е между {2} и {1} символа")]
        public string Comment
        {
            get;
            set;
        } = null!;

        public ReviewRatingEnum Rating
        {
            get;
            set;
        }

        [Required]
        public string UserProfilePic
        {
            get;
            set;
        } = null!;

        [Required]
        public string Username
        {
            get;
            set;
        } = null!;
    }
}
