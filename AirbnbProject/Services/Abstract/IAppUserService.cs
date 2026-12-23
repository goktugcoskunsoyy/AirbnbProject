using AirbnbProject.Dtos.AppUserDtos;

namespace AirbnbProject.Services.Abstract
{
    public interface IAppUserService
    {
        Task<List<ResultAppUserDto>> GetAllAppUserAsync();
        Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id);
        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);
        Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto);
        Task DeleteAppUserAsync(string id);
        Task<List<ResultAppUserWithStatisticsDto>> GetAllAppUsersWithStatisticsAsync();
    }
}
