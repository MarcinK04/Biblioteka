using System.ComponentModel.DataAnnotations;

namespace Biblioteka.Models
{
    public class Author
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}
