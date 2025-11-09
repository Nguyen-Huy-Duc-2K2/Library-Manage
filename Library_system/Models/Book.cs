using System.ComponentModel.DataAnnotations;

namespace Library_system.Models
{
    public class Book
    {
        public int BookId { get; set; }

        [Required(ErrorMessage = "Title is required.")]

        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters!")]
        public string? Title { get; set; }

        public string? Image { get; set; }

        [Required(ErrorMessage = "Genre is required.")]
        [StringLength(150, ErrorMessage = "Genre cannot exceed 150 characters!")]
        public string? Genre { get; set; }

        [Range(1000, 2200, ErrorMessage = "Publication year must be between 1000 and 2200.")]
        public int PublicationYear { get; set; }

        [Required(ErrorMessage = "ISBN is required!")]
        public string? ISBN { get; set; }

        [Required(ErrorMessage = "Author ID is required.")]
        public int AuthorId { get; set; }

        public bool IsEbook { get; set; }


        [Url(ErrorMessage = "Invalid URL format!")]
        public string? FileLink { get; set; }
    }
}

