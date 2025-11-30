namespace BookAPIProject.Models { 

public class Book
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool Status { get; set; }
    public string? MainImage { get; set; } 
    public double? Rate { get; set; } 
    public decimal Discount { get; set; }
    public ICollection<BookImage> SubImages { get; set; } = new List<BookImage>();
    public Publisher Publisher { get; set; }

    public int CategoryId { get; set; }
    public int Year { get; set; }
    public int PublisherId { get; set; }
    public Category Category { get; set; } 

   

    }
}