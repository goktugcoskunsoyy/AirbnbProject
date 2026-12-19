namespace AirbnbProject.Dtos.ReservationDtos
{
    public class CreateReservationDto
    {
        public string HouseId { get; set; }
        public string AppUserId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int GuestCount { get; set; }
    }
}
