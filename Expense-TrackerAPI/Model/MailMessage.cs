namespace Expense_TrackerAPI.Model
{
    public class MailMessage
    {
        public MailMessage(string emailId)
        {
            EmailId = emailId;
        }

        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string EmailId { get; }
    }
}
