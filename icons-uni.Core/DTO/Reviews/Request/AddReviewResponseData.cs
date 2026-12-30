using icons_uni.Data.Enums;
using System.ComponentModel.DataAnnotations;
using static icons_uni.Data.Constants.ApplicationConstants;

namespace icons_uni.Core.DTO.Reviews.Request
{
    public class AddReviewRequestData
    {
        [Required]
        [StringLength(ReviewCommentMaxLength, MinimumLength = ReviewCommentMinLength, ErrorMessage = "Коментарът трябва да е между {2} и {1} символа")]
        public string Comment
        {
            get;
            set;
        } = null!;

        [EnumDataType(typeof(ReviewRatingEnum))]
        public ReviewRatingEnum Rating
        {
            get; set;
        }

        public int IconId
        {
            get; set;
        }

        [Required]
        public string UserId
        {
            get;
            set;
        } = null!;
    }
}