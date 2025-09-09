using MongoDB.Driver;
using System;

using TicketingPlatform.Domain.Entities;
using TicketingPlatform.Domain.Repository;

namespace TicketingPlatform.Infrastructure.Repository
{
    internal class RoleRepository : IRoleRepository
    {

        public readonly IMongoCollection<RoleEntity> _rolesCollection;

        public RoleRepository(MongoDbService mongoService)
        {
            _rolesCollection = mongoService.GetCollection<RoleEntity>("roles");
        }

        public async Task<RoleEntity> GetRoleById(string roleId)
        {
            var role = _rolesCollection.FindAsync(r => r.Id == roleId).Result.FirstOrDefault();
            return role;
        }

        public async Task<RoleEntity> GetRoleByName(string roleName)
        {
            var role = _rolesCollection.FindAsync(r => r.Name == roleName).Result.FirstOrDefault();
            return role;
        }
    }
}
