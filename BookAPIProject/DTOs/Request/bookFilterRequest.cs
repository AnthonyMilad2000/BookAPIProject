
using BookAPIProject.Models;
namespace BookAPIProject.DTOs.Request
{
    public class bookFilterRequest
    {
        public string? BookName { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? CategoryId { get; set; }
        public bool? IsHot { get; set; }
        public bool? IsLowQuantity { get; set; }
       

        public int page { get; set; } = 1;

    }
}
