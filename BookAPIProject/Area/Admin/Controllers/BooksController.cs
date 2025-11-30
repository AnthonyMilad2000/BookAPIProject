using BookAPIProject.DTOs.Request;
using BookAPIProject.DTOs.Response;
using BookAPIProject.Models;
using BookAPIProject.Repositories.IRepository;
using BookAPIProject.Utilites;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using System.Threading;

namespace BookAPIProject.Area.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/[controller]/[area]")]
    [ApiController]
    [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE},{SD.EMPLOYEE_ROLE}")]

    //[Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE}, {SD.ADMIN_ROLE},{SD.EMPLOYEE_ROLE}")]

    public class BooksController : ControllerBase
    {
        private readonly IRepository<Book> _bookRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<Publisher> _publisherRepository;
        private readonly IRepository<BookImage> _bookImageRepository;

        public BooksController(
            IRepository<Book> bookRepository,
            IRepository<Category> categoryRepository,
            IRepository<Publisher> publisherRepository,
            IRepository<BookImage> bookImageRepository)
        {
            _bookRepository = bookRepository;
            _categoryRepository = categoryRepository;
            _publisherRepository = publisherRepository;
            _bookImageRepository = bookImageRepository;
        }
        [HttpPost("Get")]
        public async Task<IActionResult> Get(bookFilterRequest bookFilterRequest,CancellationToken cancellationToken)
        {
            var books = await _bookRepository.GetAsync(
               include: new Expression<Func<Book, object>>[]
               {
            m => m.SubImages,
               },
               cancellationToken: cancellationToken
           );
            BooksWithRelatedResponse booksWithRelatedResponse = new();
            #region Filter
            if (bookFilterRequest.BookName is not null)
            {
                books = books.Where(e => e.Name.Contains(bookFilterRequest.BookName));
                booksWithRelatedResponse.BookName = bookFilterRequest.BookName;
            }

            if (bookFilterRequest.MinPrice > 0)
            {
                books = books.Where(e => e.Price - e.Price * (e.Discount / 100) > bookFilterRequest.MinPrice);
                booksWithRelatedResponse.MinPrice = bookFilterRequest.MinPrice;
            }

            if (bookFilterRequest.MaxPrice > 0)
            {
                books = books.Where(e => e.Price - e.Price * (e.Discount / 100) < bookFilterRequest.MaxPrice);
                booksWithRelatedResponse.MaxPrice = bookFilterRequest.MaxPrice;
            }

            if (bookFilterRequest.CategoryId > 0)
            {
                books = books.Where(e => e.CategoryId == bookFilterRequest.CategoryId);
                booksWithRelatedResponse.CategoryId = bookFilterRequest.CategoryId;
            }



            #endregion

            #region Pagination

            var totalPages = Math.Ceiling(books.Count() / 8.0);
            books = books.Skip((bookFilterRequest.page - 1) * 8).Take(8);
            booksWithRelatedResponse.Books = books.AsEnumerable();
            booksWithRelatedResponse.TotalPage = totalPages;
            booksWithRelatedResponse.CurrentPage = bookFilterRequest.page;

            #endregion

            return Ok(booksWithRelatedResponse);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetOne(
                expression: x => x.Id == id,cancellationToken: cancellationToken);

            if (book is null)
                return NotFound();

            return Ok(new
            {
                Book = book,
                BookImages = await _bookImageRepository.GetAsync(e => e.BookId == id,cancellationToken: cancellationToken),

            });
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create(
            [FromForm] CreateBookRequest bookRequest,
            CancellationToken cancellationToken)
        {
            var book = bookRequest.Adapt<Book>();

            if (bookRequest.MainImage != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(bookRequest.MainImage.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/product_images", fileName);
                using (var stream = System.IO.File.Create(path))
                {
                    await bookRequest.MainImage.CopyToAsync(stream, cancellationToken);
                }
                book.MainImage = fileName;
            }
            if (bookRequest.SubImages != null && bookRequest.SubImages.Any())
            {
                book.SubImages = new List<BookImage>();
                foreach (var img in bookRequest.SubImages)
                {
                    var subFileName = Guid.NewGuid() + Path.GetExtension(img.FileName);
                    var subPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/product_images//product_sub_images", subFileName);
                    using (var stream = System.IO.File.Create(subPath))
                    {
                        await img.CopyToAsync(stream, cancellationToken);
                    }
                    book.SubImages.Add(new BookImage { ImagePath = subFileName });
                }
            }

            await _bookRepository.CreateAsync(book, cancellationToken);
            await _bookRepository.CommitAsync(cancellationToken);

            
            



            return CreatedAtAction(nameof(GetOne), new { book.Id }, new
            {
                success_notification = "Add Book Successfully"
            });
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, [FromForm] UpdateBookRequest updateBookRequest, CancellationToken cancellationToken)
        {
            var oldBook = await _bookRepository.GetOne(
               expression: x => x.Id == id,
               include: new Expression<Func<Book, object>>[]
               {
                    m => m.SubImages,
                   
               },
               cancellationToken: cancellationToken
           );

            if (oldBook == null)
                return NotFound();

            oldBook.Name = updateBookRequest.Name;
            oldBook.AuthorName = updateBookRequest.AuthorName;
            oldBook.Year = updateBookRequest.Year;
            oldBook.Description = updateBookRequest.Description;
            oldBook.Price = updateBookRequest.Price;
            oldBook.Status = Request.Form["Status"] == "true";
            oldBook.CategoryId = updateBookRequest.CategoryId;
            oldBook.PublisherId = updateBookRequest.PublisherId;

            if (updateBookRequest.MainImage != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(updateBookRequest.MainImage.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//product_images", fileName);
                using (var stream = System.IO.File.Create(path))
                {
                    updateBookRequest.MainImage.CopyTo(stream);
                }
                oldBook.MainImage = fileName;
            }
            if (updateBookRequest.SubImages != null && updateBookRequest.SubImages.Any())
            {
                foreach (var img in updateBookRequest.SubImages)
                {
                    var subFileName = Guid.NewGuid() + Path.GetExtension(img.FileName);
                    var subPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//product_images//product_sub_images", subFileName);
                    using (var stream = System.IO.File.Create(subPath))
                    {
                        img.CopyTo(stream);
                    }
                    oldBook.SubImages.Add(new BookImage { ImagePath = subFileName });
                }
            }

            await _bookRepository.CommitAsync( cancellationToken);

            return CreatedAtAction(nameof(GetOne), new { oldBook.Id }, new
            {
                success_notification = "Update Book Successfully"
            });
        }


        [HttpDelete("{id}")]
         public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetOne(x => x.Id == id, cancellationToken: cancellationToken);
            _bookRepository.Delete(book);
            await _bookRepository.CommitAsync(cancellationToken: cancellationToken);
            return CreatedAtAction(nameof(GetOne), new { book.Id }, new
            {
                success_notification = "Deleted Book Successfully"
            });

        }
    }
}
