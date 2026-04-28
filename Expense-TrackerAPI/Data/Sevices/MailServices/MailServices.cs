
using Expense_TrackerAPI.Data.Sevices.MailServices;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Expense_TrackerAPI.Data.Services.MailServices
{
    public class MailServices : IMailServices
    {
        private readonly IConfiguration _configuration;

        public MailServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmail(MailMessage mailMessage)
        {
            var email = new MimeMessage();

            email.From.Add(
                MailboxAddress.Parse(
                    _configuration["EmailSettings:Email"]));

            email.To.Add(
                MailboxAddress.Parse(mailMessage.To));

            email.Subject = mailMessage.Subject;

            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = mailMessage.Body
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _configuration["EmailSettings:Host"],
                int.Parse(_configuration["EmailSettings:Port"]),
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                _configuration["EmailSettings:Email"],
                _configuration["EmailSettings:Password"]);

            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}