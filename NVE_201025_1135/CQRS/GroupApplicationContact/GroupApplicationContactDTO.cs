namespace NVE_201025_1135.CQRS.GroupApplicationContact
{
    public partial class GroupApplicationContactDTO
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }

        public string ContactName { get; set; } = null!;

        public string ContactEmail { get; set; } = null!;

        public string? ContactPhone { get; set; }

        public string? Organization { get; set; }


        public static explicit operator GroupApplicationContactDTO(DB.GroupApplicationContact group) =>
            new GroupApplicationContactDTO
            {
                Id = group.Id,
                ApplicationId = group.ApplicationId,
                ContactName = group.ContactName,
                ContactEmail = group.ContactEmail,
                ContactPhone = group.ContactPhone,
                Organization = group.Organization
            };
        public static explicit operator DB.GroupApplicationContact(GroupApplicationContactDTO group) =>
            new DB.GroupApplicationContact
            {
                Id = group.Id,
                ApplicationId = group.ApplicationId,
                ContactName = group.ContactName,
                ContactEmail = group.ContactEmail,
                ContactPhone = group.ContactPhone,
                Organization = group.Organization
            };
    }
}
