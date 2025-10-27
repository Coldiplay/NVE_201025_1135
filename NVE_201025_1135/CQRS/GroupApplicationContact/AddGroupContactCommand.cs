using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;
using MyMediator.Types;
using NVE_201025_1135.DB;

namespace NVE_201025_1135.CQRS.GroupApplicationContact
{
    public class AddGroupContactCommand(GroupApplicationContactForAddDTO group) : IRequest<Unit>
    {
        public readonly GroupApplicationContactForAddDTO group = group;
        public class AddGroupContactCommandHandler(DbFor111025Context db) : IRequestHandler<AddGroupContactCommand, Unit>
        {
            public async Task<Unit> HandleAsync(AddGroupContactCommand request, CancellationToken ct = default)
            {
                if (await db.GroupApplicationContacts.AnyAsync(g => g.ApplicationId == request.group.Application_id))
                    throw new Exception();

                await db.GroupApplicationContacts.AddAsync((DB.GroupApplicationContact)request.group);
                await db.SaveChangesAsync();

                return Unit.Value;
            }
        }
    }
}
