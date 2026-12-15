using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AirbnbProject.Entitites
{
    public class Amenity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string AmenityId { get; set; }
        public string AmenityName { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string GroupName { get; set; }
        public bool IsActive { get; set; }
    }
}
