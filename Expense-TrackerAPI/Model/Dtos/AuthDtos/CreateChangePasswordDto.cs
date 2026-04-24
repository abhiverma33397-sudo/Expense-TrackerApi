using System.ComponentModel.DataAnnotations;

namespace Expense_TrackerAPI.Model.Dtos.AuthDtos
{
    public class CreateChangePasswordDto
    {
        [Required]
        public string OldPassword { get; set; }

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; }

        [Required]
        [Compare("NewPassword", ErrorMessage = "NewPassword and ConfirmPassword do not match")]
        public string ConfirmPassword { get; set; }
    }
}