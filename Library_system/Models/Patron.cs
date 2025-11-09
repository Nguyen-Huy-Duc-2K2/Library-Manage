using System.ComponentModel.DataAnnotations;

namespace Library_system.Models
{
    public class Patron
    {
        public int PatronId { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string? Name { get; set; }

        public string? Image { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number.")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "User ID is required.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Patron status is required.")]
        public Patron_Status PatronStatus { get; set; }
    }

    public enum Patron_Status
    {
        Active,
        Banned,
        Unactive
    }
}

