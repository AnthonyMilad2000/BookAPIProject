using System.ComponentModel.DataAnnotations;

namespace BookAPIProject.Models.ViewModels
{
    public class ResendEmailConfirmationVM
    {
        public int Id { get; set; }

        [Required]
        public string UserNameOREmail { get; set; } = string.Empty;
    }
}
