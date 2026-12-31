using icons_uni.Core.Contracts;
using icons_uni.Core.DTO.Icons.Request;
using icons_uni.Core.ViewModels.Icons;
using icons_uni.Core.ViewModels.Reviews;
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
                TempData["Success"] = "Иконата беше създадена успешно!";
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

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            ViewBag.IconId = id;

            try
            {
                var icon = await iconService.GetIconByIdAsync(id);

                var model = new AddIconInputModel
                {
                    ImageUrl = icon.ImageUrl,
                    Title = icon.Title,
                    Description = icon.Description
                };

                return View(model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, AddIconInputModel inputModel)
        {
            ViewBag.IconId = id;

            if (!ModelState.IsValid)
            {
                return View(inputModel);
            }

            var updateIcon = new UpdateIconRequestData
            {
                ImageUrl = inputModel.ImageUrl,
                Title = inputModel.Title,
                Description = inputModel.Description
            };

            var updated = await iconService.UpdateIconAsync(id, updateIcon);
            if (!updated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await iconService.DeleteIconAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var icon = await iconService.GetIconWithReviewsByIdAsync(id);

                var model = new IconDetailsViewModel()
                {
                    Id = icon.Id,
                    Title = icon.Title,
                    Description = icon.Description,
                    ImageUrl = icon.ImageUrl,
                    Rating = icon.Rating.ToString(),
                    Username = icon.Username,
                    UserProfilePic = icon.UserProfilePic,
                    Reviews = icon.Reviews.Reviews.Select(r => new ReviewViewModel()
                    {
                        Comment = r.Comment,
                        Rating = r.Rating.ToString(),
                        UserProfilePic = r.UserProfilePic,
                        Username = r.Username,
                        IconId = r.IconId,
                    })
                };

                return View(model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
