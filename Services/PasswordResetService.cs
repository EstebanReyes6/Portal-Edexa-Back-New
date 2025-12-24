using System;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Tork.Services
{
    public class PasswordResetService : IPasswordResetService
    {

        private readonly string _smtpHost = "smtp.tuservidor.com";  
        private readonly int _smtpPort = 587; 
        private readonly string _smtpUser = "tuusuario";
        private readonly string _smtpPassword = "tucontraseña";


        public string GenerateSecureToken()
        {
            var tokenBytes = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(tokenBytes);
            }
            return Convert.ToBase64String(tokenBytes);
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string token)
        {
            var resetLink = $"https://tusitio.com/restablecer-contraseña?token={token}";

            var message = new MailMessage();
            message.To.Add(new MailAddress(toEmail));
            message.Subject = "Restablecimiento de contraseña";
            message.Body = $"Haz clic en el siguiente enlace para restablecer tu contraseña: {resetLink}";
            message.IsBodyHtml = false;

            try
            {
                using (var smtp = new SmtpClient())
                {
                    smtp.Host = _smtpHost;
                    smtp.Port = _smtpPort;
                    smtp.Credentials = new NetworkCredential(_smtpUser, _smtpPassword);
                    smtp.EnableSsl = true; 


                    await smtp.SendMailAsync(message);
                }
            }
            catch (SmtpException smtpEx)
            {

                Console.WriteLine($"SMTP Error: {smtpEx.Message}");
                Console.WriteLine($"SMTP Error Code: {smtpEx.StatusCode}");
                if (smtpEx.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {smtpEx.InnerException.Message}");
                }

                throw new InvalidOperationException($"Error al enviar el correo electrónico: {smtpEx.Message}");
            }
            catch (Exception ex)
            {

                Console.WriteLine($"General Error: {ex.Message}");
                throw new InvalidOperationException("Error inesperado al intentar enviar el correo electrónico.");
            }
        }
    }
}
