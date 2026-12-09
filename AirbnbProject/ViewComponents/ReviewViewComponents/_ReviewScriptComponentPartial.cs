using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.ViewComponents.ReviewViewComponents
{
    public class _ReviewScriptComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
