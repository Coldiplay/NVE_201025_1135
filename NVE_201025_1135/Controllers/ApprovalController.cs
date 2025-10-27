using Microsoft.AspNetCore.Mvc;
using MyMediator.Types;
using NVE_201025_1135.CQRS.Application;

namespace NVE_201025_1135.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalController(Mediator mediator) : Controller
    {
        private readonly Mediator mediator = mediator;
        [HttpGet("requests")]
        public async Task<ActionResult<IEnumerable<ApplicationDTO>>> GetApplicationsByDepartmentId(int departmentId)
        {
            var command = new GetApplicationsByDepartmentIdCommand(departmentId);
            var list = await mediator.SendAsync(command);
            return !list.Any() ? NoContent() : Ok(list);
        }

        [HttpPost("approve")]
        public async Task<ActionResult> ApproveApplication(ApplicationDTO application)
        {
            
        }

    }
}
