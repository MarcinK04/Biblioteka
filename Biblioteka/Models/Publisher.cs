using System.ComponentModel.DataAnnotations;

namespace Biblioteka.Models
{
    public class Publisher
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}
