namespace Tork.Services
{
    public interface IPasswordResetService
    {
        string GenerateSecureToken(); 
        Task SendPasswordResetEmailAsync(string toEmail, string token);
    }
}
