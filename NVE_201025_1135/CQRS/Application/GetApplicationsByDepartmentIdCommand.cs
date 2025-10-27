using MyMediator.Interfaces;
using NVE_201025_1135.DB;

namespace NVE_201025_1135.CQRS.Application
{
    public class GetApplicationsByDepartmentIdCommand(int departmentId) : IRequest<IEnumerable<ApplicationDTO>>
    {
        private readonly int departmentId = departmentId;

        public class GetApplicationsByDepartmentIdCommandHandler(DbFor111025Context db) : IRequestHandler<GetApplicationsByDepartmentIdCommand, IEnumerable<ApplicationDTO>>
        {
            public async Task<IEnumerable<ApplicationDTO>> HandleAsync(GetApplicationsByDepartmentIdCommand request, CancellationToken ct = default)
            {
                return db.Applications.Where(a => a.DepartmentId == request.departmentId).Cast<ApplicationDTO>();
            }
        }
    }
}
