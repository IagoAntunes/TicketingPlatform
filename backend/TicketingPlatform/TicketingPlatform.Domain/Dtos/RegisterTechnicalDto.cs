namespace TicketingPlatform.Domain.Dtos
{
    public class RegisterTechnicalDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public List<string> Schedules { get; set; }
    }
}
