using Biblioteka.Models;
using System.ComponentModel.DataAnnotations;

namespace Biblioteka.Models
{
    public class Borrow
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid UserId { get; set; }
        public User User { get; set; }

        [Required]
        public DateTime BorrowDate { get; set; } = DateTime.Now;

        public ICollection<BorrowItem> BorrowItems { get; set; } = new List<BorrowItem>();
    }
}
