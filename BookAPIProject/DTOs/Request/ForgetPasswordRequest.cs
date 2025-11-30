using System.ComponentModel.DataAnnotations;

namespace BookAPIProject.DTOs.Request
{
    public class ForgetPasswordRequest
    {
        [Required]
        public string UserNameOREmail { get; set; } = string.Empty;
    }
}
