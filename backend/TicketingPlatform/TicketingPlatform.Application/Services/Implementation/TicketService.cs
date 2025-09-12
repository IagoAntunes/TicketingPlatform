using AutoMapper;
using System.Data;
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
        private readonly IAuthService authService;
        private readonly IMapper mapper;

        public TicketService(
            ITicketRepository repository,
            IServiceCategoryRepository serviceCategoryRepository,
            IAuthService authService,
            IMapper mapper
        )
        {
            this.repository = repository;
            this.serviceCategoryRepository = serviceCategoryRepository;
            this.authService = authService;
            this.mapper = mapper;
        }

        public async Task<ResultOfT<List<TicketDto>>> GetTicketsByRole(string userId, string roleName)
        {
            List<TicketEntity> ticketsEntity;

            if (roleName == "TECHNICIAN")
                ticketsEntity = await repository.GetTicketsFromTechnician(userId);
            else if (roleName == "CLIENT")
                ticketsEntity = await repository.GetClientTickets(userId);
            else
                ticketsEntity = await repository.GetTicketsAdmin();

            var ticketsDto = mapper.Map<List<TicketDto>>(ticketsEntity);

            var technicalIds = ticketsEntity.Select(t => t.TechnicalId).Distinct().ToList();
            var technicians = await authService.GetTechniciansByIds(technicalIds);
            var techniciansDict = technicians.Value.ToDictionary(t => t.Id);

            var clientsIds = ticketsEntity.Select(t => t.UserId).Distinct().ToList();
            var clients = await authService.GetClientsByIds(clientsIds);
            var clientsDict = clients.Value.ToDictionary(t => t.Id);

            var serviceIds = ticketsEntity.Select(t => t.ServiceCategoryId).Where(id => id != null).Distinct().ToList();
            var services = await serviceCategoryRepository.GetServicesByIds(serviceIds);
            var servicesDict = services.ToDictionary(s => s.Id);


            foreach (var ticket in ticketsDto)
            {
                if (ticket.TechnicalId != null && techniciansDict.TryGetValue(ticket.TechnicalId, out var technician))
                {
                    ticket.Technical = technician;
                }
                if (ticket.UserId != null && clientsDict.TryGetValue(ticket.UserId, out var user))
                {
                    ticket.User = user;
                }
                if (ticket.ServiceCategoryId != null && servicesDict.TryGetValue(ticket.ServiceCategoryId, out var service))
                {
                    ticket.ServiceCategory = mapper.Map<ServiceCategoryDto>(service);
                }
            }

            return ResultOfT<List<TicketDto>>.Success(ticketsDto);
        }


        public async Task<ResultBase> CreateTicketAsync(CreateTicketRequest request, string userId)
        {
            var serviceExists = await serviceCategoryRepository.GetServiceById(request.ServiceCategoryId);
            if(serviceExists != null)
            {
                var technicians = await authService.GetTechnicians();

                

                var ticketDto = mapper.Map<CreateTicketDto>(request);
                ticketDto.UserId = userId;
                ticketDto.TechnicalId = technicians.Value.First().Id;
                ticketDto.Status = "OPEN";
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

        public async Task<ResultBase> UpdateTicketStatus(UpdateTicketStatusRequest request, string userId)
        {
            var isUpdated = await repository.UpdateTicketStatus(request.Status,request.TicketId, userId);

            if(isUpdated)
            {
                return ResultBase.Success();
            }
            else
            {
                return ResultBase.Failure(Error.BadRequest);
            }
        }
    }
}
