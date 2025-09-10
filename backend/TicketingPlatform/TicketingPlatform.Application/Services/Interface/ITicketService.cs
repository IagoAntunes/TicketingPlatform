using TicketingPlatform.Application.Requests;
using TicketingPlatform.Core.Utils;
using TicketingPlatform.Domain.Dtos;

namespace TicketingPlatform.Application.Services.Interface
{
    public interface ITicketService
    {
        public Task<ResultOfT<List<TicketDto>>> GetAll(string userId);
        public Task<ResultBase> CreateTicketAsync(CreateTicketRequest request, string userId);

    }
}
