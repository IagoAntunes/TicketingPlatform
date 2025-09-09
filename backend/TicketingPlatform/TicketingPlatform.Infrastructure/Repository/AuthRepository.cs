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

        public async Task<UserEntity?> Login(string email, string password)
        {
            var user = await _usersCollection.Find(u => u.Email == email).FirstOrDefaultAsync();

            if (user == null)
                return null;

            bool senhaValida = BCrypt.Net.BCrypt.Verify(password, user.Password);
            return user;
        }

        public async Task Register(UserEntity user)
        {
            await _usersCollection.InsertOneAsync(user);
        }
    }
}
