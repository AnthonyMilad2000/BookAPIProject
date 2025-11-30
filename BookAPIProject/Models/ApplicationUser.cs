using Microsoft.AspNetCore.Identity;

namespace BookAPIProject.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
    }
}
