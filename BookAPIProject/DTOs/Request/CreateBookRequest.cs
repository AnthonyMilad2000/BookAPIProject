using BookAPIProject.Models;

namespace BookAPIProject.DTOs.Request
{
    public class CreateBookRequest
    {
        public string Name { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool Status { get; set; }
        public int? Year { get; set; }
        public IFormFile MainImage { get; set; }
        public decimal Discount { get; set; }
        public List<IFormFile>? SubImages { get; set; }
        public int PublisherId { get; set; }
        public int CategoryId { get; set; }

    }
}
