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

        public async Task<List<ResultHouseDto>> GetAllHouseAsync()
        {
            var values = await _houseCollection.Find(x=>true).ToListAsync();
            return _mapper.Map<List<ResultHouseDto>>(values);
        }

        public async Task<GetByIdHouseDto> GetHouseByIdAsync(string id)
        {
            var value = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdHouseDto>(value);
        }

        public async Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
            var value = _mapper.Map<House>(updateHouseDto);
            await _houseCollection.ReplaceOneAsync(x => x.HouseId == value.HouseId, value);
        }
    }
}
