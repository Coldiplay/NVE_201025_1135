using MyMediator.Interfaces;
using NVE_201025_1135.DB;

namespace NVE_201025_1135.CQRS.Department
{
    public class GetListDepartmentsCommand : IRequest<IEnumerable<DepartmentDTO>>
    {
        public class GetListDepartmentsCommandHandler(DbFor111025Context db) : IRequestHandler<GetListDepartmentsCommand, IEnumerable<DepartmentDTO>>
        {
            public async Task<IEnumerable<DepartmentDTO>> HandleAsync(GetListDepartmentsCommand request, CancellationToken ct = default)
            {
                return db.Departments.Cast<DepartmentDTO>();
            }
        }
    }
}
