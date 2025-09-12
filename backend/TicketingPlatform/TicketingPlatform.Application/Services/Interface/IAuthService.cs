
using TicketingPlatform.Application.Requests;
using TicketingPlatform.Core.Utils;
using TicketingPlatform.Domain.Dtos;
using TicketingPlatform.Domain.Entities;

namespace TicketingPlatform.Application.Services.Interface
{
    public interface IAuthService
    {
        public Task<ResultBase> Register(RegisterUserRequest request);
        public Task<ResultBase> RegisterTechnical(RegisterTechnicalRequest request);
        public Task<ResultOfT<TokenResult>> Login(LoginUserRequest request);
        public Task<ResultOfT<List<UserDto>>> GetClients();
        public Task<ResultOfT<List<TechnicalDto>>> GetTechnicians();
        public Task<ResultOfT<List<TechnicalDto>>> GetTechniciansByIds(List<string> technicalIds);
        public Task<ResultOfT<List<UserDto>>> GetClientsByIds(List<string> clientsIds);
        public Task<ResultOfT<TechnicalDto>> GetTechnicianById(string technicianId);
        public Task<ResultBase> DeleteClient(string userId);
        public Task<ResultBase> DeleteTechnical(string technicalId);
    }
}
