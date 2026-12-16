using AirbnbProject.Dtos.HouseDtos;

namespace AirbnbProject.Services.Abstract
{
    public interface IHouseService
    {
        Task<List<ResultHouseDto>> GetAllHouseAsync();
        Task<GetByIdHouseDto> GetHouseByIdAsync(string id);
        Task CreateHouseAsync(CreateHouseDto createHouseDto);
        Task UpdateHouseAsync(UpdateHouseDto updateHouseDto);
        Task DeleteHouseAsync(string id);
        Task<List<ResultHouseWithCategoryDistrictDto>> GetAllHousesWithCategoryDistrictAsync();
        Task<long> GetActiveHouseCountAsync();
        Task<decimal> GetAveragePricePerNightAsync();
    }
}
