using TicketingPlatform.Domain.Entities;

namespace TicketingPlatform.Domain.Repository
{
    public interface IServiceCategoryRepository
    {
        Task<ServiceCategoryEntity?> GetServiceById(string id);
        Task<ServiceCategoryEntity?> CreateService(ServiceCategoryEntity service);
        Task<List<ServiceCategoryEntity>> GetServices();
        Task<List<ServiceCategoryEntity>> GetServicesByIds(List<string> servicesIds);
        Task<bool> DeleteService(string id);
        Task<bool> ChangeStatus(string id);
    }
}
