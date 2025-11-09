using System.Data;

namespace Library_system.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? Image { get; set; }
        public string? PasswordHash { get; set; }
        public string? Email { get; set; }
        public Role UserRole { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public enum Role
    {
        Patron,
        Librarian,
        Admin
    }
}
