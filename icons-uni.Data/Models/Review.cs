using icons_uni.Data.Common.Interfaces;
using icons_uni.Data.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static icons_uni.Data.Constants.ApplicationConstants;

namespace icons_uni.Data.Models
{
    public class Review : IEntity
    {
        [Key]
        public int Id
        {
            get; set;
        }

        [MaxLength(ReviewCommentMaxLength)]
        public string Comment
        {
            get;
            set;
        } = null!;

        public ReviewRatingEnum Rating
        {
            get; set;
        }

        [ForeignKey(nameof(Icon))]
        public int IconId
        {
            get; set;
        }

        public Icon Icon
        {
            get;
            set;
        } = null!;

        [ForeignKey(nameof(User))]
        public string UserId
        {
            get;
            set;
        } = null!;

        public ApplicationUser User
        {
            get;
            set;
        } = null!;
    }
}
