using icons_uni.Core.Contracts;
using icons_uni.Core.ViewModels.Icons;
using icons_uni.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace icons_uni.Controllers
{
    public class HomeController(IIconService iconService) : BaseController
    {
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var top3Icons = await iconService.GetTop3IconsAsync();
            var model = top3Icons.Top3Icons.Select(i => new IconViewModel()
            {
                Id = i.Id,
                Title = i.Title,
                ImageUrl = i.ImageUrl,
                UserProfilePic = i.UserProfilePic,
                Username = i.Username
            });

            return View(model);
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
