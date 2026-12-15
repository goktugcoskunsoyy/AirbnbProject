using AirbnbProject.Dtos.CategoryDtos;
using AirbnbProject.Dtos.DistrictDtos;
using AirbnbProject.Entitites;
using AirbnbProject.Services.Abstract;
using AirbnbProject.Settings;
using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AirbnbProject.Services.Concrete
{
    public class DistrictService : IDistrictService
    {
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMapper _mapper;

        public DistrictService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _districtCollection = mongoDatabase.GetCollection<District>(mongoDbSettings.Value.DistrictCollectionName);
            _mapper = mapper;
        }
        public async Task CreateDistrictAsync(CreateDistrictDto createDistrictDto)
        {
            var district = _mapper.Map<District>(createDistrictDto);
            await _districtCollection.InsertOneAsync(district);

        }

        public async Task DeleteDistrictAsync(string id)
        {
            await _districtCollection.DeleteOneAsync(x => x.DistrictId == id);
        }

        public async Task<long> GetActiveDistrictCountAsync()
        {
            return await _districtCollection.CountDocumentsAsync(x => x.IsActive == true);
        }

        public async Task<List<ResultDistrictDto>> GetAllDistrictsAsync()
        {
            var values = await _districtCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultDistrictDto>>(values);
        }

        public async Task<GetByIdDistrictDto> GetByIdDistrictAsync(string id)
        {
            var value = await _districtCollection.Find(x => x.DistrictId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdDistrictDto>(value);
        }

        public async Task<long> GetFeaturedDistrictCountAsync()
        {
            return await _districtCollection.CountDocumentsAsync(x => x.IsFeatured == true);
        }

        public async Task<long> GetPassiveDistrictCountAsync()
        {
            return await _districtCollection.CountDocumentsAsync(x => x.IsActive == false);
        }

        public async Task<long> GetTotalDistrictCountAsync()
        {
            return await _districtCollection.CountDocumentsAsync(x => true);
        }

        public async Task UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto)
        {
            var value = _mapper.Map<District>(updateDistrictDto);
            await _districtCollection.ReplaceOneAsync(x => x.DistrictId == value.DistrictId, value);
        }

        public async Task<string> GetFeaturedDistrictNamesAsync()
        {
            var values = await _districtCollection.Find(x => x.IsFeatured == true).ToListAsync();
            return string.Join(", ", values.Select(x => x.DistrictName));
        }
    }
}
