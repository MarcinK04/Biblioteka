using Biblioteka.Enums;
using Biblioteka.Models;
using System.ComponentModel.DataAnnotations;

namespace Biblioteka.Models
{
    public class BorrowItem
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid BorrowId { get; set; }
        public Borrow Borrow { get; set; }

        [Required]
        public Guid BookId { get; set; }
        public Book Book { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public BorrowStatus Status { get; set; } = BorrowStatus.Pending;
    }
}