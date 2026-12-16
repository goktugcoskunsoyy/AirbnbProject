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
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMapper _mapper;

        public HouseService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _categoryCollection = mongoDatabase.GetCollection<Category>(mongoDbSettings.Value.CategoryCollectionName);
            _districtCollection = mongoDatabase.GetCollection<District>(mongoDbSettings.Value.DistrictCollectionName);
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

        public async Task<long> GetActiveHouseCountAsync()
        {
            return await _houseCollection.CountDocumentsAsync(x => x.IsActive == true);
        }

        public async Task<List<ResultHouseDto>> GetAllHouseAsync()
        {
            var values = await _houseCollection.Find(x=>true).ToListAsync();
            return _mapper.Map<List<ResultHouseDto>>(values);
        }

        public async Task<List<ResultHouseWithCategoryDistrictDto>> GetAllHousesWithCategoryDistrictAsync()
        {
            var houses = await _houseCollection.Find(x => true).ToListAsync();
            var categories = await _categoryCollection.Find(x => true).ToListAsync();
            var districts = await _districtCollection.Find(x => true).ToListAsync();

            var values = _mapper.Map<List<ResultHouseWithCategoryDistrictDto>>(houses);

            foreach (var item in values)
            {
                var category = categories.FirstOrDefault(x => x.CategoryId == item.CategoryId);
                var district = districts.FirstOrDefault(x => x.DistrictId == item.DistrictId);

                item.CategoryName = category?.CategoryName;
                item.DistrictName = district?.DistrictName;
            }

            return values;
        }

        public async Task<decimal> GetAveragePricePerNightAsync()
        {
            var values = await _houseCollection.Find(x => x.IsActive == true).ToListAsync();
            if (values.Count == 0) return 0;
            return Math.Round(values.Average(x => x.PricePerNight), 0);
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
