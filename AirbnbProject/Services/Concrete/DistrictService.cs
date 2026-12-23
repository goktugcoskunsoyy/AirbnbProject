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
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMapper _mapper;

        public DistrictService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _districtCollection = mongoDatabase.GetCollection<District>(mongoDbSettings.Value.DistrictCollectionName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
            _reviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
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

        public async Task<List<ResultDistrictWithStatisticsDto>> GetAllDistrictsWithStatisticsAsync()
        {
            var districts = await _districtCollection.Find(x => true).ToListAsync();
            var houses = await _houseCollection.Find(x => true).ToListAsync();
            // İptal edilen rezervasyonlar sayıya ve gelire dahil edilmez
            var reservations = await _reservationCollection.Find(x => x.ReservationStatus != "Cancelled").ToListAsync();
            // Sadece yayındaki yorumlar puana dahil edilir
            var reviews = await _reviewCollection.Find(x => x.IsActive == true && x.Status == "Onaylandı").ToListAsync();

            var values = _mapper.Map<List<ResultDistrictWithStatisticsDto>>(districts);

            foreach (var item in values)
            {
                // Bu bölgedeki evler ve Id'leri
                var districtHouses = houses.Where(x => x.DistrictId == item.DistrictId).ToList();
                var houseIds = districtHouses.Select(x => x.HouseId).ToList();
                var activeHouses = districtHouses.Where(x => x.IsActive == true).ToList();

                // Bu evlere ait rezervasyonlar ve yorumlar
                var districtReservations = reservations.Where(x => houseIds.Contains(x.HouseId)).ToList();
                var districtReviews = reviews.Where(x => houseIds.Contains(x.HouseId)).ToList();

                item.HouseCount = activeHouses.Count;
                item.AveragePrice = activeHouses.Count == 0 ? 0 : Math.Round(activeHouses.Average(x => x.PricePerNight), 0);
                item.ReservationCount = districtReservations.Count;
                item.TotalRevenue = districtReservations.Sum(x => x.TotalPrice);
                item.ReviewCount = districtReviews.Count;
                item.AverageRating = districtReviews.Count == 0 ? 0 : Math.Round(districtReviews.Average(x => x.Rating), 1);
            }

            return values;
        }

        public async Task<ResultDistrictWithStatisticsDto> GetTopEarningDistrictAsync()
        {
            var values = await GetAllDistrictsWithStatisticsAsync();
            return values.OrderByDescending(x => x.TotalRevenue).FirstOrDefault();
        }
    }
}
