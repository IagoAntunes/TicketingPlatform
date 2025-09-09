using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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

        [HttpPost("/login")]
        public async Task<IActionResult> Login([FromBody] LoginUserRequest request)
        {
            var result = await authService.Login(request);

            return result.ToActionResult();
        }
        [Authorize]
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Auth Service is running...");
        }
    }
}
