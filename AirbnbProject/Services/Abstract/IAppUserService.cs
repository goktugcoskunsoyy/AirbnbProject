using AirbnbProject.Dtos.AppUserDtos;

namespace AirbnbProject.Services.Abstract
{
    public interface IAppUserService
    {
        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);
    }
}
