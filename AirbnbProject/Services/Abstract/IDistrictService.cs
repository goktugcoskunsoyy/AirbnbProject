using AirbnbProject.Dtos.DistrictDtos;

namespace AirbnbProject.Services.Abstract
{
    public interface IDistrictService
    {
        Task<List<ResultDistrictDto>> GetAllDistrictsAsync();
        Task<GetByIdDistrictDto> GetByIdDistrictAsync(string id);
        Task CreateDistrictAsync(CreateDistrictDto createDistrictDto);
        Task UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto);
        Task DeleteDistrictAsync(string id);
        Task<long> GetTotalDistrictCountAsync();
        Task<long> GetActiveDistrictCountAsync();
        Task<long> GetPassiveDistrictCountAsync();
        Task<long> GetFeaturedDistrictCountAsync();
        Task<string> GetFeaturedDistrictNamesAsync();
        Task<List<ResultDistrictWithStatisticsDto>> GetAllDistrictsWithStatisticsAsync();
        Task<ResultDistrictWithStatisticsDto> GetTopEarningDistrictAsync();
    }
}
