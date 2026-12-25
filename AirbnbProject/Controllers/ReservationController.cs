using AirbnbProject.Dtos.ReservationDtos;
using AirbnbProject.Entitites;
using AirbnbProject.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace AirbnbProject.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly IHouseService _houseService;
        private readonly IAppUserService _appUserService;

        public ReservationController(IReservationService reservationService, IHouseService houseService, IAppUserService appUserService)
        {
            _reservationService = reservationService;
            _houseService = houseService;
            _appUserService = appUserService;
        }

        [HttpGet]
        public async Task<IActionResult> CreateReservation()
        {
            ViewBag.Reservations = await _reservationService.GetAllReservationsAsync();
            ViewBag.Houses = await _houseService.GetAllHouseAsync();
            ViewBag.AppUsers = await _appUserService.GetAllAppUserAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
        {
            var message = await _reservationService.CreateReservationAsync(createReservationDto);
            if (message != "")
            {
                ViewBag.Error = message;
                ViewBag.Houses = await _houseService.GetAllHouseAsync();
                ViewBag.AppUsers = await _appUserService.GetAllAppUserAsync();
                return View(createReservationDto);
            }
            return RedirectToAction("ReservationList");
        }

        public async Task<IActionResult> ReservationList()
        {
            var values = await _reservationService.GetAllReservationWithHouseAppUserAsync();
            return View(values);
        }

        public async Task<IActionResult> DeleteReservation(string id)
        {
            await _reservationService.DeleteReservationAsync(id);
            return RedirectToAction("ReservationList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateReservation(string id)
        {
            var value = await _reservationService.GetByIdReservationAsync(id);
            ViewBag.House = await _houseService.GetHouseByIdAsync(value.HouseId);
            ViewBag.AppUser = await _appUserService.GetByIdAppUserAsync(value.AppUserId);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReservation(UpdateReservationDto updateReservationDto)
        {
            var message = await _reservationService.UpdateReservationAsync(updateReservationDto);
            if (message != "")
            {
                ViewBag.Error = message;
                ViewBag.House = await _houseService.GetHouseByIdAsync(updateReservationDto.HouseId);
                ViewBag.AppUser = await _appUserService.GetByIdAppUserAsync(updateReservationDto.AppUserId);
                var value = await _reservationService.GetByIdReservationAsync(updateReservationDto.ReservationId);
                return View(value);
            }
            return RedirectToAction("ReservationList");
        }

        [HttpGet]
        public async Task<IActionResult> ReservationCalendar(int? year, int? month)
        {
            var selectedYear = year ?? DateTime.Today.Year;
            var selectedMonth = month ?? DateTime.Today.Month;
            ViewBag.TodayCheckIns = await _reservationService.GetTodayCheckInsAsync();
            ViewBag.TodayCheckOuts = await _reservationService.GetTodayCheckOutAsync();
            ViewBag.StayingTonight = await _reservationService.GetStayingTonightAsync();
            ViewBag.UpcomingCheckIns = await _reservationService.GetUpcomingCheckInAsync();
            ViewBag.Year = selectedYear;
            ViewBag.Month = selectedMonth;
            ViewBag.MonthReservations = await _reservationService.GetReservationsByMonthAsync(selectedYear, selectedMonth);
            return View();
        }

    }
}
