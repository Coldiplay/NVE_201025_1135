using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;
using MyMediator.Types;
using NVE_201025_1135.DB;

namespace NVE_201025_1135.CQRS.Application
{
    public class ApproveApplicationCommand(ApplicationDTO application) : IRequest
    {
        private ApplicationDTO application = application;

        public class ApproveApplicationCommandHandler(DbFor111025Context db) : IRequestHandler<ApproveApplicationCommand, Unit>
        {
            public async Task<Unit> HandleAsync(ApproveApplicationCommand request, CancellationToken ct = default)
            {
                var appl = await db.Applications.FirstOrDefaultAsync(a => a.Id == request.application.Id) ?? throw new Exception();
                
            }
        }

    }
}
