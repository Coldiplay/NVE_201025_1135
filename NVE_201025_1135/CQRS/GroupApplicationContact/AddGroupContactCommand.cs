using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;
using MyMediator.Types;
using NVE_201025_1135.DB;

namespace NVE_201025_1135.CQRS.GroupApplicationContact
{
    public class AddGroupContactCommand(DB.GroupApplicationContact group) : IRequest<Unit>
    {
        public DB.GroupApplicationContact Group { get; set; } = group;
        public class AddGroupContactCommandHandler(DbFor111025Context db) : IRequestHandler<AddGroupContactCommand, Unit>
        {
            public async Task<Unit> HandleAsync(AddGroupContactCommand request, CancellationToken ct = default)
            {
                if (await db.GroupApplicationContacts.AnyAsync(g => g.ApplicationId == request.Group.ApplicationId))
                    throw new Exception();

                await db.GroupApplicationContacts.AddAsync(request.Group);
                await db.SaveChangesAsync();

                return Unit.Value;
            }
        }
    }
}
