
using Expense_TrackerAPI.Data.Sevices.MailServices;

namespace Expense_TrackerAPI.Data.Services.MailServices
{
    public interface IMailServices
    {
        Task SendEmail(MailMessage mailMessage);
    }
}