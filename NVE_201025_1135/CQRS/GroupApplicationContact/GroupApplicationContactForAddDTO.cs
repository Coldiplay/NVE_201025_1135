namespace NVE_201025_1135.CQRS.GroupApplicationContact
{
    public partial class GroupApplicationContactForAddDTO
    {
        public int Id { get; set; }
        public int Application_id { get; set; }
        public string ContactName { get; set; } = null!;
        public string ContactEmail { get; set; } = null!;
        public string? ContactPhone { get; set; }
        public string? Organization { get; set; }

        public static explicit operator DB.GroupApplicationContact(GroupApplicationContactForAddDTO group) =>
            new DB.GroupApplicationContact
            {
                Id = group.Id,
                ApplicationId = group.Application_id,
                ContactName = group.ContactName,
                ContactEmail = group.ContactEmail,
                ContactPhone = group.ContactPhone,
                Organization = group.Organization
            };
    }
}
