namespace ADO.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
        public string Designation { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}