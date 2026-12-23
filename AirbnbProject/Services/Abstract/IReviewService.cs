using AirbnbProject.Controllers;
using AirbnbProject.Dtos.ReviewDtos;

namespace AirbnbProject.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();
        Task<GetByIdReviewDto> GetByIdReviewAsync(string id);
        Task CreateReviewAsync(CreateReviewDto createReviewDto);
        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);
        Task DeleteReviewAsync(string id);
        Task<Double> GetAverageRatingAsync();
        Task<long> GetPublishedReviewCountAsync();
        Task<long> GetTotalReviewCountAsync();
        Task<long> GetLast30DaysReviewCountAsync();
        Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUsersAsync();
        Task<long> GetHiddenReviewCountAsync();
        Task<int> GetPositiveRateAsync();
        Task<List<ResultTopRatedHouseDto>> GetTopRatedHousesAsync();
        Task<List<ResultCategoryRatingDto>> GetCategoryRatingsAsync();
    }
}
