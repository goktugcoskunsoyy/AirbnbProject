using AirbnbProject.Dtos.ReviewDtos;
using AirbnbProject.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.Controllers
{
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly IAppUserService _appUserService;
        private readonly IHouseService _houseService;

        public ReviewController(IReviewService reviewService, IAppUserService appUserService, IHouseService houseService)
        {
            _reviewService = reviewService;
            _appUserService = appUserService;
            _houseService = houseService;
        }

        [HttpGet]
        public async Task<IActionResult> CreateReview()
        {
            ViewBag.Houses = await _houseService.GetAllHouseAsync();
            ViewBag.AppUsers = await _appUserService.GetAllAppUserAsync(); 
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
        {
            await _reviewService.CreateReviewAsync(createReviewDto);
            return RedirectToAction("ReviewList");
        }

        public async Task<IActionResult> ReviewList()
        {
            var values = await _reviewService.GetAllReviewsWithAppUsersAsync();
            ViewBag.TopRatedHouses = await _reviewService.GetTopRatedHousesAsync();
            ViewBag.CategoryRatings = await _reviewService.GetCategoryRatingsAsync();
            return View(values);
        }

        public async Task<IActionResult> ReviewList2()
        {
            var values = await _reviewService.GetAllReviewsWithAppUsersAsync();
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateReview(string id)
        {
            var value = await _reviewService.GetByIdReviewAsync(id);
            ViewBag.Houses = await _houseService.GetAllHouseAsync();
            ViewBag.AppUsers = await _appUserService.GetAllAppUserAsync();
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReview(UpdateReviewDto updateReviewDto)
        {
            await _reviewService.UpdateReviewAsync(updateReviewDto);
            return RedirectToAction("ReviewList");
        }

        public async Task<IActionResult> DeleteReview(string id)
        {
            await _reviewService.DeleteReviewAsync(id);
            return RedirectToAction("ReviewList");
        }
    }
}
