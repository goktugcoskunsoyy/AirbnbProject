namespace AirbnbProject.Dtos.ReservationDtos
{
    public class ResultReservationWithHouseAppUserDto
    {
        public string ReservationId { get; set; }

        public string HouseId { get; set; }

        public string AppUserId { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int GuestCount { get; set; }

        public decimal TotalPrice { get; set; }
        public decimal PricePerNight { get; set; }

        public string ReservationStatus { get; set; }
        public string PaymentStatus { get; set; }

        public DateTime CreatedDate { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string HouseTitle { get; set; }
    }
}
