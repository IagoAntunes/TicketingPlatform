using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using TicketingPlatform.Application.Requests;
using TicketingPlatform.Application.Services.Interface;
using TicketingPlatform.Core.Utils;

namespace TicketingPlatform.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService service;

        public TicketController(ITicketService service)
        {
            this.service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            var result = await service.GetTicketsByRole(userId, role);
            return result.ToActionResult();
        }

        [HttpPost]
        [Authorize(Roles = "ADMIN,CLIENT")]
        public async Task<IActionResult> Create([FromBody] CreateTicketRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userId == null)
            {
                return Unauthorized();
            }

            var result = await service.CreateTicketAsync(request,userId);
            return result.ToActionResult();
        }

        [HttpPost("/updateStatus")]
        [Authorize(Roles = "TECHNICAL")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateTicketStatusRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }
            var result = await service.UpdateTicketStatus(request, userId); 
            return result.ToActionResult();

        }

    }
}
