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
        private readonly IMapper _mapper;
        public AppUserService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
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
    }
}
