using TicketingPlatform.Domain.Entities;

namespace TicketingPlatform.Domain.Repository
{
    public interface ITicketRepository
    {
        public Task<List<TicketEntity>> GetClientTickets(string userId);
        public Task<List<TicketEntity>> GetTicketsFromTechnician(string technicianId);
        public Task<List<TicketEntity>> GetTicketsAdmin();
        public Task<TicketEntity> CreateTicket(TicketEntity ticket);
        public Task<bool> UpdateTicketStatus(string status, string ticketId, string userId);
    }
}
