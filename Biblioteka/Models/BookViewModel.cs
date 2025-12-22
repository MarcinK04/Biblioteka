using System.ComponentModel.DataAnnotations;
namespace Biblioteka.Models
{
    public class BookViewModel
    {
        public Guid Id { get; set; }
        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        public Guid? AuthorId { get; set; }
        public string? NewAuthor { get; set; }

        public Guid? PublisherId { get; set; }
        public string? NewPublisher { get; set; }
        public string? NewPublisherAddress { get; set; }
        public Guid? GenreId { get; set; }
        public string? NewCategory { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}
