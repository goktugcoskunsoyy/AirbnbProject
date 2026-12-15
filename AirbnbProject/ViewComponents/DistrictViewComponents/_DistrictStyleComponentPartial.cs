using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.ViewComponents.DistrictViewComponents
{
    public class _DistrictStyleComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
