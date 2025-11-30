using System.Text.Json.Serialization;

namespace BookAPIProject.Models
{
    public class BookImage
    {
        public int Id { get; set; }
        public string ImagePath { get; set; }

        public int BookId { get; set; }

        [JsonIgnore]
        public Book Book { get; set; }
    }
}
