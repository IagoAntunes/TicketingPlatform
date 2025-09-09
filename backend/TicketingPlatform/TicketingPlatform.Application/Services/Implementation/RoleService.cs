using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketingPlatform.Application.Services.Interface;
using TicketingPlatform.Core.Utils;
using TicketingPlatform.Domain.Entities;
using TicketingPlatform.Domain.Repository;

namespace TicketingPlatform.Application.Services.Implementation
{
    internal class RoleService : IRoleService
    {
        private readonly IRoleRepository roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            this.roleRepository = roleRepository;
        }

        public async Task<ResultOfT<RoleEntity>> GetRoleByName(string roleName)
        {
            var result = await roleRepository.GetRoleByName(roleName);

            return ResultOfT<RoleEntity>.Success(result);
        }
    }
}
