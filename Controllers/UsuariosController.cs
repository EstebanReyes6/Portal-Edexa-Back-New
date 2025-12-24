using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Edexa.Models;
using Edexa.Models.DTOS.Request;

namespace Tork.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly PtxEdexaContext _context;

        public UsuariosController(PtxEdexaContext context)
        {
            _context = context;
        }


        
        [HttpGet("UsersAll")]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            return await _context.Usuarios.ToListAsync();
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuariosId(string searchString)
        {
            if (string.IsNullOrEmpty(searchString))
            {
                return BadRequest("El parámetro de búsqueda no puede estar vacío.");
            }

            var usuariosEncontrados = await _context.Usuarios
                .Where(u => u.Nombre.Contains(searchString) || u.Correo.Contains(searchString))  
                .ToListAsync();

            if (usuariosEncontrados.Count == 0)
            {
                return NotFound("No se encontraron usuarios que coincidan con el criterio de búsqueda.");
            }

            return Ok(usuariosEncontrados);
        }




        // GET: api/Usuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }

            return usuario;
        }

        // PUT: api/Usuarios/5
        // PUT: api/Usuarios/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuario(int id, [FromBody] Usuario usuario)
        {
            var userDb = await _context.Usuarios.FindAsync(id);

            if (userDb == null)
                return NotFound("Usuario no encontrado.");

            // Solo actualizamos los campos permitidos para edición
            userDb.Nombre = usuario.Nombre;
            userDb.Correo = usuario.Correo;
            userDb.Estado = usuario.Estado;
            userDb.PedidoDiaInicial = usuario.PedidoDiaInicial;
            userDb.PedidoDiaFinal = usuario.PedidoDiaFinal;
            userDb.TipoUsuario = usuario.TipoUsuario;

            // NOTA: NO se toca Password, FechaRegistro, Pedidos ni Relaciones

            await _context.SaveChangesAsync();

            return Ok(userDb);
        }


        // POST: api/Usuarios
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Usuario>> PostUsuario(Usuario usuario)
        {
            usuario.Password = BCrypt.Net.BCrypt.HashPassword(usuario.Password);

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUsuario", new { id = usuario.Id }, usuario);
        }

        // DELETE: api/Usuarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("ChangePassword/{id}")]
        public async Task<IActionResult> ChangePassword(int id, [FromBody] ChangePasswordRequest request)
        {
            if (string.IsNullOrEmpty(request.OldPassword) ||
                string.IsNullOrEmpty(request.NewPassword) ||
                string.IsNullOrEmpty(request.ConfirmPassword))
            {
                return BadRequest("Todos los campos son obligatorios.");
            }

            if (request.NewPassword != request.ConfirmPassword)
            {
                return BadRequest("Las contraseñas nuevas no coinciden.");
            }

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound("Usuario no encontrado.");
            }

            var encryptor = new EncryptUtilities();

            if (!encryptor.VerifyPassword(request.OldPassword, usuario.Password))
            {
                return BadRequest("La contraseña actual no es válida.");
            }

            usuario.Password = encryptor.HashPassword(request.NewPassword);

            _context.Entry(usuario).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return Ok("Contraseña actualizada con éxito.");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error al actualizar contraseña: {ex.Message}");
            }
        }

        [HttpPut("admin/change-password/{userId}")]
        public async Task<IActionResult> AdminChangePassword(int userId, [FromBody] string newPassword)
        {
            var user = await _context.Usuarios.FindAsync(userId);
            if (user == null) return NotFound("Usuario no encontrado");

            var encryptUtilities = new EncryptUtilities();
            user.Password = encryptUtilities.HashPassword(newPassword);

            await _context.SaveChangesAsync();
            return Ok("Contraseña actualizada por el administrador");
        }



        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }
    }
}
