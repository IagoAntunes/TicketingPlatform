using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TicketingPlatform.Application.Requests;
using TicketingPlatform.Application.Services.Interface;
using TicketingPlatform.Core.Utils;

namespace TicketingPlatform.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;

        public AuthController(
            IAuthService authService
        )
        {
            this.authService = authService;
        }


        [HttpPost("/register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
        {
            var result = await authService.Register(request);

            return result.ToActionResult();
        }
        [Authorize(Roles = "ADMIN")]
        [HttpPost("/technical/register")]
        public async Task<IActionResult> RegisterTechnical([FromBody] RegisterTechnicalRequest request)
        {
            var result = await authService.RegisterTechnical(request);

            return result.ToActionResult();
        }

        [HttpPost("/login")]
        public async Task<IActionResult> Login([FromBody] LoginUserRequest request)
        {
            var result = await authService.Login(request);

            return result.ToActionResult();
        }
        [Authorize(Roles = "ADMIN")]
        [HttpGet("/clients")]
        public async Task<IActionResult> Get()
        {
            var result = await authService.GetClients();
            return result.ToActionResult();
        }

        [Authorize(Roles = "ADMIN")]
        [HttpGet("/technicians")]
        public async Task<IActionResult> GetTechnicians()
        {
            var result = await authService.GetTechnicians();
            return result.ToActionResult();
        }

        [Authorize(Roles = "ADMIN")]
        [HttpDelete("/client/{id}")]
        public async Task<IActionResult> DeleteClient([FromRoute] string id)
        {
            var result = await authService.DeleteClient(id);
            return result.ToActionResult();
        }

        [Authorize(Roles = "ADMIN")]
        [HttpDelete("/technical/{id}")]
        public async Task<IActionResult> DeleteTechnical([FromRoute] string id)
        {
            var result = await authService.DeleteTechnical(id);
            return result.ToActionResult();
        }
    }
}
