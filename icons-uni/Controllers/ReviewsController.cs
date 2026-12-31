using icons_uni.Core.Contracts;
using icons_uni.Core.DTO.Reviews.Request;
using icons_uni.Core.ViewModels.Reviews;
using Microsoft.AspNetCore.Mvc;

namespace icons_uni.Controllers
{
    public class ReviewsController(IReviewService reviewService) : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create(AddReviewInputModel inputModel)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Моля, попълнете коректно коментара и оценката.";
                return RedirectToAction("Details", "Icons", new
                {
                    id = inputModel.IconId
                });
            }

            var userId = GetUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var review = new AddReviewRequestData()
            {
                Comment = inputModel.Comment,
                Rating = inputModel.Rating,
                UserId = userId,
                IconId = inputModel.IconId
            };

            try
            {
                await reviewService.CreateReviewAsync(review);
                return RedirectToAction("Details", "Icons", new
                {
                    id = inputModel.IconId
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Details", "Icons", new
                {
                    id = inputModel.IconId
                });
            }
        }
    }
}
