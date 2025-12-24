using MimeKit;
using Tork.Models.DTOS.Request;
using MailKit.Net.Smtp;

namespace Tork.Services
{
    public class EmailService
    {
        public async Task SendEmailAsync(EmailRequest request)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse("desarrollo@edexa.com.co"));
            email.To.Add(MailboxAddress.Parse(request.ToEmail));
            email.Subject = request.Subject;

            var builder = new BodyBuilder
            {
                HtmlBody = request.Body
            };

            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync("smtp.office365.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync("desarrollo@edexa.com.co", "SFedexa2025+");
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
