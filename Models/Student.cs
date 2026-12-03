namespace ADO.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; } = "";
        public string Department { get; set; } = "";
        public int YearOfStudy { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}