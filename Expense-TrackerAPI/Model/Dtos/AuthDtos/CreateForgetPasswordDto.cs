using System.ComponentModel.DataAnnotations;

namespace Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth
{
    public class CreateForgetPasswordDto
    {
        [EmailAddress]
        public string EmailId { get; set; }
    }
}
