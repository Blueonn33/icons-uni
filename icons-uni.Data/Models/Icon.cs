using icons_uni.Data.Common.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static icons_uni.Data.Constants.ApplicationConstants;

namespace icons_uni.Data.Models
{
    public class Icon : IEntity
    {
        [Key]
        public int Id
        {
            get; set;
        }

        [MaxLength(IconTitleMaxLength)]
        public string Title
        {
            get;
            set;
        } = null!;

        [MaxLength(IconDescriptionMaxLength)]
        public string Description
        {
            get;
            set;
        } = null!;

        [MaxLength(IconImageUrlMaxLength)]
        public string ImageUrl
        {
            get;
            set;
        } = null!;

        [Range(0, 5)]
        public decimal Rating
        {
            get; set;
        }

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

        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
