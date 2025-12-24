using Dropi_Dev.JwtSetup;
using Dropi_Dev.Models.CustomResponses;
using Edexa.Models;
using Tork.Models.DTOS.Request;
using Tork.Services.Interface;
using Microsoft.EntityFrameworkCore;
public class AuthService : AuthInterface
{
    private readonly JWTUtils _jwtUtils;
    private readonly PtxEdexaContext _context;
    private readonly EncryptUtilities _encryptUtilities;


    public AuthService(JWTUtils jwtUtils, PtxEdexaContext context, EncryptUtilities encryptUtilities)
    {
        _jwtUtils = jwtUtils;
        _context = context;
        _encryptUtilities = encryptUtilities;
    }


    public async Task<AuthResponse> Login(loginDto loginDto)
    {

        var correoLimpiado = loginDto.correo?.Trim();

        if (string.IsNullOrEmpty(correoLimpiado))
        {
            throw new InvalidOperationException("El correo no puede estar vacío");
        }

        var usuarioEncontrado = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Correo == correoLimpiado);

        if (usuarioEncontrado == null)
        {
            throw new InvalidOperationException("Correo o contraseña incorrectos");
        }

        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, usuarioEncontrado.Password);
        if (!isPasswordValid)
        {
            throw new InvalidOperationException("Correo o contraseña incorrectos");
        }

        return new AuthResponse
        {
            Correo = usuarioEncontrado.Correo,
            Token = _jwtUtils.generarJWT(usuarioEncontrado), 
            NombreUsuario = usuarioEncontrado.Nombre
        };
    }



}

