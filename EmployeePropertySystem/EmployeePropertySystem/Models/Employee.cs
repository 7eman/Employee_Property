namespace EmployeePropertySystem.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public required string EmployeeCode { get; set; }
        public required string Name { get; set; }

        public ICollection<EmployeePropertyValue> PropertyValues { get; set; } =new List<EmployeePropertyValue>();
    }

}
