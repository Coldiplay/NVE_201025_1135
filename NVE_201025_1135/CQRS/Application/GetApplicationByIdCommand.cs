using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;
using NVE_201025_1135.DB;

namespace NVE_201025_1135.CQRS.Application
{
    public class GetApplicationByIdCommand(int id) : IRequest<ApplicationDTO?>
    {
        private int id = id;
        public class GetApplicationByIdCommandHandler(DbFor111025Context db) : IRequestHandler<GetApplicationByIdCommand, ApplicationDTO?>
        {
            public async Task<ApplicationDTO?> HandleAsync(GetApplicationByIdCommand request, CancellationToken ct = default)
            {
                var app = await db.Applications.FirstOrDefaultAsync(a => a.Id == request.id);
                return app == null ? null : (ApplicationDTO)app;
            }
        }
    }
}
