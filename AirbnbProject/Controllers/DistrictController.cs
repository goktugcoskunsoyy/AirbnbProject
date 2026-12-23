using AirbnbProject.Dtos.DistrictDtos;
using AirbnbProject.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.Controllers
{
    public class DistrictController : Controller
    {
        private readonly IDistrictService _districtService;

        public DistrictController(IDistrictService districtService)
        {
            _districtService = districtService;
        }

        public IActionResult CreateDistrict()
        {
            return View();
        }

       
        [HttpPost]
        public async Task<IActionResult> CreateDistrict(CreateDistrictDto createDistrict)
        {
            await _districtService.CreateDistrictAsync(createDistrict);
            return RedirectToAction("DistrictList");
        }

        public async Task<IActionResult> DistrictList()
        {
            var values = await _districtService.GetAllDistrictsWithStatisticsAsync();
            return View(values);
        }

        public async Task<IActionResult> DeleteDistrict(string id)
        {
            await _districtService.DeleteDistrictAsync(id);
            return RedirectToAction("DistrictList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateDistrict(string id)
        {
            var value = await _districtService.GetByIdDistrictAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateDistrict(UpdateDistrictDto updateDistrictDto)
        {
            await _districtService.UpdateDistrictAsync(updateDistrictDto);
            return RedirectToAction("DistrictList");
        }
    }
}
