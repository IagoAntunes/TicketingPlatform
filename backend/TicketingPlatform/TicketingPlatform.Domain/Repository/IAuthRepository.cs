using TicketingPlatform.Domain.Entities;

namespace TicketingPlatform.Domain.Repository
{
    public interface IAuthRepository
    {
        public Task Register(UserEntity user);
        public Task<UserEntity?> Login(string email, string password);

    }
}
