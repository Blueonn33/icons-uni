using icons_uni.Core.Contracts;
using icons_uni.Core.ViewModels.Icons;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace icons_uni.Controllers
{
    public class IconsController(IIconService iconService) : BaseController
    {
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var icons = await iconService.GetTop3IconsAsync();
            var model = icons.Top3Icons.Select(i => new Top3IconsViewModel()
            {
                Title = i.Title,
                ImageUrl = i.ImageUrl,
                UserProfilePic = i.UserProfilePic,
                Username = i.Username
            });

            return View(model);
        }
    }
}
