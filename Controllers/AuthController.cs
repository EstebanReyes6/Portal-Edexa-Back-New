

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tork.Models.DTOS.Request;
using Tork.Services.Interface;


[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly AuthInterface _authService;

    public AuthController(AuthInterface authService)
    {
        _authService = authService;
    }

    [HttpPost]
    public async Task<ActionResult> Login(loginDto loginDTO)
    {
        try
        {
            var response = await _authService.Login(loginDTO);
            return Ok(response.Token);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);

        }
    }
}

