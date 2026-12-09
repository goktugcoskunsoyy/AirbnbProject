using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.ViewComponents.ReviewViewComponents
{
    public class _ReviewStyleComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
