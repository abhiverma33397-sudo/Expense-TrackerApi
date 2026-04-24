using Expense_TrackerAPI.Model.Domain.Users;

namespace Expense_TrackerAPI.Data.Sevices.MailServices
{
    public class MailMessage
    {
        
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string EmailId { get; }
    }
}
