namespace AirbnbProject.Dtos.ReviewDtos
{
    // En beğenilen konaklamalar paneli için (veritabanında karşılığı yok, ReviewService hesaplar)
    public class ResultTopRatedHouseDto
    {
        public string HouseId { get; set; }

        public string HouseTitle { get; set; }

        public string DistrictName { get; set; }

        public double AverageRating { get; set; }

        public int ReviewCount { get; set; }
    }
}
