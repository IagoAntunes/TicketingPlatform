using TicketingPlatform.Application.Requests;
using TicketingPlatform.Core.Utils;
using TicketingPlatform.Domain.Dtos;

namespace TicketingPlatform.Application.Services.Interface
{
    public interface ITicketService
    {
        public Task<ResultOfT<List<TicketDto>>> GetTicketsByRole(string userId, string roleName);
        public Task<ResultBase> CreateTicketAsync(CreateTicketRequest request, string userId);
        public Task<ResultBase> UpdateTicketStatus(UpdateTicketStatusRequest request, string userId);

    }
}
