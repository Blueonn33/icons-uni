using Microsoft.AspNetCore.Mvc;

namespace icons_uni.Controllers
{
    public class IconsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
