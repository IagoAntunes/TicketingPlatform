using MongoDB.Bson;
using MongoDB.Driver;
using TicketingPlatform.Domain.Entities;
using TicketingPlatform.Domain.Repository;

namespace TicketingPlatform.Infrastructure.Repository
{
    internal class AuthRepository : IAuthRepository
    {

        public readonly IMongoCollection<UserEntity> _usersCollection;

        public AuthRepository(
            MongoDbService mongoService
        )
        {
            _usersCollection = mongoService.GetCollection<UserEntity>("users");
        }

        public async Task<bool> DeleteTechnical(string technicalId)
        {
            try
            {
                await _usersCollection.DeleteOneAsync(u => u.Id == technicalId);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteUser(string userId)
        {
            try
            {
                await _usersCollection.DeleteOneAsync(u => u.Id == userId);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<UserEntity>> GetClientsByIds(List<string> clientsIds)
        {
            var filter = Builders<UserEntity>.Filter.In(t => t.Id, clientsIds);

            var clients = await _usersCollection.Find(filter).ToListAsync();

            return clients;
        }

        public async Task<List<TechnicalEntity>> GetTechnicals(string roleId)
        {
            var technicalCollection = _usersCollection.Database.GetCollection<TechnicalEntity>(_usersCollection.CollectionNamespace.CollectionName);

            var technicals = await technicalCollection.Find(t => t.RoleId == roleId).ToListAsync();
            return technicals;
        }

        public async Task<TechnicalEntity> GetTechnicianById(string technicianId)
        {
            var technicalCollection = _usersCollection.Database.GetCollection<TechnicalEntity>(_usersCollection.CollectionNamespace.CollectionName);
            var technical = await technicalCollection.Find(t => t.Email == t.Id).FirstOrDefaultAsync();

            return technical;
        }

        public async Task<List<TechnicalEntity>> GetTechniciansByIds(List<string> technicalIds)
        {
            var technicalCollection = _usersCollection
                .Database
                .GetCollection<TechnicalEntity>(_usersCollection.CollectionNamespace.CollectionName);

            var filter = Builders<TechnicalEntity>.Filter.In(t => t.Id, technicalIds);

            var technicians = await technicalCollection.Find(filter).ToListAsync();

            return technicians;
        }


        public async Task<List<UserEntity>> GetUsersByRole(string roleId)
        {
            var users = await _usersCollection.Find(u => u.RoleId == roleId).ToListAsync();

            return users;
        }

        public async Task<UserEntity?> Login(string email, string password)
        {
            var bsonCollection = _usersCollection.Database.GetCollection<BsonDocument>(_usersCollection.CollectionNamespace.CollectionName);
            var bsonUser = await bsonCollection.Find(Builders<BsonDocument>.Filter.Eq("email", email)).FirstOrDefaultAsync();

            if (bsonUser == null)
                return null;

            if (bsonUser.Contains("_t") && bsonUser["_t"].AsString == "TechnicalEntity")
            {
                var technicalCollection = _usersCollection.Database.GetCollection<TechnicalEntity>(_usersCollection.CollectionNamespace.CollectionName);
                var technical = await technicalCollection.Find(t => t.Email == email).FirstOrDefaultAsync();
                if (technical == null) return null;
                bool senhaValida = BCrypt.Net.BCrypt.Verify(password, technical.Password);
                return senhaValida ? technical : null;
            }
            else
            {
                var userCollection = _usersCollection.Database.GetCollection<UserEntity>(_usersCollection.CollectionNamespace.CollectionName);
                var user = await userCollection.Find(u => u.Email == email).FirstOrDefaultAsync();
                if (user == null) return null;
                bool senhaValida = BCrypt.Net.BCrypt.Verify(password, user.Password);
                return senhaValida ? user : null;
            }
        }

        public async Task Register(UserEntity user)
        {
            await _usersCollection.InsertOneAsync(user);
        }

        public async Task RegisterTechnical(TechnicalEntity technical)
        {
            await _usersCollection.InsertOneAsync(technical);
        }
    }
}
