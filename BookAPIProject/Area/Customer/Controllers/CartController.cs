using BookAPIProject.Models;
using BookAPIProject.Repositories.IRepository;
using BookAPIProject.Utilites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stripe.Checkout;
using System.Linq.Expressions;

namespace BookAPIProject.Area.Customer.Controllers
{
    [Area("Customer")]
    [Route("api/[controller]/[area]")]
    [ApiController]
    [Authorize]

    public class CartController : ControllerBase
    {
        private UserManager<ApplicationUser> _userManager;
        private IRepository<Cart> _cartRepository;
        private readonly IRepository<Book> _bookRepository;
        private readonly IRepository<Promotion> _promotionRepository;

        public CartController(UserManager<ApplicationUser> userManager, IRepository<Cart> cartRepository,
            IRepository<Book> bookRepository, IRepository<Promotion> promotionRepository)
        {
            _userManager = userManager;
            _cartRepository = cartRepository;
            _bookRepository = bookRepository;
            _promotionRepository = promotionRepository;
        }

        [HttpGet("cart")]
        public async Task<IActionResult> GetCart([FromQuery] string? code, CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound(new { message = "User not found" });

            var booksInCart = await _cartRepository.GetAsync(
                e => e.ApplicationUserId == user.Id,
                include: new Expression<Func<Cart, object>>[] { e => e.Book },
                cancellationToken: cancellationToken
            );

            if (string.IsNullOrWhiteSpace(code))
            {
                return Ok(new
                {
                    success = true,
                    cart = booksInCart
                });
            }

            var promotion = await _promotionRepository.GetOneAsync(
                e => e.Code == code,
                cancellationToken: cancellationToken
            );

            if (promotion == null)
                return BadRequest(new { error = "Invalid or expired promotion" });

            var productInCart = booksInCart.FirstOrDefault(e => e.BookId == promotion.BookId);

            if (productInCart == null)
                return BadRequest(new { error = "Promotion not valid for this book" });

            if (promotion.IsValid && promotion.ValidTo > DateTime.UtcNow && promotion.MaxUsage > 0)
            {
                productInCart.Price -= productInCart.Price * (promotion.Discount / 100);
                promotion.MaxUsage -= 1;
                await _cartRepository.CommitAsync(cancellationToken);

                return Ok(new
                {
                    success = true,
                    message = "Promotion applied successfully",
                    cart = booksInCart
                });
            }

            return BadRequest(new { error = "Invalid or expired promotion" });
        }

        [HttpPost("cart/add")]
        public async Task<IActionResult> AddToCart([FromForm] int bookId, [FromQuery] int count, CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound(new { error = "User not found" });

            var bookInDb = await _bookRepository.GetOneAsync(e => e.Id == bookId, cancellationToken: cancellationToken);
            if (bookInDb == null) return NotFound(new { error = "Book not found" });

            var cart = await _cartRepository.GetOneAsync(
                e => e.BookId == bookId && e.ApplicationUserId == user.Id,
                cancellationToken: cancellationToken
            );

            if (cart != null)
            {
                cart.Count += count;
            }
            else
            {
                await _cartRepository.CreateAsync(new Cart
                {
                    ApplicationUserId = user.Id,
                    BookId = bookId,
                    Count = count,
                    Price = bookInDb.Price
                }, cancellationToken);
            }

            await _cartRepository.CommitAsync(cancellationToken);

            return Ok(new
            {
                success = true,
                message = "Book added to cart successfully"
            });
        }


        [HttpPost("cart/increment")]
        public async Task<IActionResult> IncrementCount([FromForm] int bookId, CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound(new { error = "User not found" });

            var cart = await _cartRepository.GetOneAsync(
                e => e.BookId == bookId && e.ApplicationUserId == user.Id,
                cancellationToken: cancellationToken
            );

            if (cart == null) return NotFound(new { error = "Cart item not found" });

            cart.Count += 1;
            await _cartRepository.CommitAsync(cancellationToken);

            return Ok(new
            {
                success = true,
                message = "Book count incremented",
                count = cart.Count
            });
        }

        [HttpPost("cart/decrement")]
        public async Task<IActionResult> DecrementCount([FromForm] int bookId, CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound(new { error = "User not found" });

            var cart = await _cartRepository.GetOneAsync(
                e => e.BookId == bookId && e.ApplicationUserId == user.Id,
                cancellationToken: cancellationToken
            );

            if (cart == null) return NotFound(new { error = "Cart item not found" });

            if (cart.Count > 1)
                cart.Count -= 1;

            await _cartRepository.CommitAsync(cancellationToken);

            return Ok(new
            {
                success = true,
                message = "Book count decremented",
                count = cart.Count
            });
        }

        [HttpDelete("cart/delete")]
        public async Task<IActionResult> DeleteBook([FromForm] int bookId, CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound(new { error = "User not found" });

            var cart = await _cartRepository.GetOneAsync(
                e => e.BookId == bookId && e.ApplicationUserId == user.Id,
                cancellationToken: cancellationToken
            );

            if (cart == null) return NotFound(new { error = "Book not found in cart" });

            _cartRepository.Delete(cart);
            await _cartRepository.CommitAsync(cancellationToken);

            return Ok(new
            {
                success = true,
                message = "Book removed from cart successfully"
            });
        }

        [HttpPost("cart/pay")]
        public async Task<IActionResult> Pay([FromForm] CancellationToken cancellationToken)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound(new { error = "User not found" });

            var cart = await _cartRepository.GetAsync(
                e => e.ApplicationUserId == user.Id,
                include: new Expression<Func<Cart, object>>[] { e => e.Book },
                cancellationToken: cancellationToken,
                tracked: false
            );

            if (cart == null || !cart.Any())
                return BadRequest(new { error = "Cart is empty" });

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                SuccessUrl = $"{Request.Scheme}://{Request.Host}/checkout/success",
                CancelUrl = $"{Request.Scheme}://{Request.Host}/checkout/cancel",
            };

            foreach (var item in cart)
            {
                options.LineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "egp",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Book.Name,
                            Description = item.Book.Description,
                        },
                        UnitAmount = (long)(item.Price * 100),
                    },
                    Quantity = item.Count,
                });
            }

            var service = new SessionService();
            var session = service.Create(options);

            return Ok(new
            {
                success = true,
                url = session.Url
            });
        }

    }
}
