using Expense_TrackerAPI.Model;
using MailKit.Net.Smtp;
using MimeKit;


namespace Expense_TrackerAPI.Data.Sevices.MailServices
{
    public class MailServices : IMailServices
    {
        private readonly IConfiguration _configuration;

        public MailServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        public async Task SendMail(MailMessage email)
        {
            var from = _configuration["EmailSettings:Email"];
            var password = _configuration["EmailSettings:Password"];
            var host = _configuration["EmailSettings:Host"];
            var port = _configuration.GetValue<int>("EmailSettings:Port");

            var fromMail = new MailboxAddress("Abhishek", from);


            var message = new MimeMessage();
            message.From.Add(fromMail);
            message.To.Add(MailboxAddress.Parse(email.To));
            message.Subject = email.Subject;
            message.Body = new TextPart("html")
            {
                Text = email.Body
            }

            using var client = new SmtpClient();

            await client.ConnectAsync(host, port,
            MailKit.Security.SecureSocketOptions.StartTls);

            await client.AuthenticateAsync(from, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);


        }

    }
}

