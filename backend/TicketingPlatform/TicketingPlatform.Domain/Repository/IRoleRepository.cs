using TicketingPlatform.Domain.Entities;

namespace TicketingPlatform.Domain.Repository
{
    public interface IRoleRepository
    {
        public Task<RoleEntity> GetRoleByName(string roleName);
        public Task<RoleEntity> GetRoleById(string roleId);
    }
}
