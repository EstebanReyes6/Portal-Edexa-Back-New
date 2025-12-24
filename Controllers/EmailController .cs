using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tork.Models.DTOS.Request;
using Tork.Services;

namespace Tork.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly EmailService _emailService;

        public EmailController()
        {
            _emailService = new EmailService();
        }

        [HttpPost("enviar")]
        public async Task<IActionResult> EnviarCorreo([FromBody] EmailRequest request)
        {
            try
            {
                await _emailService.SendEmailAsync(request);
                return Ok(new { message = "Correo enviado correctamente" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al enviar el correo: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

    }
}
