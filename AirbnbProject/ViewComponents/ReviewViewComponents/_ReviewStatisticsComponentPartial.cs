using AirbnbProject.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.ViewComponents.ReviewViewComponents
{
    public class _ReviewStatisticsComponentPartial : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _ReviewStatisticsComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewBag.TotalReviewCount = await _reviewService.GetTotalReviewCountAsync();
            ViewBag.AverageRating =await _reviewService.GetAverageRatingAsync();
            ViewBag.Last30DaysReviewCount = await _reviewService.GetLast30DaysReviewCountAsync();
            ViewBag.PublishedReviewCount = await _reviewService.GetPublishedReviewCountAsync();
            ViewBag.HiddenReviewCount = await _reviewService.GetHiddenReviewCountAsync();
            ViewBag.PositiveRate = await _reviewService.GetPositiveRateAsync();
            return View();
        }
    }
}
