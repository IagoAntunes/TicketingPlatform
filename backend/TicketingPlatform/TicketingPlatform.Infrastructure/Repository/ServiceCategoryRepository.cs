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

        public async Task<bool> ChangeStatus(string id)
        {
            var service = await _serviceCategoryCollection.FindAsync(service => service.Id == id).Result.FirstOrDefaultAsync();
            if(service == null) return false;
            service.Status = !service.Status;
            try
            {
                await _serviceCategoryCollection.ReplaceOneAsync(s => s.Id == id, service);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<ServiceCategoryEntity?> CreateService(ServiceCategoryEntity service)
        {
            await _serviceCategoryCollection.InsertOneAsync(service);
            return service;
        }

        public async Task<bool> DeleteService(string id)
        {
            try
            {
                await _serviceCategoryCollection.DeleteOneAsync(service => service.Id == id);
                return true;
            }
            catch
            {
                return false;
            }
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

        public async Task<List<ServiceCategoryEntity>> GetServices()
        {
            var services = await _serviceCategoryCollection.Find(sevice => true).ToListAsync();

            return services;
        }

        public async Task<List<ServiceCategoryEntity>> GetServicesByIds(List<string> servicesIds)
        {
            var filter = Builders<ServiceCategoryEntity>.Filter.In(t => t.Id, servicesIds);
            var technicians = await _serviceCategoryCollection.Find(filter).ToListAsync();
            return technicians;
        }
    }
}
