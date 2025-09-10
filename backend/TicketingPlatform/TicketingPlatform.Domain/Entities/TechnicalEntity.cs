using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TicketingPlatform.Domain.Entities
{
    public class TechnicalEntity : UserEntity
    {

        [BsonElement("schedules")]
        public List<string> Schedules { get; set; } = new List<string>();

    }
}
