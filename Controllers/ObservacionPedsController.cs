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
    public class ObservacionPedsController : ControllerBase
    {
        private readonly PtxEdexaContext _context;

        public ObservacionPedsController(PtxEdexaContext context)
        {
            _context = context;
        }

        // GET: api/ObservacionPeds
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ObservacionPed>>> GetObservacionPeds()
        {
            return await _context.ObservacionPeds.ToListAsync();
        }

        // GET: api/ObservacionPeds/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ObservacionPed>> GetObservacionPed(int id)
        {
            var observacionPed = await _context.ObservacionPeds.FindAsync(id);

            if (observacionPed == null)
            {
                return NotFound();
            }

            return observacionPed;
        }

        [HttpGet("Pedido/{id}")]
        public async Task<ActionResult<IEnumerable<ObservacionPed>>> GetObservacionesPorPedido(int id)
        {
            var observaciones = await _context.ObservacionPeds
                                              .Where(o => o.Pedido == id)
                                              .ToListAsync();

            if (observaciones == null || !observaciones.Any())
            {
                return NotFound();
            }

            return Ok(observaciones);
        }


        // PUT: api/ObservacionPeds/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutObservacionPed(int id, ObservacionPed observacionPed)
        {
            if (id != observacionPed.Id)
            {
                return BadRequest();
            }

            _context.Entry(observacionPed).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ObservacionPedExists(id))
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

        // POST: api/ObservacionPeds
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ObservacionPed>> PostObservacionPed(ObservacionPed observacionPed)
        {
            if (observacionPed.FechaRegistro == default || observacionPed.FechaRegistro == DateTime.MinValue)
            {
                observacionPed.FechaRegistro = DateTime.Now;
            }

            _context.ObservacionPeds.Add(observacionPed);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetObservacionPed", new { id = observacionPed.Id }, observacionPed);
        }


        // DELETE: api/ObservacionPeds/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteObservacionPed(int id)
        {
            var observacionPed = await _context.ObservacionPeds.FindAsync(id);
            if (observacionPed == null)
            {
                return NotFound();
            }

            _context.ObservacionPeds.Remove(observacionPed);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ObservacionPedExists(int id)
        {
            return _context.ObservacionPeds.Any(e => e.Id == id);
        }
    }
}
