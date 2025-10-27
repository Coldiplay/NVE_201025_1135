using Microsoft.AspNetCore.Mvc;
using MyMediator.Types;
using NVE_201025_1135.CQRS.Department;
using NVE_201025_1135.CQRS.Employee;

namespace NVE_201025_1135.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReferenceController(Mediator mediator) : Controller
    {
        private readonly Mediator mediator = mediator;

        [HttpGet("departments")]
        public async Task<ActionResult<IEnumerable<DepartmentDTO>>> GetListDepartmentsAsync()
        {
            var command = new GetListDepartmentsCommand();
            var list = await mediator.SendAsync(command);
            return !list.Any() ? NoContent() : Ok(list);
        }

        [HttpGet("departments/{id}/employees")]
        public async Task<ActionResult<IEnumerable<EmployeeDTO>>> GetListEmployeesByDepartmentId(int id)
        {
            var command = new GetListEmployeesByDepartmentIdCommand(id);
            var list = await mediator.SendAsync(command);
            return !list.Any() ? NoContent() : Ok(list);
        }
    }
}
