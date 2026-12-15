using AirbnbProject.Dtos.AmenityDtos;
using AirbnbProject.Services.Abstract;
using AirbnbProject.Services.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.Controllers
{
    public class AmenityController : Controller
    {
        private readonly IAmenityService _amenityService;

        public AmenityController(IAmenityService amenityService)
        {
            _amenityService = amenityService;
        }

        public IActionResult CreateAmenity()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAmenity(CreateAmenityDto createAmenityDto)
        {
            await _amenityService.CreateAmenityAsync(createAmenityDto);
            return RedirectToAction("AmenityList");
        }

        public async Task<IActionResult> AmenityList()
        {
            var values = await _amenityService.GetAllAmenitiesAsync();
            return View(values);
        }

        public async Task<IActionResult> DeleteAmenity(string id)
        {
            await _amenityService.DeleteAmenityAsync(id);
            return RedirectToAction("AmenityList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAmenity(string id)
        {
            var value = await _amenityService.GetByIdAmenityAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAmenity(UpdateAmenityDto updateAmenityDto)
        {
            await _amenityService.UpdateAmenityAsync(updateAmenityDto);
            return RedirectToAction("AmenityList");
        }
    }
}
