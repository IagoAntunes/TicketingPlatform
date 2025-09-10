namespace TicketingPlatform.Application.Requests
{
    public class UpdateTicketStatusRequest
    {
        public string TicketId { get; set; }
        public string Status { get; set; }
    }
}
