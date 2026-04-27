using System.ComponentModel.DataAnnotations.Schema;

namespace Expense_TrackerAPI.Model.Domain.Users
{
    public class OtpVerify
    {
       
        public int Id { get; set; }
        public string EmailId { get; set; }
        public int OtpCode { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiryTime { get; set; }
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
