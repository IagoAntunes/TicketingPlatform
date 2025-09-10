using AutoMapper;
using TicketingPlatform.Domain.Dtos;
using TicketingPlatform.Domain.Entities;

namespace TicketingPlatform.Application.Mapping
{
    public class EntityToDtoMapper : Profile
    {
        public EntityToDtoMapper()
        {
            CreateMap<RegisterUserDto, UserEntity>();
            CreateMap<CreateTicketDto, TicketEntity>();
            CreateMap<TicketDto, TicketEntity>().ReverseMap();
            CreateMap<ServiceCategoryDto, ServiceCategoryEntity>().ReverseMap();
        }
    }
}
