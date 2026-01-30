using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketingPlatform.Domain.Entities;
using TicketingPlatform.Domain.Repository;

namespace TicketingPlatform.Infrastructure.Repository
{
    public class TicketRepository : ITicketRepository
    {
        public readonly IMongoCollection<TicketEntity> _ticketsCollections;
        public readonly IMongoCollection<UserEntity> _usersCollection;

        public TicketRepository(MongoDbService mongoService)
        {
            _ticketsCollections = mongoService.GetCollection<TicketEntity>("tickets");
        }

        public async Task<TicketEntity> CreateTicket(TicketEntity ticket)
        {
            await _ticketsCollections.InsertOneAsync(ticket);

            return ticket;
        }

        public async Task<List<TicketEntity>> GetClientTickets(string userId)
        {
            var tickets = await _ticketsCollections.Find(t => t.UserId == userId).ToListAsync();

            return tickets;
        }

        public async Task<List<TicketEntity>> GetTicketsAdmin()
        {
            var tickets = await _ticketsCollections.Find(Builders<TicketEntity>.Filter.Empty).ToListAsync();

            return tickets;
        }

        public async Task<List<TicketEntity>> GetTicketsFromTechnician(string technicianId)
        {
            var tickets = await _ticketsCollections.Find(t => t.TechnicalId == technicianId).ToListAsync();

            return tickets;
        }

        public async Task<bool> UpdateTicketStatus(string status, string ticketId, string userId)
        {
            try
            {
                var ticket = await _ticketsCollections.Find(t => t.Id == ticketId && t.TechnicalId == userId).FirstOrDefaultAsync();
                if (ticket != null)
                {
                    ticket.Status = status;
                    ticket.UpdatedAt = DateTime.Now;
                    var updateResult = await _ticketsCollections.ReplaceOneAsync(t => t.Id == ticketId, ticket);
                    if (updateResult.MatchedCount.Equals(1))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
