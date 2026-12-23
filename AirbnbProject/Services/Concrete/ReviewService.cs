using AirbnbProject.Controllers;
using AirbnbProject.Dtos.ReviewDtos;
using AirbnbProject.Entitites;
using AirbnbProject.Services.Abstract;
using AirbnbProject.Settings;
using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AirbnbProject.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMapper _mapper;

        public ReviewService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _reviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _districtCollection = mongoDatabase.GetCollection<District>(mongoDbSettings.Value.DistrictCollectionName);
            _categoryCollection = mongoDatabase.GetCollection<Category>(mongoDbSettings.Value.CategoryCollectionName);
            _mapper = mapper;
        }
        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var review = _mapper.Map<Review>(createReviewDto);
            await _reviewCollection.InsertOneAsync(review);
        }


        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var values = await _reviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUsersAsync()
        {
            var reviews = await _reviewCollection.Find(x => true).ToListAsync();

            var userIds = reviews.Select(x => x.AppUserId).Where(x => ObjectId.TryParse(x, out _)).Distinct().ToList();

            var users = await _appUserCollection.Find(x => userIds.Contains(x.AppUserId)).ToListAsync();
            var houses = await _houseCollection.Find(x => true).ToListAsync();

            var values = _mapper.Map<List<ResultReviewWithAppUsersDto>>(reviews);

            foreach (var item in values)
            {
                var user = users.FirstOrDefault(x => x.AppUserId == item.AppUserId);

                item.FirstName = user?.FirstName;
                item.LastName = user?.LastName;
                var house = houses.FirstOrDefault(x => x.HouseId == item.HouseId);
                item.HouseTitle = house?.Title;
            }

            return values;
        }


        public async Task<double> GetAverageRatingAsync()
        {
            var values = await _reviewCollection.Find(x => x.IsActive == true && x.Status == "Onaylandı").ToListAsync();
            if (values.Count == 0) return 0;
            return Math.Round(values.Average(x => x.Rating), 1);
        }

        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            var value= await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(value);
        }

        public async Task<long> GetHiddenReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => x.IsActive == false || x.Status == "Reddedildi");
        }

        public async Task<long> GetLast30DaysReviewCountAsync()
        {
            var lastDays= DateTime.Now.AddDays(-30);
            return await _reviewCollection.CountDocumentsAsync(x => x.CreatedDate >= lastDays);
        }

        public async Task<int> GetPositiveRateAsync()
        {
            var published = await _reviewCollection.CountDocumentsAsync(x => x.IsActive == true && x.Status == "Onaylandı");
            if (published == 0) return 0;

            var positive = await _reviewCollection.CountDocumentsAsync(x => x.IsActive == true && x.Status == "Onaylandı" && x.Rating >= 4);
            return (int)Math.Round(positive * 100.0 / published);
        }

        public async Task<long> GetPublishedReviewCountAsync()
        {
           return await _reviewCollection.CountDocumentsAsync(x => x.IsActive == true && x.Status == "Onaylandı");
        }

        public async Task<long> GetTotalReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => true);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value = _mapper.Map<Review>(updateReviewDto);
            await _reviewCollection.FindOneAndReplaceAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
        }

        public async Task<List<ResultTopRatedHouseDto>> GetTopRatedHousesAsync()
        {
            // Sadece yayındaki yorumlar puana dahil edilir
            var reviews = await _reviewCollection.Find(x => x.IsActive == true && x.Status == "Onaylandı").ToListAsync();
            var houses = await _houseCollection.Find(x => true).ToListAsync();
            var districts = await _districtCollection.Find(x => true).ToListAsync();

            var values = new List<ResultTopRatedHouseDto>();

            foreach (var house in houses)
            {
                // Bu eve yapılmış yorumlar
                var houseReviews = reviews.Where(x => x.HouseId == house.HouseId).ToList();
                if (houseReviews.Count == 0) continue;

                var district = districts.FirstOrDefault(x => x.DistrictId == house.DistrictId);

                values.Add(new ResultTopRatedHouseDto
                {
                    HouseId = house.HouseId,
                    HouseTitle = house.Title,
                    DistrictName = district?.DistrictName,
                    AverageRating = Math.Round(houseReviews.Average(x => x.Rating), 1),
                    ReviewCount = houseReviews.Count
                });
            }

            // Puanı en yüksek 5 ev; puan eşitse yorumu çok olan önde
            return values.OrderByDescending(x => x.AverageRating).ThenByDescending(x => x.ReviewCount).Take(5).ToList();
        }

        public async Task<List<ResultCategoryRatingDto>> GetCategoryRatingsAsync()
        {
            var reviews = await _reviewCollection.Find(x => x.IsActive == true && x.Status == "Onaylandı").ToListAsync();
            var houses = await _houseCollection.Find(x => true).ToListAsync();
            var categories = await _categoryCollection.Find(x => true).ToListAsync();

            var values = new List<ResultCategoryRatingDto>();

            foreach (var category in categories)
            {
                // Bu kategorideki evlerin Id'leri
                var houseIds = houses.Where(x => x.CategoryId == category.CategoryId).Select(x => x.HouseId).ToList();

                // Bu evlere yapılmış yorumlar
                var categoryReviews = reviews.Where(x => houseIds.Contains(x.HouseId)).ToList();
                if (categoryReviews.Count == 0) continue;

                values.Add(new ResultCategoryRatingDto
                {
                    CategoryName = category.CategoryName,
                    AverageRating = Math.Round(categoryReviews.Average(x => x.Rating), 1),
                    ReviewCount = categoryReviews.Count
                });
            }

            return values.OrderByDescending(x => x.AverageRating).ToList();
        }
    }
}
