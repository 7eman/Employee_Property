namespace EmployeePropertySystem.Models
{
    public enum PropertyType
    {
        String,
        Integer,
        Date,
        Dropdown
    }

    public class EmployeeProperty
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public PropertyType Type { get; set; }
        public bool IsRequired { get; set; }

        public ICollection<EmployeePropertyOption> Options { get; set; } = new List<EmployeePropertyOption>();
    }

}
