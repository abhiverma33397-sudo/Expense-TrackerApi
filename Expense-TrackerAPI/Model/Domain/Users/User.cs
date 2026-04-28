using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Expense_TrackerAPI.Model.Domain.Users
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string EmailId { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public bool IsVerified { get; set; }

        
        public ICollection<OtpVerify> OtpVerifies { get; set; }
            = new List<OtpVerify>();
    }
}