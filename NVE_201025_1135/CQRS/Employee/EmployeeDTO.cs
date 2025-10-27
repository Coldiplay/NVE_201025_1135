namespace NVE_201025_1135.CQRS.Employee
{
    public class EmployeeDTO
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;

        public int DepartamentId { get; set; }

        public static explicit operator EmployeeDTO(DB.Employee employee) =>
            new()
            { 
                Id = employee.Id, 
                FullName = employee.FullName, 
                DepartamentId = employee.DepartamentId 
            };
    }
}
