using BookAPIProject.Data;
using BookAPIProject.Models;
using BookAPIProject.Repositories;
using BookAPIProject.Repositories.IRepository;
using BookAPIProject.Utilites;
using BookAPIProject.Utilites.DBSeeder;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Stripe;
using System.Text;
namespace BookAPIProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(option =>
            {
                option.User.RequireUniqueEmail = true;
                option.Password.RequiredLength = 8;
                option.Password.RequireNonAlphanumeric = false;
                option.SignIn.RequireConfirmedEmail = true;
            })
           .AddEntityFrameworkStores<ApplicationDbContext>()
           .AddDefaultTokenProviders();
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Identity/Account/Login"; // Customize login path
                options.AccessDeniedPath = "/Identity/Account/AccessDenied"; // Customize access denied path
                                                                             // ... other cookie options ...
            });


            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
               ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.RegisterConfiguration();

            builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("Stripe"));
            StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];
            // External Login With Google
            builder.Services.AddAuthentication()
           .AddGoogle("google", opt =>
           {
               var googleAuth = builder.Configuration.GetSection("Authentication:Google");
               opt.ClientId = googleAuth["ClientId"]??"";
               opt.ClientSecret = googleAuth["ClientSecret"]?? "";
               opt.SignInScheme = IdentityConstants.ExternalScheme;
           });

            // External Login With FaceBook
            builder.Services.AddAuthentication().AddFacebook(facebookOptions =>
            {
                facebookOptions.AppId = builder.Configuration["Authentication:Facebook:AppId"]??"";
                facebookOptions.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"] ?? "";
            });

            builder.Services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateLifetime = true,
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = "https://localhost:7053",
                        ValidAudience = "https://localhost:7053",
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("DncX9Rmsv4KOIiRo81jQc15zVp9FHiNJ"))
                    };
                });
               
                   


                    var app = builder.Build();
            using (var scop = app.Services.CreateScope())
            {
                var initializer = scop.ServiceProvider.GetRequiredService<IInitializer>();
                initializer.Initialize();

            }
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }


            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
