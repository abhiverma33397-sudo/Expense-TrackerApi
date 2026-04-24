namespace Expense_TrackerAPI.Data.Sevices.MailServices
{
    public interface IMailServices
    {
        Task SendMail(MailMessage message);
    }
}
