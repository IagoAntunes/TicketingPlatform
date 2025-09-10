using MongoDB.Driver;
using TicketingPlatform.Domain.Entities;
using TicketingPlatform.Domain.Repository;

namespace TicketingPlatform.Infrastructure.Repository
{
    public class ServiceCategoryRepository : IServiceCategoryRepository
    {

        public readonly IMongoCollection<ServiceCategoryEntity> _serviceCategoryCollection;

        public ServiceCategoryRepository(MongoDbService mongoDbService)
        {
            _serviceCategoryCollection = mongoDbService.GetCollection<ServiceCategoryEntity>("services");
        }

        public async Task<ServiceCategoryEntity?> GetServiceById(string id)
        {
            try
            {
                var serviceFinded = await _serviceCategoryCollection.FindAsync(service => service.Id == id).Result.FirstOrDefaultAsync();

                return serviceFinded;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
