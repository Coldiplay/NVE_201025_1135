using MyMediator.Interfaces;
using NVE_201025_1135.DB;

namespace NVE_201025_1135.CQRS.Employee
{
    public class GetListEmployeesByDepartmentIdCommand(int department_id) : IRequest<IEnumerable<EmployeeDTO>>
    {
        private readonly int department_id = department_id;

        public class GetListEmployeesByDepartmentIdCommandHandler(DbFor111025Context db) : IRequestHandler<GetListEmployeesByDepartmentIdCommand, IEnumerable<EmployeeDTO>>
        {
            public async Task<IEnumerable<EmployeeDTO>> HandleAsync(GetListEmployeesByDepartmentIdCommand request, CancellationToken ct = default)
            {
                return db.Employees.Where(e => e.DepartamentId == request.department_id).Cast<EmployeeDTO>();
            }
        }
    }
}
