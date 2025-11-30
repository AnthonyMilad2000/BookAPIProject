using System.ComponentModel.DataAnnotations;

namespace BookAPIProject.DTOs.Request
{
    public class ResendEmailConfirmationRequest
    {
        [Required]
        public string UserNameOREmail { get; set; } = string.Empty;
    }
}
