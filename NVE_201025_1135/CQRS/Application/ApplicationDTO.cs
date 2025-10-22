namespace NVE_201025_1135.CQRS.Application
{
    public partial class ApplicationDTO
    {
        public int Id { get; set; }

        public string Type { get; set; } = null!;

        public string Status { get; set; } = null!;

        public string? RejectionReason { get; set; }

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public string Purpose { get; set; } = null!;

        public string DepartmentTitle { get; set; } = null!;

        public string EmployeeName { get; set; } = null!;

        public string ApplicantEmail { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public static explicit operator ApplicationDTO(DB.Application application)//DB.Application? application)
        {
            return new ApplicationDTO//application == null ? new ApplicationDTO() : new ApplicationDTO
            {
                Id = application.Id,
                Type = application.Type.Value,
                Status = application.Type.Value,
                RejectionReason = application.RejectionReason,
                StartDate = application.StartDate,
                EndDate = application.EndDate,
                Purpose = application.Purpose,
                DepartmentTitle = application.Department.Name,
                EmployeeName = application.Employee.FullName,
                ApplicantEmail = application.ApplicantEmail,
                CreatedAt = application.CreatedAt,
                UpdatedAt = application.UpdatedAt
            };
        }
    }
}
