using TicketingPlatform.Domain.Entities;

namespace TicketingPlatform.Domain.Repository
{
    public interface IAuthRepository
    {
        public Task Register(UserEntity user);
        public Task RegisterTechnical(TechnicalEntity technical);
        public Task<UserEntity?> Login(string email, string password);
        public Task<List<UserEntity>> GetUsersByRole(string roleId);
        public Task<List<TechnicalEntity>> GetTechnicals(string roleId);
        public Task<TechnicalEntity> GetTechnicianById(string technicianId);
        public Task<List<TechnicalEntity>> GetTechniciansByIds(List<string> technicalIds);
        public Task<List<UserEntity>> GetClientsByIds(List<string> clientsIds);
        public Task<bool> DeleteUser(string userId);
        public Task<bool> DeleteTechnical(string technicalId);

    }
}
