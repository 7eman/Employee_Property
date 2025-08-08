namespace EmployeePropertySystem.Models
{
    public class EmployeePropertyOption
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string OptionValue { get; set; }

        public EmployeeProperty Property { get; set; }
    }

}
