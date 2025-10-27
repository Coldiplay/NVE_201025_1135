using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;
using NVE_201025_1135.DB;

namespace NVE_201025_1135.CQRS.GroupApplicationContact
{
    public class GetListGroupContactByEmailCommand(string email) : IRequest<IEnumerable<GroupApplicationContactForGetDTO>>
    {
        private readonly string email = email;
        public class GetListGroupContactByEmailCommandHandler(DbFor111025Context db) : IRequestHandler<GetListGroupContactByEmailCommand, IEnumerable<GroupApplicationContactForGetDTO>>
        {
            public async Task<IEnumerable<GroupApplicationContactForGetDTO>> HandleAsync(GetListGroupContactByEmailCommand request, CancellationToken ct = default)
            {
                return db.GroupApplicationContacts
                    .Where(g => g.ContactEmail == request.email)
                    .Include(g => g.Application)
                    .Include(g => g.Application.Status)
                    .Include(g => g.Application.Department)
                    .Include(g => g.Application.Type)
                    .Cast<GroupApplicationContactForGetDTO>();
            }
        }
    }
}
