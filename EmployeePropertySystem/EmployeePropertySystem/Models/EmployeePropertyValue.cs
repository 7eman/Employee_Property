namespace EmployeePropertySystem.Models
{
    public class EmployeePropertyValue
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        //public Employee Employee { get; set; }

        public int PropertyId { get; set; }
        public EmployeeProperty Property { get; set; }

        public string Value { get; set; }
    }

}
