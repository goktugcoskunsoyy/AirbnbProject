namespace AirbnbProject.Dtos.ReviewDtos
{
    // Kategori puanları paneli için (veritabanında karşılığı yok, ReviewService hesaplar)
    public class ResultCategoryRatingDto
    {
        public string CategoryName { get; set; }

        public double AverageRating { get; set; }

        public int ReviewCount { get; set; }
    }
}
