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
    public class ServiceCategoryController : ControllerBase
    {
        private readonly IServiceCategoryService service;

        public ServiceCategoryController(
            IServiceCategoryService service
            )
        {
            this.service = service;
        }

        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Create([FromBody] CreateServiceCategoryRequest request)
        {
            var result = await service.CreateService(request);

            return result.ToActionResult(); 
        }


        [HttpGet]
        [Authorize(Roles = "ADMIN,CLIENT")]
        public async Task<IActionResult> GetAll()
        {
            var result = await service.GetServices();

            return result.ToActionResult();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Delete([FromRoute] string id)
        {
            var result = await service.DeleteService(id);

            return result.ToActionResult();
        }

        [HttpPost("/changeStatus/{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> UpdateStatus([FromRoute] string id)
        {
            var result = await service.ChangeStatus(id);

            return result.ToActionResult();
        }


    }
}
