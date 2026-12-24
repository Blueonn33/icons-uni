using icons_uni.Core.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace icons_uni.Controllers
{
    public class IconsController(IIconService iconService) : BaseController
    {
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            return View();
        }
    }
}
