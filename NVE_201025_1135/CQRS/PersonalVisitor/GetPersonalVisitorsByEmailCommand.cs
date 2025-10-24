using MyMediator.Interfaces;
using NVE_201025_1135.DB;

namespace NVE_201025_1135.CQRS.PersonalVisitor
{
    public class GetPersonalVisitorsByEmailCommand(string email) : IRequest<IEnumerable<PersonalVisitorDTO>>
    {
        private readonly string email = email;

        public class GetPersonalVisitorsByEmailCommandHandler(DbFor111025Context db) : IRequestHandler<GetPersonalVisitorsByEmailCommand, IEnumerable<PersonalVisitorDTO>>
        {
            public async Task<IEnumerable<PersonalVisitorDTO>> HandleAsync(GetPersonalVisitorsByEmailCommand request, CancellationToken ct = default)
            {
                return db.PersonalVisitors.Where(p => p.Email == request.email).Select(p => (PersonalVisitorDTO)p);
            }
        }
    }
}
