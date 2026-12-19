using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AirbnbProject.Entitites
{
    public class Reservation
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]

        public string ReservationId { get; set; }

        public string HouseId { get; set; }

        public string AppUserId { get; set; }

        [BsonDateTimeOptions(DateOnly = true)]
        public DateTime CheckInDate { get; set; }

        [BsonDateTimeOptions(DateOnly = true)]
        public DateTime CheckOutDate { get; set; }

        public int GuestCount { get; set; }

        public decimal TotalPrice { get; set; }
        public decimal PricePerNight { get; set; }

        public string ReservationStatus { get; set; } = "Pending";
        public string PaymentStatus { get; set; } = "Pending";

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    }
}
