using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.ViewComponents.CategoryViewComponents
{
    public class _CreateCategoryViewComponents : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
