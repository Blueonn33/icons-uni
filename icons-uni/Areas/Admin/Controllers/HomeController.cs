using icons_uni.Core.Contracts;
using icons_uni.Core.ViewModels.Users;
using Microsoft.AspNetCore.Mvc;

namespace icons_uni.Areas.Admin.Controllers
{
    public class HomeController(IUserService userService) : BaseAdminController
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await userService.GetAllUsersAsync();

            var model = new AllUsersViewModel()
            {
                Users = users
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var deleted = await userService.DeleteUserAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
