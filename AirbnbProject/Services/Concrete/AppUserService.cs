using AirbnbProject.Dtos.AppUserDtos;
using AirbnbProject.Dtos.CategoryDtos;
using AirbnbProject.Entitites;
using AirbnbProject.Services.Abstract;
using AirbnbProject.Settings;
using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AirbnbProject.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMapper _mapper;
        public AppUserService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
            _mapper = mapper;
        }
        public async Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
           var value = _mapper.Map<AppUser>(createAppUserDto);
            await _appUserCollection.InsertOneAsync(value);
        }

        public async Task DeleteAppUserAsync(string id)
        {
            await _appUserCollection.DeleteOneAsync(x => x.AppUserId == id);
        }

        public async Task<List<ResultAppUserDto>> GetAllAppUserAsync()
        {
            var values = await _appUserCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultAppUserDto>>(values);
        }

        public async Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id)
        {
            var value = await _appUserCollection.Find(x => x.AppUserId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAppUserDto>(value);
        }

        public async Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto)
        {
            var value = _mapper.Map<AppUser>(updateAppUserDto);
            await _appUserCollection.ReplaceOneAsync(x => x.AppUserId == value.AppUserId, value);
        }

        public async Task<List<ResultAppUserWithStatisticsDto>> GetAllAppUsersWithStatisticsAsync()
        {
            var users = await _appUserCollection.Find(x => true).ToListAsync();
            // İptal edilen rezervasyonlar sayıya ve harcamaya dahil edilmez
            var reservations = await _reservationCollection.Find(x => x.ReservationStatus != "Cancelled").ToListAsync();

            var values = _mapper.Map<List<ResultAppUserWithStatisticsDto>>(users);

            foreach (var item in values)
            {
                // Bu müşterinin rezervasyonları
                var userReservations = reservations.Where(x => x.AppUserId == item.AppUserId).ToList();
                // Girişi bugüne kadar yapılmış olanlar (ileri tarihli rezervasyon "son konaklama" sayılmaz)
                var pastStays = userReservations.Where(x => x.CheckInDate <= DateTime.Today).ToList();

                item.ReservationCount = userReservations.Count;
                item.TotalSpent = userReservations.Sum(x => x.TotalPrice);
                item.LastStayDate = pastStays.Count == 0 ? null : pastStays.Max(x => x.CheckInDate);

                // Dinamik segment: veritabanında tutulmaz, her listelemede yeniden hesaplanır
                if (item.TotalSpent >= 3000) item.Segment = "VIP";
                else if (item.ReservationCount >= 2) item.Segment = "Düzenli";
                else item.Segment = "Yeni";
            }

            return values;
        }
    }
}
