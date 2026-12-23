namespace AirbnbProject.Dtos.AppUserDtos
{
    public class ResultAppUserWithStatisticsDto
    {
        public string AppUserId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Country { get; set; }

        public string PhoneNumber { get; set; }

        public string ProfileImageUrl { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool IsActive { get; set; }

        // Aşağıdakiler veritabanında yok; AppUserService rezervasyonlardan hesaplar
        public int ReservationCount { get; set; }

        public decimal TotalSpent { get; set; }

        public DateTime? LastStayDate { get; set; }

        public string Segment { get; set; }
    }
}
