using System.ComponentModel.DataAnnotations;

namespace Library_system.Models
{
    public class Author
    {
        public int AuthorId { get; set; }

        [Required(ErrorMessage = "Name is required.")]

        [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
        public string? Name { get; set; }

        public string? Image { get; set; }

        [StringLength(500, ErrorMessage = "Biography cannot exceed 500 characters!")]
        public string? Biography { get; set; }
    }
}

