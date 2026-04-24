using System.ComponentModel.DataAnnotations.Schema;

namespace Expense_TrackerAPI.Model.Domain.Users
{
    public class OtpVerify
    {
       
        public int Id { get; set; }
        public int OtpCode { get; set; }
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
