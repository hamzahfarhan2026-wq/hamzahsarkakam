using WebApplication1.Models.Enum;

namespace WebApplication1.Models.Entity
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public StudentStatus StudentStatus { get; set; } = StudentStatus.Active;

    }
}
