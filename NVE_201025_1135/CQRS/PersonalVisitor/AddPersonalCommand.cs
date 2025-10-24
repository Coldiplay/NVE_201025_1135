using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;
using MyMediator.Types;
using NVE_201025_1135.DB;

namespace NVE_201025_1135.CQRS.PersonalVisitor
{
    public class AddPersonalCommand(PersonalVisitorDTO personal) : IRequest<Unit>
    {
        private readonly PersonalVisitorDTO personal = personal;
        public class AddPersonalCommandHandler(DbFor111025Context db) : IRequestHandler<AddPersonalCommand, Unit>
        {
            public async Task<Unit> HandleAsync(AddPersonalCommand request, CancellationToken ct = default)
            {
                if (await db.PersonalVisitors.AnyAsync(p => p.ApplicationId == request.personal.ApplicationId))
                    throw new Exception();

                await db.PersonalVisitors.AddAsync((DB.PersonalVisitor)request.personal);
                await db.SaveChangesAsync();
                return Unit.Value;
            }
        }
    }
}
