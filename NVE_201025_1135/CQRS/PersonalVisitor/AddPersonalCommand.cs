using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;
using MyMediator.Types;
using NVE_201025_1135.DB;

namespace NVE_201025_1135.CQRS.PersonalVisitor
{
    public class AddPersonalCommand(DB.PersonalVisitor personal) : IRequest<Unit>
    {
        public DB.PersonalVisitor Personal { get; set; } = personal;
        public class AddPersonalCommandHandler(DbFor111025Context db) : IRequestHandler<AddPersonalCommand, Unit>
        {
            public async Task<Unit> HandleAsync(AddPersonalCommand request, CancellationToken ct = default)
            {
                if (await db.PersonalVisitors.AnyAsync(p => p.ApplicationId == request.Personal.ApplicationId))
                    throw new Exception();

                await db.PersonalVisitors.AddAsync(request.Personal);
                await db.SaveChangesAsync();
                return Unit.Value;
            }
        }
    }
}
