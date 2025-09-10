using MongoDB.Bson.Serialization.Attributes;

namespace TicketingPlatform.Domain.Entities
{
    public class ServiceCategoryEntity
    {
        [BsonElement("id")]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string Id { get; set; }
        [BsonElement("name")]
        public string Name { get; set; }
        [BsonElement("price")]
        public double Price { get; set; }
        [BsonElement("status")]
        public bool Status { get; set; }
    }
}
