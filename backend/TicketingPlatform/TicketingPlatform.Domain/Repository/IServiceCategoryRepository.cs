using TicketingPlatform.Domain.Entities;

namespace TicketingPlatform.Domain.Repository
{
    public interface IServiceCategoryRepository
    {
        Task<ServiceCategoryEntity?> GetServiceById(string id);
    }
}
