//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Tork.Models;

//namespace Tork.Controllers
//{
//    [Route("api/[controller]")]
//    [Authorize]
//    [ApiController]
//    public class OrdenServiciosController : ControllerBase
//    {
//        private readonly PtxFamiliaContext _context;

//        public OrdenServiciosController(PtxFamiliaContext context)
//        {
//            _context = context;
//        }

//        // GET: api/OrdenServicios
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<OrdenServicio>>> GetOrdenServicios()
//        {
//            return await _context.OrdenServicios.ToListAsync();
//        }

//        // GET: api/OrdenServicios/5
//        [HttpGet("{id}")]
//        public async Task<ActionResult<OrdenServicio>> GetOrdenServicio(int id)
//        {
//            var ordenServicio = await _context.OrdenServicios.FindAsync(id);

//            if (ordenServicio == null)
//            {
//                return NotFound();
//            }

//            return ordenServicio;
//        }

//        // PUT: api/OrdenServicios/5
//        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
//        [HttpPut("{id}")]
//        public async Task<IActionResult> PutOrdenServicio(int id, OrdenServicio ordenServicio)
//        {
//            if (id != ordenServicio.IdOrdenServicio)
//            {
//                return BadRequest();
//            }

//            _context.Entry(ordenServicio).State = EntityState.Modified;

//            try
//            {
//                await _context.SaveChangesAsync();
//            }
//            catch (DbUpdateConcurrencyException)
//            {
//                if (!OrdenServicioExists(id))
//                {
//                    return NotFound();
//                }
//                else
//                {
//                    throw;
//                }
//            }

//            return NoContent();
//        }

//        // POST: api/OrdenServicios
//        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
//        [HttpPost]
//        public async Task<ActionResult<OrdenServicio>> PostOrdenServicio(OrdenServicio ordenServicio)
//        {
//            try
//            {
//                _context.OrdenServicios.Add(ordenServicio);
//                await _context.SaveChangesAsync();

//                return CreatedAtAction("GetOrdenServicio", new { id = ordenServicio.IdOrdenServicio }, ordenServicio);
//            }
//            catch (Exception ex)
//            {
//                // Puedes loguearlo o devolver el error para depurar
//                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
//            }
            
//        }

//        // GET: api/OrdenServicios/ultimo-id
//        [HttpGet("ultimo-id")]
//        public async Task<ActionResult<int>> GetUltimoIdOrdenServicio()
//        {
//            var ultimoId = await _context.OrdenServicios
//                .OrderByDescending(o => o.IdOrdenServicio)
//                .Select(o => o.IdOrdenServicio)
//                .FirstOrDefaultAsync();

//            return Ok(ultimoId);
//        }


//        // DELETE: api/OrdenServicios/5
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> DeleteOrdenServicio(int id)
//        {
//            var ordenServicio = await _context.OrdenServicios.FindAsync(id);
//            if (ordenServicio == null)
//            {
//                return NotFound();
//            }

//            _context.OrdenServicios.Remove(ordenServicio);
//            await _context.SaveChangesAsync();

//            return NoContent();
//        }

//        private bool OrdenServicioExists(int id)
//        {
//            return _context.OrdenServicios.Any(e => e.IdOrdenServicio == id);
//        }
//    }
//}
