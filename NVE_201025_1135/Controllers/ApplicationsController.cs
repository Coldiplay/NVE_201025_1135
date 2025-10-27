using Microsoft.AspNetCore.Mvc;
using MyMediator.Types;
using NVE_201025_1135.CQRS.Application;
using NVE_201025_1135.CQRS.GroupApplicationContact;
using NVE_201025_1135.CQRS.PersonalVisitor;
using NVE_201025_1135.DB;

namespace NVE_201025_1135.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationsController(Mediator mediator) : Controller
    {
        private readonly Mediator mediator = mediator;

        [HttpPost("personal")]
        public async Task<ActionResult> AddPersonalAsync(PersonalVisitorDTO personal) 
        {
            if (personal == null)
                return BadRequest();
            var command = new AddPersonalCommand(personal);
            await mediator.SendAsync(command);
            return Created();
        }

        [HttpPost("group")]
        public async Task<ActionResult> AddGroupAsync(GroupApplicationContactForAddDTO group)
        {
            if (group == null)
                return BadRequest();
            var command = new AddGroupContactCommand(group);
            await mediator.SendAsync(command);
            return Created();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApplicationDTO>> GetApplicationByIdAsync(int id)
        {
            var command = new GetApplicationByIdCommand(id);
            var application = await mediator.SendAsync(command);
            return application == null ? NoContent() : Ok(application);
        }

        [HttpGet("personal/{email}")]
        public async Task<ActionResult<IEnumerable<PersonalVisitorDTO>>> GetPersonalVisitorsByEmail(string email)
        {
            var command = new GetPersonalVisitorsByEmailCommand(email);
            var list = await mediator.SendAsync(command);
            return !list.Any() ? NoContent() : Ok(list);
        }

        [HttpGet("group/{email}")]
        public async Task<ActionResult<IEnumerable<GroupApplicationContactForGetDTO>>> GetListGroupContactByEmail(string email)
        {
            var command = new GetListGroupContactByEmailCommand(email);
            var list = await mediator.SendAsync(command);
            return !list.Any() ? NoContent() : Ok(list);
        }

    }
}
