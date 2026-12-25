using icons_uni.Core.Contracts;
using icons_uni.Core.DTO.Icons.Request;
using icons_uni.Core.ViewModels.Icons;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace icons_uni.Controllers
{
    public class IconsController(IIconService iconService) : BaseController
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var icons = await iconService.GetAllIconsAsync();
            var model = icons.Icons.Select(i => new IconViewModel()
            {
                Id = i.Id,
                Title = i.Title,
                ImageUrl = i.ImageUrl,
                UserProfilePic = i.UserProfilePic,
                Username = i.Username
            });

            AllIconsViewModel viewModel = new AllIconsViewModel()
            {
                Icons = model
            };

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AddIconInputModel inputModel)
        {
            if (!ModelState.IsValid)
            {
                return View(inputModel);
            }

            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var icon = new AddIconRequestData
            {
                Title = inputModel.Title,
                Description = inputModel.Description,
                ImageUrl = inputModel.ImageUrl,
                UserId = userId
            };

            try
            {
                await iconService.CreateIconAsync(icon);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(inputModel);
            }
        }
    }
}
