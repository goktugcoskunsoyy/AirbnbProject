using AirbnbProject.Dtos.ReservationDtos;

namespace AirbnbProject.Services.Abstract
{
    public interface IReservationService
    {
        Task<List<ResultReservationDto>> GetAllReservationsAsync();
        Task<GetByIdReservationDto> GetByIdReservationAsync(string id);
        Task<string> CreateReservationAsync(CreateReservationDto createReservationDto);
        Task<string> UpdateReservationAsync(UpdateReservationDto updateReservationDto);
        Task DeleteReservationAsync(string id);
        Task<List<ResultReservationWithHouseAppUserDto>> GetAllReservationWithHouseAppUserAsync();
        Task<List<ResultReservationWithHouseAppUserDto>> GetTodayCheckInsAsync();
        Task<List<ResultReservationWithHouseAppUserDto>> GetTodayCheckOutAsync();
        Task<List<ResultReservationWithHouseAppUserDto>> GetStayingTonightAsync();
        Task<List<ResultReservationWithHouseAppUserDto>> GetUpcomingCheckInAsync();
        Task<List<ResultReservationWithHouseAppUserDto>> GetReservationsByMonthAsync(int year, int month);


    }
}
