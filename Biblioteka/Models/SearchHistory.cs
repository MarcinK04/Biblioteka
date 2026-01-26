using Biblioteka.Models;

namespace Biblioteka.Models
{
    public class SearchHistory
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }

        public string Query { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
