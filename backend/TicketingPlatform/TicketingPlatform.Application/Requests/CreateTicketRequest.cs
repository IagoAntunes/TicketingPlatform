namespace TicketingPlatform.Application.Requests
{
    public class CreateTicketRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ServiceCategoryId { get; set; }

    }
}
