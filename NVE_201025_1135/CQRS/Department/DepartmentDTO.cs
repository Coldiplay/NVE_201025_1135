namespace NVE_201025_1135.CQRS.Department
{
    public partial class DepartmentDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Code { get; set; } = null!;


        public static explicit operator DepartmentDTO(DB.Department department) {
            return new DepartmentDTO
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code
            };
        }
    }
}
