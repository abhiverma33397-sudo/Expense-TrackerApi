using System.ComponentModel.DataAnnotations;

namespace Expense_TrackerAPI.Model.Domain.Users
{
    public class ChangePassword
    {
        
        public int Id { get; set; }

        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
        
    }
}
