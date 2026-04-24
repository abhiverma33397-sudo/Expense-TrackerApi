using System.ComponentModel.DataAnnotations;

namespace Expense_TrackerAPI.Model.Domain.Users
{
    public class ForgetPassword
    {
        
        public int Id { get; set; }
        public string Email { get; set; }
    }
}
