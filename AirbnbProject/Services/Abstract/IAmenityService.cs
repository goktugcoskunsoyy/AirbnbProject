using AirbnbProject.Dtos.AmenityDtos;
using AirbnbProject.Entitites;

namespace AirbnbProject.Services.Abstract
{
    public interface IAmenityService
    {
        Task<List<ResultAmenityDto>> GetAllAmenitiesAsync();
        Task<GetByIdAmenityDto> GetByIdAmenityAsync(string id);
        Task CreateAmenityAsync(CreateAmenityDto createAmenityDto);
        Task UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto);
        Task DeleteAmenityAsync(string id);
    }
}
