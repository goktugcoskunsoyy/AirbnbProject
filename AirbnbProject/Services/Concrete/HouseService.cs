using AirbnbProject.Dtos.HouseDtos;
using AirbnbProject.Entitites;
using AirbnbProject.Services.Abstract;
using AirbnbProject.Settings;
using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AirbnbProject.Services.Concrete
{
    public class HouseService : IHouseService
    {
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;

        public HouseService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _mapper = mapper;
        }

        public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
        {
            var house = _mapper.Map<House>(createHouseDto);
            await _houseCollection.InsertOneAsync(house);
        }

        public async Task DeleteHouseAsync(string id)
        {
            await _houseCollection.DeleteOneAsync(x=>x.HouseId==id);
        }

        public Task<List<ResultHouseDto>> GetAllHouseAsync()
        {
            throw new NotImplementedException();
        }

        public Task<GetByIdHouseDto> GetHouseByIdAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
            throw new NotImplementedException();
        }
    }
}
