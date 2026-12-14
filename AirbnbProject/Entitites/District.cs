using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AirbnbProject.Entitites
{
    public class District
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string Tagline { get; set; }
        public string Description { get; set; }
        public string Transit { get; set; }
        public double DistanceKm { get; set; }
        public List<string> Tags { get; set; } = new();
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string Color { get; set; }
        public int SortOrder { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
