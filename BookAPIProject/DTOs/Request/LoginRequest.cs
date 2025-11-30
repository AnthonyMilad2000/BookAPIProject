using System.ComponentModel.DataAnnotations;

namespace BookAPIProject.DTOs.Request
{
    public class LoginRequest
    {
        [Required]
        public string UserNameOREmail { get; set; } = string.Empty;
        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}
