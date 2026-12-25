using AirbnbProject.Dtos.CityDtos;
using AirbnbProject.Dtos.ReservationDtos;
using AirbnbProject.Entitites;
using AirbnbProject.Services.Abstract;
using AirbnbProject.Settings;
using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AirbnbProject.Services.Concrete
{
    public class ReservationService : IReservationService
    {
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMapper _mapper;

        public ReservationService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mangoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _reservationCollection = mangoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
            _houseCollection = mangoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _appUserCollection = mangoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _mapper = mapper;
        }
        public async Task<string> CreateReservationAsync(CreateReservationDto createReservationDto)
        {
            var reservation = _mapper.Map<Reservation>(createReservationDto);
            var house = await _houseCollection.Find(x => x.HouseId == reservation.HouseId).FirstOrDefaultAsync();
            if (house == null) return "Seçilen ev bulunamadı.";
            if (reservation.GuestCount > house.GuestCapacity) return "Kişi sayısı evin kapasitesini aşıyor.";
            var nights = (reservation.CheckOutDate - reservation.CheckInDate).Days;
            if (nights <= 0) return "Çıkış tarihi giriş tarihinden sonra olmalı.";
            var conflictCount = await _reservationCollection.CountDocumentsAsync(x => x.HouseId == reservation.HouseId && x.ReservationStatus != "Cancelled" && x.CheckInDate < reservation.CheckOutDate && x.CheckOutDate > reservation.CheckInDate);
            if (conflictCount > 0) return "Ev bu tarihlerde dolu.";
            reservation.PricePerNight = house.PricePerNight;
            reservation.TotalPrice = nights * house.PricePerNight;
            await _reservationCollection.InsertOneAsync(reservation);
            return "";
        }

        public async Task DeleteReservationAsync(string id)
        {
            await _reservationCollection.DeleteOneAsync(x => x.ReservationId == id);
        }

        public async Task<List<ResultReservationDto>> GetAllReservationsAsync()
        {
            var values = await _reservationCollection.Find(reservation => true).ToListAsync();
            return _mapper.Map<List<ResultReservationDto>>(values);
        }

        public async Task<List<ResultReservationWithHouseAppUserDto>> GetAllReservationWithHouseAppUserAsync()
        {
            var reservations = await _reservationCollection.Find(x => true).ToListAsync();
            var houses = await _houseCollection.Find(x => true).ToListAsync();
            var appUsers = await _appUserCollection.Find(x => true).ToListAsync();

            var values = _mapper.Map<List<ResultReservationWithHouseAppUserDto>>(reservations);

            foreach (var item in values)
            {
                var house = houses.FirstOrDefault(x => x.HouseId == item.HouseId);
                var appUser = appUsers.FirstOrDefault(x => x.AppUserId == item.AppUserId);

                item.HouseTitle = house?.Title;
                item.FirstName = appUser?.FirstName;
                item.LastName = appUser?.LastName;
                item.PhoneNumber = appUser?.PhoneNumber;
            }

            return values;
        }

        public async Task<GetByIdReservationDto> GetByIdReservationAsync(string id)
        {
            var value = await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReservationDto>(value);
        }

        public async Task<List<ResultReservationWithHouseAppUserDto>> GetStayingTonightAsync()
        {
            var values = await GetAllReservationWithHouseAppUserAsync();
            return values.Where(x => x.ReservationStatus != "Cancelled" && x.CheckInDate <= DateTime.Today && x.CheckOutDate > DateTime.Today).ToList();
        }

        public async Task<List<ResultReservationWithHouseAppUserDto>> GetTodayCheckInsAsync()
        {
            var values = await GetAllReservationWithHouseAppUserAsync();
            return values.Where(x => x.ReservationStatus != "Cancelled" && x.CheckInDate == DateTime.Today).ToList();
        }

        public async Task<List<ResultReservationWithHouseAppUserDto>> GetTodayCheckOutAsync()
        {
            var values = await GetAllReservationWithHouseAppUserAsync();
            return values.Where(x => x.ReservationStatus != "Cancelled" && x.CheckOutDate == DateTime.Today).ToList();
        }

        public async Task<List<ResultReservationWithHouseAppUserDto>> GetUpcomingCheckInAsync()
        {
            var values = await GetAllReservationWithHouseAppUserAsync();
            return values.Where(x => x.ReservationStatus != "Cancelled" && x.CheckInDate > DateTime.Today && x.CheckInDate <= DateTime.Today.AddDays(7)).ToList();
        }

        public async Task<string> UpdateReservationAsync(UpdateReservationDto updateReservationDto)
        {
            var reservation = _mapper.Map<Reservation>(updateReservationDto);

            // Kayıtlı hali (eski fiyat ve oluşturulma tarihi burada)
            var oldReservation = await _reservationCollection.Find(x => x.ReservationId == reservation.ReservationId).FirstOrDefaultAsync();
            if (oldReservation == null) return "Rezervasyon bulunamadı.";

            // Kontroller
            var house = await _houseCollection.Find(x => x.HouseId == reservation.HouseId).FirstOrDefaultAsync();
            if (house != null && reservation.GuestCount > house.GuestCapacity) return "Kişi sayısı evin kapasitesini aşıyor.";
            var nights = (reservation.CheckOutDate - reservation.CheckInDate).Days;
            if (nights <= 0) return "Çıkış tarihi giriş tarihinden sonra olmalı.";
            var conflictCount = await _reservationCollection.CountDocumentsAsync(x => x.ReservationId != reservation.ReservationId && x.HouseId == reservation.HouseId && x.ReservationStatus != "Cancelled" && x.CheckInDate < reservation.CheckOutDate && x.CheckOutDate > reservation.CheckInDate);
            if (conflictCount > 0 && reservation.ReservationStatus != "Cancelled") return "Ev bu tarihlerde dolu.";

            // Eski kayıttan gelenler ve hesap
            reservation.CreatedDate = oldReservation.CreatedDate;
            reservation.PricePerNight = oldReservation.PricePerNight;
            reservation.TotalPrice = nights * oldReservation.PricePerNight;

            // Kayıt
            await _reservationCollection.ReplaceOneAsync(x => x.ReservationId == reservation.ReservationId, reservation);
            return "";
        }
        public async Task<List<ResultReservationWithHouseAppUserDto>> GetReservationsByMonthAsync(int year, int month)
        {
            var monthStart = new DateTime(year, month, 1);
            var monthEnd = monthStart.AddMonths(1);

            var values = await GetAllReservationWithHouseAppUserAsync();
            return values.Where(x => x.ReservationStatus != "Cancelled" && x.CheckInDate < monthEnd && x.CheckOutDate >= monthStart).ToList();
        }
    }
}
