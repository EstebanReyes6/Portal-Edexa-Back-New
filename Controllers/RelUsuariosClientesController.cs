using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Edexa.Models;

namespace Tork.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class RelUsuariosClientesController : ControllerBase
    {
        private readonly PtxEdexaContext _context;

        public RelUsuariosClientesController(PtxEdexaContext context)
        {
            _context = context;
        }

        // GET: api/RelUsuariosClientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RelUsuariosCliente>>> GetRelUsuariosClientes()
        {
            return await _context.RelUsuariosClientes.ToListAsync();
        }

        // GET: api/RelUsuariosClientes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RelUsuariosCliente>> GetRelUsuariosCliente(int id)
        {
            var relUsuariosCliente = await _context.RelUsuariosClientes.FindAsync(id);

            if (relUsuariosCliente == null)
            {
                return NotFound();
            }

            return relUsuariosCliente;
        }




        // PUT: api/RelUsuariosClientes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRelUsuariosCliente(int id, RelUsuariosCliente relUsuariosCliente)
        {
            if (id != relUsuariosCliente.IdRel)
            {
                return BadRequest();
            }

            _context.Entry(relUsuariosCliente).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RelUsuariosClienteExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/RelUsuariosClientes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RelUsuariosCliente>> PostRelUsuariosCliente(RelUsuariosCliente relUsuariosCliente)
        {
            // Verificar si ya existe una relación igual
            var existe = await _context.RelUsuariosClientes.AnyAsync(r =>
                r.IdUsuario == relUsuariosCliente.IdUsuario &&
                r.NitCliente.Trim() == relUsuariosCliente.NitCliente.Trim() &&
                r.IdCeco.Trim() == relUsuariosCliente.IdCeco.Trim()
            );


            if (existe)
            {
                return Conflict("La relación ya existe.");
            }

            _context.RelUsuariosClientes.Add(relUsuariosCliente);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRelUsuariosCliente", new { id = relUsuariosCliente.IdRel }, relUsuariosCliente);
        }


        // DELETE: api/RelUsuariosClientes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRelUsuariosCliente(int id)
        {
            var relUsuariosCliente = await _context.RelUsuariosClientes.FindAsync(id);
            if (relUsuariosCliente == null)
            {
                return NotFound();
            }

            _context.RelUsuariosClientes.Remove(relUsuariosCliente);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("EliminarRelacion/{idUsuario}/{nitCliente}/{idCeco}")]
public async Task<IActionResult> DeleteRelacionCeco(int idUsuario, string nitCliente, string idCeco)
{
    try
    {
                var relacion = await _context.RelUsuariosClientes
             .FirstOrDefaultAsync(r =>
                 r.IdUsuario == idUsuario &&
                 r.NitCliente.ToLower() == nitCliente.ToLower() &&
                 r.IdCeco.ToLower() == idCeco.ToLower()
             );

                if (relacion == null)
        {
            // opción A (silenciosa): return NoContent();
            // opción B (explícita): return NotFound(new { message = "La relación no existe." });
            return NoContent();
        }

        _context.RelUsuariosClientes.Remove(relacion);
        await _context.SaveChangesAsync();

        return NoContent();
    }
    catch (Exception ex)
    {
        // si usas ILogger, aquí logueas
        return StatusCode(500, new
        {
            message = "Error eliminando la relación.",
            detail = ex.Message
        });
    }
}

        private bool RelUsuariosClienteExists(int id)
        {
            return _context.RelUsuariosClientes.Any(e => e.IdRel == id);
        }
    }
}
