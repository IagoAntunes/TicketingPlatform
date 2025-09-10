using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketingPlatform.Application.Requests;
using TicketingPlatform.Application.Services.Interface;
using TicketingPlatform.Core.Utils;
using TicketingPlatform.Domain.Dtos;
using TicketingPlatform.Domain.Entities;
using TicketingPlatform.Domain.Repository;

namespace TicketingPlatform.Application.Services.Implementation
{
    public class ServiceCategoryService : IServiceCategoryService
    {
        private readonly IServiceCategoryRepository repository;
        private readonly IMapper mapper;

        public ServiceCategoryService(
            IServiceCategoryRepository repository,
            IMapper mapper
            )
        {
            this.repository = repository;
            this.mapper = mapper;
        }

        public async Task<ResultBase> ChangeStatus(string id)
        {
            var isChanged = await repository.ChangeStatus(id);
            if (isChanged)
            {
                return ResultBase.Success();
            }
            else
            {
                return ResultBase.Failure(new Error("",""));
            }
        }

        public async Task<ResultBase> CreateService(CreateServiceCategoryRequest request)
        {
            var serviceDto = mapper.Map<ServiceCategoryDto>(request);
            var serviceEntity = mapper.Map<ServiceCategoryEntity>(serviceDto);

            var result = await repository.CreateService(serviceEntity);
            return ResultBase.Success();
        }

        public async Task<ResultBase> DeleteService(string id)
        {
            var isDeleted = await repository.DeleteService(id);
            if (!isDeleted)
                return ResultBase.Failure(new Error("",""));

            return ResultBase.Success();
        }

        public async Task<ResultOfT<List<ServiceCategoryDto>>> GetServices()
        {
            var services = await repository.GetServices();
            var servicesDto = mapper.Map<List<ServiceCategoryDto>>(services);

            return ResultOfT<List<ServiceCategoryDto>>.Success(servicesDto);
        }
    }
}
