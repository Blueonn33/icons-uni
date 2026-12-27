using icons_uni.Data.Enums;
using System.ComponentModel.DataAnnotations;
using static icons_uni.Data.Constants.ApplicationConstants;

namespace icons_uni.Core.DTO.Reviews.Request
{
    public class AddReviewRequestData
    {
        [Required]
        [StringLength(ReviewCommentMaxLength, MinimumLength = ReviewCommentMinLength, ErrorMessage = "Коментарът трябва да е между ${2} и ${1} символа")]
        public string Comment
        {
            get;
            set;
        } = null!;

        [Required]
        public ReviewRatingEnum Rating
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