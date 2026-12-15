using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.ViewComponents.DistrictViewComponents
{
    public class _DistrictScriptComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
