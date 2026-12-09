using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.ViewComponents.ReviewViewComponents
{
    public class _ReviewStatisticsComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
