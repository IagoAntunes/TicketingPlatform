using AutoMapper;
using TicketingPlatform.Application.Requests;
using TicketingPlatform.Domain.Dtos;

namespace TicketingPlatform.Application.Mapping
{
    public class RequestToDtoMapper : Profile
    {
        public RequestToDtoMapper()
        {
            CreateMap<RegisterUserRequest, RegisterUserDto>();
            CreateMap<CreateTicketRequest, CreateTicketDto>();
        }
    }
}
