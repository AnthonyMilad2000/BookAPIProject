using BookAPIProject.Models;
using BookAPIProject.Repositories;
using BookAPIProject.Repositories.IRepository;
using BookAPIProject.Utilites;
using BookAPIProject.Utilites.DBSeeder;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace BookAPIProject
{
    public static class AppConfiguration
    {
        public static void RegisterConfiguration(this IServiceCollection services)
        {
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddScoped<IRepository<Book>, Repository<Book>>();
            services.AddScoped<IRepository<Category>, Repository<Category>>();
            services.AddScoped<IRepository<Publisher>, Repository<Publisher>>();
            services.AddScoped<IRepository<Cart>, Repository<Cart>>();
            services.AddScoped<IRepository<Favorite>, Repository<Favorite>>();
            services.AddScoped<IRepository<Promotion>, Repository<Promotion>>();
            services.AddScoped<IRepository<BookImage>, Repository<BookImage>>();
            services.AddScoped<IRepository<ApplicationUserOTP>, Repository<ApplicationUserOTP>>();
            services.AddScoped<IInitializer, Initializer>();


        }

    }
}
