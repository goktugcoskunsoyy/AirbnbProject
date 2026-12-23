using AirbnbProject.Dtos.AppUserDtos;
using AirbnbProject.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.Controllers
{
    public class AppUserController : Controller
    {
        private readonly IAppUserService _appUserService;

        public AppUserController(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }

        public IActionResult CreateAppUser()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppUser(CreateAppUserDto createAppUserDto)
        {
            await _appUserService.CreateAppUserAsync(createAppUserDto);
            return RedirectToAction("AppUserList");
        }

        public async Task<IActionResult> AppUserList()
        {
            var values = await _appUserService.GetAllAppUsersWithStatisticsAsync();
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAppUser(string id)
        {
            var value = await _appUserService.GetByIdAppUserAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAppUser(UpdateAppUserDto updateAppUserDto)
        {
            await _appUserService.UpdateAppUserAsync(updateAppUserDto);
            return RedirectToAction("AppUserList");
        }

        public async Task<IActionResult> DeleteAppUser(string id)
        {
            await _appUserService.DeleteAppUserAsync(id);
            return RedirectToAction("AppUserList");
        }
    }
}
