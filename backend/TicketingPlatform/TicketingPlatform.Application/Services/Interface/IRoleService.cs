using TicketingPlatform.Core.Utils;
using TicketingPlatform.Domain.Entities;

namespace TicketingPlatform.Application.Services.Interface
{
    internal interface IRoleService
    {
        public Task<ResultOfT<RoleEntity>> GetRoleByName(string roleName);
    }
}
