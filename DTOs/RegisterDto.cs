using System.ComponentModel.DataAnnotations;

namespace ADO.DTOs
{
    public class RegisterDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [Required]
        public DateTime? DateOfBirth { get; set; }

        [Required]
        [RegularExpression("Student|Teacher")]
        public string Designation { get; set; } = "";

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; } = "";

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = "";
    }
}