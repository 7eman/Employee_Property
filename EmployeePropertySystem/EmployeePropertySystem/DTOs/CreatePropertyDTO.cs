using EmployeePropertySystem.Models;

namespace EmployeePropertySystem.DTOs
{
    public class CreatePropertyDTO
    {
        public required string Name { get; set; }
        public PropertyType Type { get; set; }
        public bool IsRequired { get; set; }
        public List<string>? Options { get; set; }
    }

}
