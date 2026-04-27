
using System.ComponentModel.DataAnnotations;

namespace Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth
{
    public class CreateLoginDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string EmailId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(10, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 10 characters")]
        public string Password { get; set; } = string.Empty;
    }
}