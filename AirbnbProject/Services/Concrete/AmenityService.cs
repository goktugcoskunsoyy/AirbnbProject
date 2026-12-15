using AirbnbProject.Dtos.AmenityDtos;
using AirbnbProject.Dtos.CategoryDtos;
using AirbnbProject.Entitites;
using AirbnbProject.Services.Abstract;
using AirbnbProject.Settings;
using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AirbnbProject.Services.Concrete
{
    public class AmenityService : IAmenityService
    {
        private readonly IMongoCollection<Amenity> _amenityCollection;
        private readonly IMapper _mapper;

        public AmenityService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _amenityCollection = mongoDatabase.GetCollection<Amenity>(mongoDbSettings.Value.AmenityCollectionName);
            _mapper = mapper;
        }
        public async Task CreateAmenityAsync(CreateAmenityDto createAmenityDto)
        {
            var amenity = _mapper.Map<Amenity>(createAmenityDto);
            await _amenityCollection.InsertOneAsync(amenity);
        }

        public async Task DeleteAmenityAsync(string id)
        {
            await _amenityCollection.DeleteOneAsync(x => x.AmenityId == id);
        }

        public async Task<List<ResultAmenityDto>> GetAllAmenitiesAsync()
        {
            var amenities = await _amenityCollection.Find(_ => true).ToListAsync();
            return amenities.Select(_mapper.Map<ResultAmenityDto>).ToList();
        }
        

        public async Task<GetByIdAmenityDto> GetByIdAmenityAsync(string id)
        {
            var value = await _amenityCollection.Find(x => x.AmenityId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAmenityDto>(value);
        }

        public async Task UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto)
        {
            var value = _mapper.Map<Amenity>(updateAmenityDto);
            await _amenityCollection.ReplaceOneAsync(x => x.AmenityId == value.AmenityId, value);
        }
    }
}
