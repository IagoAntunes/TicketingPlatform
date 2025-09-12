
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Data;
using TicketingPlatform.Application.Requests;
using TicketingPlatform.Application.Services.Interface;
using TicketingPlatform.Core.Utils;
using TicketingPlatform.Domain.Dtos;
using TicketingPlatform.Domain.Entities;
using TicketingPlatform.Domain.Repository;

namespace TicketingPlatform.Application.Services.Implementation
{
    internal class AuthService : IAuthService
    {
        private readonly IMapper mapper;
        private readonly IAuthRepository repository;
        private readonly IRoleRepository roleRepository;
        private readonly IJwtService jwtService;

        public AuthService(
            IMapper mapper,
            IAuthRepository repository,
            IRoleRepository roleRepository,
            IJwtService jwtService
            )
        {
            this.mapper = mapper;
            this.repository = repository;
            this.roleRepository = roleRepository;
            this.jwtService = jwtService;
        }

        public async Task<ResultBase> DeleteClient(string userId)
        {
            var isDeleted = await repository.DeleteUser(userId);

            if (isDeleted)
            {
                return ResultBase.Success();
            }
            else
            {
                return ResultBase.Failure(new Error("failure-delete-user", "Could not delete user", 400));
            }
        }

        public async Task<ResultBase> DeleteTechnical(string technicalId)
        {
            var isDeleted = await repository.DeleteTechnical(technicalId);

            if (isDeleted)
            {
                return ResultBase.Success();
            }
            else
            {
                return ResultBase.Failure(new Error("failure-delete-user", "Could not delete user", 400));
            }
        }

        public async Task<ResultOfT<List<UserDto>>> GetClients()
        {
            var clientRole = await roleRepository.GetRoleByName("CLIENT");
            var users = await repository.GetUsersByRole(clientRole.Id);

            var usersDto = mapper.Map<List<UserDto>>(users);

            return ResultOfT<List<UserDto>>.Success(usersDto);  
        }

        public async Task<ResultOfT<List<UserDto>>> GetClientsByIds(List<string> clientsIds)
        {
            var clients = await repository.GetClientsByIds(clientsIds);
            var clientsDto = mapper.Map<List<UserDto>>(clients);
            return ResultOfT<List<UserDto>>.Success(clientsDto);
        }

        public async Task<ResultOfT<TechnicalDto>> GetTechnicianById(string technicianId)
        {
            var technician = await repository.GetTechnicianById(technicianId);
            var technicianDto = mapper.Map<TechnicalDto>(technician);
            return ResultOfT<TechnicalDto>.Success(technicianDto);
        }

        public async Task<ResultOfT<List<TechnicalDto>>> GetTechnicians()
        {
            var technicalRole = await roleRepository.GetRoleByName("TECHNICAL");
            var technicals = await repository.GetTechnicals(technicalRole.Id);

            var technicalsDto = mapper.Map<List<TechnicalDto>>(technicals);

            return ResultOfT<List<TechnicalDto>>.Success(technicalsDto);
        }

        public async Task<ResultOfT<List<TechnicalDto>>> GetTechniciansByIds(List<string> technicalIds)
        {
            var technicians = await repository.GetTechniciansByIds(technicalIds);
            var techniciansDto = mapper.Map<List<TechnicalDto>>(technicians);
            return ResultOfT<List<TechnicalDto>>.Success(techniciansDto);
        }

        public async Task<ResultOfT<TokenResult>> Login(LoginUserRequest request)
        {
            var user = await repository.Login(request.Email, request.Password);
            if (user != null)
            {
                bool validPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
                if (validPassword)
                {
                    var userRole  = await roleRepository.GetRoleById(user.RoleId);
                    var roles = new List<string> { userRole.Name };
                    var token = jwtService.GenerateToken(user.Id, request.Email, roles);

                    return ResultOfT<TokenResult>.Success(new TokenResult(token));
                }
            }
            return ResultOfT<TokenResult>.Failure(new Error("failure-login","", 401));
        }

        public async Task<ResultBase> Register(RegisterUserRequest request)
        {
            var registerUserDto = mapper.Map<RegisterUserDto>(request);
            var userEntity = mapper.Map<UserEntity>(registerUserDto);

            userEntity.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var role = await roleRepository.GetRoleByName(request.Role);
            userEntity.RoleId = role.Id;
            await repository.Register(userEntity);

            return ResultBase.Success();
        }

        public async Task<ResultBase> RegisterTechnical(RegisterTechnicalRequest request)
        {
            var registerTechnicalDto = mapper.Map<RegisterTechnicalDto>(request);
            var technicalEntity = mapper.Map<TechnicalEntity>(registerTechnicalDto);

            technicalEntity.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var role = await roleRepository.GetRoleByName(request.Role);
            technicalEntity.RoleId = role.Id;
            await repository.Register(technicalEntity);

            return ResultBase.Success();
        }
    }
}
