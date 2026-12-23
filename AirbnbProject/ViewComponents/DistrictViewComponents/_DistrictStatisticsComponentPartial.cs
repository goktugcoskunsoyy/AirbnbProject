using AirbnbProject.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.ViewComponents.DistrictViewComponents
{
    public class _DistrictStatisticsComponentPartial : ViewComponent
    {
        private readonly IDistrictService _districtService;
        private readonly IHouseService _houseService;
        public _DistrictStatisticsComponentPartial(IDistrictService districtService, IHouseService houseService)
        {
            _districtService = districtService;
            _houseService = houseService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewBag.TotalDistrictCount = await _districtService.GetTotalDistrictCountAsync();
            ViewBag.ActiveDistrictCount = await _districtService.GetActiveDistrictCountAsync();
            ViewBag.PassiveDistrictCount = await _districtService.GetPassiveDistrictCountAsync();
            ViewBag.FeaturedDistrictCount = await _districtService.GetFeaturedDistrictCountAsync();
            ViewBag.FeaturedDistrictNames = await _districtService.GetFeaturedDistrictNamesAsync();

            ViewBag.ActiveHouseCount = await _houseService.GetActiveHouseCountAsync();
            ViewBag.AverageHousesPrice = await _houseService.GetAveragePricePerNightAsync();

            var topDistrict = await _districtService.GetTopEarningDistrictAsync();
            ViewBag.TopDistrictName = topDistrict?.DistrictName;
            ViewBag.TopDistrictRevenue = topDistrict?.TotalRevenue ?? 0;
            return View();
        }
    }
}
