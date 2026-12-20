using System.ComponentModel.DataAnnotations;
using static icons_uni.Data.Constants.ApplicationConstants;

namespace icons_uni.Core.DTO.Icons.Request
{
    public class AddIconRequestData
    {
        public int Id
        {
            get; set;
        }

        [StringLength(IconTitleMaxLength, MinimumLength = IconTitleMinLength, ErrorMessage = "Заглавието трябва да е с дължина между ${2} и ${1} символа")]
        public string Title
        {
            get;
            set;
        } = null!;

        [StringLength(IconDescriptionMaxLength, MinimumLength = IconDescriptionMinLength, ErrorMessage = "Описанието трябва да е с дължина между ${2} и ${1} символа")]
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

        public string UserId
        {
            get;
            set;
        } = null!;
    }
}
