using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.Controllers
{
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
