using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.ViewComponents.CategoryViewComponents
{
    public class _CreateCategoryStyleComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
