using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AirbnbProject.Entitites
{
    public class Category
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]

        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public bool IsActive { get; set; } 
    }
}
