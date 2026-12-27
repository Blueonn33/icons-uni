using icons_uni.Core.Contracts;
using icons_uni.Core.DTO.Reviews.Request;
using icons_uni.Core.ViewModels.Reviews;
using Microsoft.AspNetCore.Mvc;

namespace icons_uni.Controllers
{
    public class ReviewsController(IReviewService reviewService) : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromRoute] int icondId, AddReviewInputModel inputModel)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Details", "Icons", new
                {
                    id = icondId
                });
            }

            var review = new AddReviewRequestData()
            {
                Comment = inputModel.Comment,
                Rating = inputModel.Rating,
                UserProfilePic = inputModel.UserProfilePic,
                Username = inputModel.Username,
                UserId = GetUserId()!,
                IconId = icondId
            };

            try
            {
                await reviewService.CreateReviewAsync(review);
                return RedirectToAction("Details", "Icons", new
                {
                    id = icondId
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return RedirectToAction("Details", "Icons", new
                {
                    id = icondId
                });
            }
        }
    }
}
