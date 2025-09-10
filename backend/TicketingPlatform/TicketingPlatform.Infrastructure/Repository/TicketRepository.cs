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

        public async Task<List<TicketEntity>> GetAll(string userId)
        {
            var tickets = await _ticketsCollections.Find(t => t.UserId == userId).ToListAsync();

            return tickets;
        }
    }
}
