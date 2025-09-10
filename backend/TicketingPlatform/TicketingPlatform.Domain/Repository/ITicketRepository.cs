using TicketingPlatform.Domain.Entities;

namespace TicketingPlatform.Domain.Repository
{
    public interface ITicketRepository
    {
        public Task<List<TicketEntity>> GetAll(string userId);
        public Task<TicketEntity> CreateTicket(TicketEntity ticket);
    }
}
