using System.ComponentModel.DataAnnotations;

namespace Expense_TrackerAPI.Model.Domain.Users
{
    public class Login
    {
        
        public int Id { get; set; }
        public string EmailId { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }    
     
    }
}
