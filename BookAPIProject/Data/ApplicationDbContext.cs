using Microsoft.EntityFrameworkCore;
using BookAPIProject.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace BookAPIProject.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Category> Category { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookImage> BookImages { get; set; }

        public DbSet<ApplicationUserOTP> ApplicationUserOTPs { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<BookAPIProject.Models.ViewModels.ValidateOTP> ValidateOTP { get; set; } = default!;
        public DbSet<BookAPIProject.Models.ViewModels.NewPasswordVM> NewPasswordVM { get; set; } = default!;

        public DbSet<Favorite> Favorites { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);
        //    optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=Cinema;Integrated Security=True;TrustServerCertificate=True;");
        //}
    }
}
