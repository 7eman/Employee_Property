namespace EmployeePropertySystem.DTOs
{
    // DTO for Creating Employee
    public class CreateEmployeeDTO
    {
        public string EmployeeCode { get; set; }
        public string Name { get; set; }
        public List<EmployeePropertyValueDTO> Properties { get; set; }
    }

    public class EmployeePropertyValueDTO
    {
        public int PropertyId { get; set; }
        public string Value { get; set; }
    }

    // DTO for Displaying Employee
    public class EmployeeDTO
    {
        public int Id { get; set; }
        public string EmployeeCode { get; set; }
        public string Name { get; set; }
        public List<EmployeePropertyValueDisplayDTO> Properties { get; set; }
    }

    public class EmployeePropertyValueDisplayDTO
    {
        public int PropertyId { get; set; }
        public string PropertyName { get; set; }
        public string Value { get; set; }
    }
}
