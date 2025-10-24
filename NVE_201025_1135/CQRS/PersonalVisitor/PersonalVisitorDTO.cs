namespace NVE_201025_1135.CQRS.PersonalVisitor
{
    public partial class PersonalVisitorDTO
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }

        public string LastName { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string? MiddleName { get; set; }

        public string Phone { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Organization { get; set; }

        public DateOnly BirthDate { get; set; }

        public string PassportSeries { get; set; } = null!;

        public string PassportNumber { get; set; } = null!;

        public static explicit operator PersonalVisitorDTO(DB.PersonalVisitor personal)
        {
            return new PersonalVisitorDTO
            {
                Id = personal.Id,
                ApplicationId = personal.ApplicationId,
                LastName = personal.LastName,
                FirstName = personal.FirstName,
                MiddleName = personal.MiddleName,
                Phone = personal.Phone,
                Email = personal.Email,
                Organization = personal.Organization,
                BirthDate = personal.BirthDate,
                PassportSeries = personal.PassportSeries,
                PassportNumber = personal.PassportNumber
            };
        }
        public static explicit operator DB.PersonalVisitor(PersonalVisitorDTO personal)
        {
            return new DB.PersonalVisitor
            {
                Id = personal.Id,
                ApplicationId = personal.ApplicationId,
                LastName = personal.LastName,
                FirstName = personal.FirstName,
                MiddleName = personal.MiddleName,
                Phone = personal.Phone,
                Email = personal.Email,
                Organization = personal.Organization,
                BirthDate = personal.BirthDate,
                PassportSeries = personal.PassportSeries,
                PassportNumber = personal.PassportNumber
            };
        }
    }
}
