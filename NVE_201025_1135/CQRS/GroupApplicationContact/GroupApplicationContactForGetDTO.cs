namespace NVE_201025_1135.CQRS.GroupApplicationContact
{
    public partial class GroupApplicationContactForGetDTO
    {
        public int Id { get; set; }
        public int Application_id { get; set; }
        public int Department_id { get; set; }
        public int Application_Type_id { get; set; }
        public string Application_Type { get; set; } = null!;
        public string Department { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int Status_id { get; set; }
        public string Status { get; set; } = null!;
        public string? Rejection_reason { get; set; }

        public static explicit operator GroupApplicationContactForGetDTO(DB.GroupApplicationContact group) =>
            new GroupApplicationContactForGetDTO
            {
                Id = group.Id,
                Department_id = group.Application.DepartmentId,
                Department = group.Application.Department.Name,
                Application_Type = group.Application.Type.Value,
                Application_Type_id = group.Application.TypeId,
                StartDate = group.Application.StartDate,
                EndDate = group.Application.EndDate,
                CreatedAt = group.Application.CreatedAt,
                UpdatedAt = group.Application.UpdatedAt,
                Status = group.Application.Status.Value,
                Status_id = group.Application.StatusId,
                Rejection_reason = group.Application.RejectionReason,
                Application_id = group.ApplicationId
            };
    }
}
