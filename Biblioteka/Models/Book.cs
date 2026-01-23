using System.ComponentModel.DataAnnotations;

namespace Biblioteka.Models
{
    public class Book
    {
        [Key]
        public Guid Id { get; set; } = Guid.Empty;

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000)]
        public string Description { get; set; }

        public Guid AuthorId { get; set; }
        public Author Author { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public Guid GenreId { get; set; }
        public Genre Genre { get; set; }

        public Guid PublisherId { get; set; }
        public Publisher Publisher { get; set; }

        public int Stock { get; set; } = 0;
        public bool IsAvailable => Stock > 0;

    }
}