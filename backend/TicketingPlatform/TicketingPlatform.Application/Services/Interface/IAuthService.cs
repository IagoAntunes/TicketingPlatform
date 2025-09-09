
using TicketingPlatform.Application.Requests;
using TicketingPlatform.Core.Utils;

namespace TicketingPlatform.Application.Services.Interface
{
    public interface IAuthService
    {
        public Task<ResultBase> Register(RegisterUserRequest request);
        public Task<ResultOfT<TokenResult>> Login(LoginUserRequest request);

    }
}
