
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
    }
}
