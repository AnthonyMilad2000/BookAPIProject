using BookAPIProject.Models;

namespace BookAPIProject.DTOs.Response
{
    public class BooksWithRelatedResponse
    {
        public string? BookName { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? CategoryId { get; set; }
        

        public IEnumerable<Book> Books { get; set; }
        public double TotalPage { get; set; } = 1;
        public int CurrentPage { get; set; } = 1;
    }
}
