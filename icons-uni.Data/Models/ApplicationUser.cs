using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace icons_uni.Data.Models;

using static icons_uni.Data.Constants.ApplicationConstants;
// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(UserProfilePicUrlMaxLength)]
    public string ProfilePicUrl
    {
        get;
        set;
    } = null!;

    [Required]
    [MaxLength(UserNameMaxLength)]
    public string Name
    {
        get;
        set;
    } = null!;

    public bool IsDeleted { get; set; } = false;

    public virtual ICollection<Icon> Icons { get; set; } = new List<Icon>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
