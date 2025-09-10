using TicketingPlatform.Application.Requests;
using TicketingPlatform.Core.Utils;
using TicketingPlatform.Domain.Dtos;

namespace TicketingPlatform.Application.Services.Interface
{
    public interface IServiceCategoryService
    {
        Task<ResultBase> CreateService(CreateServiceCategoryRequest request);
        Task<ResultOfT<List<ServiceCategoryDto>>> GetServices();
        Task<ResultBase> DeleteService(string id);
        Task<ResultBase> ChangeStatus(string id);
    }
}
