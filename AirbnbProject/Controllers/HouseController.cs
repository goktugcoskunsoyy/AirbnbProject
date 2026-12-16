using AirbnbProject.Dtos.HouseDtos;
using AirbnbProject.Services.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Specialized;

namespace AirbnbProject.Controllers
{
    public class HouseController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly ICategoryService _categoryService;
        private readonly IDistrictService _districtService;
        private readonly IAmenityService _amenityService;
        public HouseController(IHouseService houseService, ICategoryService categoryService, IDistrictService districtService, IAmenityService amenityService)
        {
            _houseService = houseService;
            _categoryService = categoryService;
            _districtService = districtService;
            _amenityService = amenityService;
        }

        [HttpGet]
        public async Task<IActionResult> CreateHouse()
        {
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Districts = await _districtService.GetAllDistrictsAsync();
            ViewBag.Amenities = await _amenityService.GetAllAmenitiesAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
        {
            await _houseService.CreateHouseAsync(createHouseDto);
            return RedirectToAction("HouseList");
        }

        public async Task<IActionResult> HouseList()
        {
            var values = await _houseService.GetAllHousesWithCategoryDistrictAsync();
            return View(values);
        }

        public async Task<IActionResult> DeleteHouse(string id)
        {
            await _houseService.DeleteHouseAsync(id);
            return RedirectToAction("HouseList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateHouse(string id)
        {
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Districts = await _districtService.GetAllDistrictsAsync();
            ViewBag.Amenities = await _amenityService.GetAllAmenitiesAsync();

            var value = await _houseService.GetHouseByIdAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateHouse(UpdateHouseDto updateHouseDto)
        {
            await _houseService.UpdateHouseAsync(updateHouseDto);
            return RedirectToAction("HouseList");
        }

    }
}
