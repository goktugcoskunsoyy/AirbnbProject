namespace AirbnbProject.Dtos.DistrictDtos
{
    public class ResultDistrictWithStatisticsDto
    {
        public string DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string Tagline { get; set; }
        public string Description { get; set; }
        public string Transit { get; set; }
        public double DistanceKm { get; set; }
        public List<string> Tags { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string Color { get; set; }
        public int SortOrder { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        // Aşağıdakiler veritabanında yok; DistrictService evlerden, rezervasyonlardan ve yorumlardan hesaplar
        public int HouseCount { get; set; }
        public decimal AveragePrice { get; set; }
        public int ReservationCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }
}
