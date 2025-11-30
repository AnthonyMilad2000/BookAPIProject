using BookAPIProject.DTOs.Request;
using BookAPIProject.Models;
using BookAPIProject.Repositories.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace BookAPIProject.Controllers
{
    [Area("Customer")]
    [Route("api/[controller]/[area]")]
    [ApiController]
    [Authorize]
    public class FavoritesController : ControllerBase
    {
        private readonly IRepository<Favorite> _favoriteRepository;
        private readonly IRepository<Book> _bookRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public FavoritesController(
            IRepository<Favorite> favoriteRepository,
            IRepository<Book> bookRepository,
            UserManager<ApplicationUser> userManager)
        {
            _favoriteRepository = favoriteRepository;
            _bookRepository = bookRepository;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetFavorites(CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound(new { error = "User not found" });

            var favorites = await _favoriteRepository.GetAsync(
                e => e.ApplicationUserId == user.Id,
                include: new Expression<Func<Favorite, object>>[] { e => e.Book },
                cancellationToken: cancellationToken
            );

            return Ok(favorites.Select(f => new
            {
                f.BookId,
                f.Book.Name,
                f.Book.Description,
                f.AddedAt
            }));
        }

        [HttpPost]
        public async Task<IActionResult> AddToFavorites([FromBody] AddFavoriteRequest request, CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound(new { error = "User not found" });

            var book = await _bookRepository.GetOneAsync(b => b.Id == request.BookId);
            if (book == null) return NotFound(new { error = "Book not found" });

            var existing = await _favoriteRepository.GetOneAsync(
                f => f.BookId == request.BookId && f.ApplicationUserId == user.Id,
                cancellationToken: cancellationToken
            );

            if (existing != null)
                return BadRequest(new { error = "Book is already in favorites" });

            var favorite = new Favorite
            {
                BookId = request.BookId,
                ApplicationUserId = user.Id
            };

            await _favoriteRepository.CreateAsync(favorite, cancellationToken);
            await _favoriteRepository.CommitAsync(cancellationToken);

            return Ok(new { success = true, message = "Book added to favorites" });
        }

        [HttpDelete("{bookId}")]
        public async Task<IActionResult> RemoveFavorite(int bookId, CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound(new { error = "User not found" });

            var favorite = await _favoriteRepository.GetOneAsync(
                f => f.BookId == bookId && f.ApplicationUserId == user.Id,
                cancellationToken: cancellationToken
            );

            if (favorite == null) return NotFound(new { error = "Book not in favorites" });

            _favoriteRepository.Delete(favorite);
            await _favoriteRepository.CommitAsync(cancellationToken);

            return Ok(new { success = true, message = "Book removed from favorites" });
        }
    }
}
