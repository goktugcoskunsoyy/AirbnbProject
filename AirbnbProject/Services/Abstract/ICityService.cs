using AirbnbProject.Dtos.CityDtos;

namespace AirbnbProject.Services.Abstract
{
    public interface ICityService
    {
        Task<List<ResultCityDto>> GetAllCitiesAsync();
        Task<GetByIdCityDto> GetCityById(string id);
        Task CreateCityAsync(CreateCityDto createCityDto);
        Task UpdateCityAsync(UpdateCityDto updateCityDto);
        Task DeleteCityAsync(string id);
    }
}
