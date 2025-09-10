using AutoMapper;
using TicketingPlatform.Application.Requests;
using TicketingPlatform.Application.Services.Interface;
using TicketingPlatform.Core.Utils;
using TicketingPlatform.Domain.Dtos;
using TicketingPlatform.Domain.Entities;
using TicketingPlatform.Domain.Repository;

namespace TicketingPlatform.Application.Services.Implementation
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository repository;
        private readonly IServiceCategoryRepository serviceCategoryRepository;
        private readonly IMapper mapper;

        public TicketService(
            ITicketRepository repository,
            IServiceCategoryRepository serviceCategoryRepository,
            IMapper mapper
        )
        {
            this.repository = repository;
            this.serviceCategoryRepository = serviceCategoryRepository;
            this.mapper = mapper;
        }

        public async Task<ResultOfT<List<TicketDto>>> GetAll(string userId)
        {
            var ticketsEntity = await repository.GetAll(userId);
            var ticketsDto = mapper.Map<List<TicketDto>>(ticketsEntity);

            return ResultOfT<List<TicketDto>>.Success(ticketsDto);
        }

        public async Task<ResultBase> CreateTicketAsync(CreateTicketRequest request, string userId)
        {
            var serviceExists = await serviceCategoryRepository.GetServiceById(request.ServiceCategoryId);
            if(serviceExists != null)
            {
                var ticketDto = mapper.Map<CreateTicketDto>(request);
                ticketDto.UserId = userId;
                ticketDto.Status = "open";
                ticketDto.CreatedAt = DateTime.Now;
                ticketDto.UpdatedAt = DateTime.Now;
                var ticketEntity = mapper.Map<TicketEntity>(ticketDto);
                var result = await repository.CreateTicket(ticketEntity);

                return ResultBase.Success();
            }
            else
            {
                return ResultBase.Failure(Error.BadRequest);
            }
        }

    }
}
