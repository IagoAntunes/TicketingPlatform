using MongoDB.Bson.Serialization.Attributes;

namespace TicketingPlatform.Domain.Dtos
{
    public class CreateTicketDto
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ServiceCategoryId { get; set; }
        public string UserId { get; set; }
        public string TechnicalId { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
