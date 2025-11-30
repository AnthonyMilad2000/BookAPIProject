using Microsoft.EntityFrameworkCore;

namespace BookAPIProject.Models
{
    [PrimaryKey(nameof(BookId), nameof(ApplicationUserId))]
    public class Favorite
    {
        public int BookId { get; set; }
        public Book Book { get; set; }

        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
