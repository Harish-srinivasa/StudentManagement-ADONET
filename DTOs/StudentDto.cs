using System.ComponentModel.DataAnnotations;

namespace ADO.DTOs
{
    public class StudentDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [Required]
        public DateTime? DateOfBirth { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string Department { get; set; } = "";

        [Range(1, 4)]
        public int YearOfStudy { get; set; }
    }
}