using System.ComponentModel.DataAnnotations;

namespace Expense_TrackerAPI.Model.Dtos.AuthDtos.Auth
{
    public class CreateLoginDto
    {
        [EmailAddress]
        public string EmailId { get; set; }
        public string Password { get; set; }
    }
}
