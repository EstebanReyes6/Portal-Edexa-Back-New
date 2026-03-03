using Edexa.Models;
using Edexa.Models.DTOS.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Tork.Models.DTOS.Request;

namespace Tork.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly PtxEdexaContext _context;
        private int? usuarioId;

        public PedidosController(PtxEdexaContext context)
        {
            _context = context;
        }

        // GET: api/Pedidos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
        {
            return await _context.Pedidos.ToListAsync();
        }

        // GET: api/Pedidos/5
        [HttpGet("BuscarPorPedido/{pedido}")]
        public async Task<ActionResult<Pedido>> GetPedidoPorNumero(int pedido)
        {
            var pedidoEncontrado = await _context.Pedidos
                .FirstOrDefaultAsync(p => p.Pedido1 == pedido);

            if (pedidoEncontrado == null)
            {
                return NotFound();
            }

            return pedidoEncontrado;
        }


        [HttpGet("siguiente-pedido")]
        public async Task<ActionResult<int>> GetSiguientePedido()
        {
            var maxPedido = await _context.Pedidos
                                         .MaxAsync(p => (int?)p.Pedido1)
                           ?? 0;
            return Ok(maxPedido + 1);
        }

        [HttpPost("lote")]
        public async Task<IActionResult> CrearLote(List<Pedido> pedidos)
        {
            try
            {
                _context.Pedidos.AddRange(pedidos);
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred: " + ex.Message);
            }
        }

        [HttpPut("modificar-pedido/{pedidoId}")]
        public async Task<IActionResult> ModificarPedido(int pedidoId, [FromBody] List<Pedido> nuevosItems)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Ejecutar SP para borrar ítems actuales del pedido
                await _context.Database.ExecuteSqlRawAsync("EXEC sp_ActualizarItemsPedido @p0", pedidoId);

                // 2. Insertar nuevos ítems
                foreach (var item in nuevosItems)
                {
                    item.Pedido1 = pedidoId;
                    item.Estado = 3;
                    item.FechaRegistro = DateTime.Now;

                    _context.Pedidos.Add(item);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok("Pedido actualizado.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, "Error al actualizar el pedido: " + ex.Message);
            }
        }



        [HttpPost("{pedido}")]
        public IActionResult EjecutarStoredProcedure(int pedido)
        {
            try
            {
                if (!int.TryParse(pedido.ToString(), out int validIdLista))
                {
                    return BadRequest("El parámetro idLista no es un número válido.");
                }

                var connectionString = _context.Database.GetDbConnection().ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_SiesaPTE", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@PedidoGenerar", validIdLista);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                return Ok(new { message = "Stored procedure ejecutado correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error al ejecutar el stored procedure: {ex.Message}" });
            }
        }

        


        // PUT: api/Pedidos/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPedido(int id, Pedido pedido)
        {
            if (id != pedido.IdRegistro)
            {
                return BadRequest();
            }

            _context.Entry(pedido).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PedidoExists(id))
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

        // POST: api/Pedidos
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Pedido>> PostPedido(Pedido pedido)
        {
            _context.Pedidos.Add(pedido);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (PedidoExists(pedido.IdRegistro))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetPedido", new { id = pedido.IdRegistro }, pedido);
        }

        // DELETE: api/Pedidos/5
        [HttpDelete("{pedido}")]
        public async Task<IActionResult> DeletePedido(int pedido)
        {
            // Busca todos los registros que tengan ese número de pedido
            var pedidosEncontrados = await _context.Pedidos
                .Where(p => p.Pedido1 == pedido)
                .ToListAsync();

            // Si no se encontró ninguno, devuelve 404
            if (pedidosEncontrados == null || !pedidosEncontrados.Any())
            {
                return NotFound();
            }

            // Elimina todos los registros encontrados
            _context.Pedidos.RemoveRange(pedidosEncontrados);
            await _context.SaveChangesAsync();

            return NoContent();
        }




        //ARREGLAR PARA QUE TRAIGA PEDIDOS POR EMPRESA O USUARIOS
        [HttpGet("ObtenerPedidos")]
        public async Task<IActionResult> ObtenerPedidos()
        {
            try
            {
                var pedidos = new List<listPedidoAllDTO>();

                var conn = _context.Database.GetDbConnection();
                await conn.OpenAsync();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM vAllPedidos order by pedido desc";
                    cmd.CommandType = CommandType.Text;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            pedidos.Add(new listPedidoAllDTO
                            {
                                Pedido = reader["pedido"] != DBNull.Value ? Convert.ToInt32(reader["pedido"]) : 0,
                                Estado = reader["estado"] != DBNull.Value ? Convert.ToInt32(reader["estado"]) : 0,
                                FechaRegistro = reader["fecha_registro"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_registro"]) : DateTime.MinValue,
                                FechaEstado = reader["fecha_estado"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_estado"]) : DateTime.MinValue,
                                PedidoSiesa = reader["pedido_siesa"]?.ToString(),
                                Empresa = reader["empresa"]?.ToString(),
                                CantidadItems = reader["cantidad_items"] != DBNull.Value ? Convert.ToInt32(reader["cantidad_items"]) : 0,
                                TotalValor = reader["total_valor"] != DBNull.Value ? Convert.ToDecimal(reader["total_valor"]) : 0m,
                                IdCentroCosto = reader["idcentrocosto"].ToString(),
                                NombreCentroCosto = reader["nombrecentrocosto"]?.ToString(),
                                Nombre = reader["Nombre"]?.ToString(),
                                id_empresa = reader["id_empresa"]?.ToString(),
                                oc = reader["OrdenCompra"]?.ToString()

                            });

                        }
                    }
                }

                await conn.CloseAsync();

                return Ok(pedidos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        [HttpGet("ObtenerPedidosAprobacion")]
        public async Task<IActionResult> ObtenerPedidos(int idUsuario)
        {
            try
            {
                var pedidos = new List<listPedidoAllDTO>();

                var conn = _context.Database.GetDbConnection();
                await conn.OpenAsync();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "sp_pedAprobacion";
                    cmd.CommandType = CommandType.StoredProcedure;

                    var param = cmd.CreateParameter();
                    param.ParameterName = "@IdUsuario";
                    param.Value = idUsuario;
                    param.DbType = DbType.Int32;
                    cmd.Parameters.Add(param);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            pedidos.Add(new listPedidoAllDTO
                            {
                                Pedido = reader["pedido"] != DBNull.Value ? Convert.ToInt32(reader["pedido"]) : 0,
                                Estado = reader["estado"] != DBNull.Value ? Convert.ToInt32(reader["estado"]) : 0,
                                FechaRegistro = reader["fecha_registro"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_registro"]) : DateTime.MinValue,
                                FechaEstado = reader["fecha_estado"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_estado"]) : DateTime.MinValue,
                                PedidoSiesa = reader["pedido_siesa"]?.ToString(),
                                Empresa = reader["empresa"]?.ToString(),
                                CantidadItems = reader["cantidad_items"] != DBNull.Value ? Convert.ToInt32(reader["cantidad_items"]) : 0,
                                TotalValor = reader["total_valor"] != DBNull.Value ? Convert.ToDecimal(reader["total_valor"]) : 0m,
                                IdCentroCosto = reader["idcentrocosto"].ToString(),
                                NombreCentroCosto = reader["nombrecentrocosto"]?.ToString(),
                                Nombre = reader["Nombre"]?.ToString(),
                                id_empresa = reader["id_empresa"]?.ToString()
                            });
                        }
                    }
                }

                await conn.CloseAsync();

                return Ok(pedidos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        [HttpGet("ObtenerPedidosUsuarios")]
        public async Task<IActionResult> ObtenerPedidosEdexaUsuarios(int idUsuario)
        {
            try
            {
                var pedidos = new List<listPedidoAllDTO>();

                var conn = _context.Database.GetDbConnection();
                await conn.OpenAsync();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "sp_pedEdexaUsuarios";
                    cmd.CommandType = CommandType.StoredProcedure;

                    var param = cmd.CreateParameter();
                    param.ParameterName = "@IdUsuario";
                    param.Value = idUsuario;
                    param.DbType = DbType.Int32;
                    cmd.Parameters.Add(param);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            pedidos.Add(new listPedidoAllDTO
                            {
                                Pedido = reader["pedido"] != DBNull.Value ? Convert.ToInt32(reader["pedido"]) : 0,
                                Estado = reader["estado"] != DBNull.Value ? Convert.ToInt32(reader["estado"]) : 0,
                                FechaRegistro = reader["fecha_registro"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_registro"]) : DateTime.MinValue,
                                FechaEstado = reader["fecha_estado"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_estado"]) : DateTime.MinValue,
                                PedidoSiesa = reader["pedido_siesa"]?.ToString(),
                                Empresa = reader["empresa"]?.ToString(),
                                CantidadItems = reader["cantidad_items"] != DBNull.Value ? Convert.ToInt32(reader["cantidad_items"]) : 0,
                                TotalValor = reader["total_valor"] != DBNull.Value ? Convert.ToDecimal(reader["total_valor"]) : 0m,
                                IdCentroCosto = reader["idcentrocosto"].ToString(),
                                NombreCentroCosto = reader["nombrecentrocosto"]?.ToString(),
                                Nombre = reader["Nombre"]?.ToString(),
                                id_empresa = reader["id_empresa"]?.ToString(),
                                oc = reader["OrdenCompra"]?.ToString()
                            });
                        }
                    }
                }

                await conn.CloseAsync();

                return Ok(pedidos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        [HttpPut("ActualizarEstado/{pedidoNumero}")]
        public async Task<IActionResult> ActualizarEstadoPedido(int pedidoNumero, [FromBody] PedidoAprobacionDto dto)
        {
            var itemsPedido = await _context.Pedidos
                .Where(p => p.Pedido1 == pedidoNumero)
                .ToListAsync();

            if (!itemsPedido.Any())
                return NotFound(new { mensaje = $"Pedido {pedidoNumero} no encontrado." });

            foreach (var item in itemsPedido)
            {
                item.Estado = 1;
            }

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = $"Estado del pedido {pedidoNumero} actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al actualizar el estado del pedido.", detalle = ex.Message });
            }
        }

        [HttpPut("AprobarPedido/{pedidoNumero}")]
        public async Task<IActionResult> AprobarPedido(int pedidoNumero, [FromBody] PedidoAprobacionDto dto)
        {
            var itemsPedido = await _context.Pedidos
                .Where(p => p.Pedido1 == pedidoNumero)
                .ToListAsync();

            if (!itemsPedido.Any())
                return NotFound(new { mensaje = $"Pedido {pedidoNumero} no encontrado." });

            foreach (var item in itemsPedido)
            {
                item.IdUsuarioAprueba = dto.UsuarioId;
                item.FechaAprobacion = DateTime.Now;  
            }

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = $"Pedido {pedidoNumero} aprobado por el usuario {dto.UsuarioId}." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al aprobar el pedido.", detalle = ex.Message });
            }
        }


        [HttpGet("ItemsPedido/{pedido}")]
        public async Task<IActionResult> GetItemsPedido(int pedido)
        {
            try
            {
                var items = new List<itemsPedidoDTO>();

                using (SqlConnection conn = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("sp_Items", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@pedido", pedido);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                items.Add(new itemsPedidoDTO
                                {
                                    IdItem = reader["IdItem"].ToString(),
                                    DescripcionItem = reader["DescripcionItem"].ToString(),
                                    Linea = reader["Linea"].ToString(),
                                    Categoria = reader["Categoria"].ToString(),
                                    Subcategoria = reader["Subcategoria"].ToString(),
                                    Precio = Convert.ToDecimal(reader["Precio"]),
                                    Impuesto = Convert.ToDecimal(reader["Impuesto"]),
                                    Cantidad = Convert.ToInt32(reader["Cantidad"]),
                                    Pedido = Convert.ToInt32(reader["Pedido"]),
                                    ValorIVA = Convert.ToDecimal(reader["ValorIVA"]),
                                    ValorConIVA = Convert.ToDecimal(reader["ValorConIVA"]),
                                    ValorTotal = Convert.ToDecimal(reader["ValorTotal"])

                                });
                            }
                        }
                    }
                }

                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }


        private bool PedidoExists(int id)
        {
            return _context.Pedidos.Any(e => e.IdRegistro == id);
        }

        [HttpPut("CancelarPedido/{pedidoNumero}")]
        public async Task<IActionResult> CancelarPedido(int pedidoNumero)
        {
            // Campo correcto: Pedido1
            var itemsPedido = await _context.Pedidos
                .Where(p => p.Pedido1 == pedidoNumero)
                .ToListAsync();

            if (!itemsPedido.Any())
                return NotFound(new { mensaje = $"Pedido {pedidoNumero} no encontrado." });

            foreach (var item in itemsPedido)
            {
                item.Estado = 6;
                item.FechaEstado = DateTime.Now;
            }

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = $"Pedido {pedidoNumero} cancelado correctamente." });
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR CANCELANDO PEDIDO: " + ex.ToString());

                return StatusCode(500, new
                {
                    mensaje = "Error al cancelar el pedido.",
                    detalle = ex.Message
                });
            }
        }

        [HttpGet("PedidoDetalleCompletoExcel")]
        public async Task<IActionResult> GetPedidoDetalleCompletoExcel(
     int idUsuario,
     int? estado = null,
     DateTime? fechaDesde = null,
     DateTime? fechaHasta = null)
        {
            try
            {
                var lista = new List<PedidoDetalleExcelDTO>();

                using (SqlConnection conn = new SqlConnection(
                    _context.Database.GetDbConnection().ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("sp_PedidoDetalleCompletoExcel", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                        cmd.Parameters.AddWithValue("@estado", estado ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@fechaDesde", fechaDesde ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@fechaHasta", fechaHasta ?? (object)DBNull.Value);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new PedidoDetalleExcelDTO
                                {
                                    Pedido = reader["pedido"] != DBNull.Value
                                        ? Convert.ToInt32(reader["pedido"])
                                        : 0,

                                    IdProducto = reader["id_producto"] != DBNull.Value
                                        ? Convert.ToInt32(reader["id_producto"])
                                        : 0,

                                    Cantidad = reader["cantidad"] != DBNull.Value
                                        ? Convert.ToInt32(reader["cantidad"])
                                        : 0,

                                    ValorTotal = reader["valor_total"] != DBNull.Value
                                        ? Convert.ToDecimal(reader["valor_total"])
                                        : 0,

                                    IdUsuario = reader["id_usuario"] != DBNull.Value
                                        ? Convert.ToInt32(reader["id_usuario"])
                                        : 0,

                                    IdEmpresa = reader["id_empresa"] != DBNull.Value
                                        ? Convert.ToInt32(reader["id_empresa"])
                                        : 0,

                                    FechaRegistro = reader["fecha_registro"] != DBNull.Value
                                        ? Convert.ToDateTime(reader["fecha_registro"])
                                        : DateTime.MinValue,

                                    IdUsuarioAprueba = reader["id_usuario_aprueba"] != DBNull.Value
                                        ? Convert.ToInt32(reader["id_usuario_aprueba"])
                                        : (int?)null,

                                    Estado = reader["estado"] != DBNull.Value
                                        ? Convert.ToInt32(reader["estado"])
                                        : 0,

                                    IdCentroCosto = reader["id_centrocosto"] != DBNull.Value
                                        ? Convert.ToInt32(reader["id_centrocosto"])
                                        : 0,
                                    f200_razon_social = reader["f200_razon_social"].ToString(),

                                    f201_descripcion_sucursal = reader["f201_descripcion_sucursal"].ToString(),

                                    f120_descripcion = reader["f120_descripcion"].ToString(),

                                    CATEGORIA = reader["CATEGORIA"].ToString(),

                                    OrdenCompra = reader["OrdenCompra"]?.ToString(),
                                    ListaPrecio = reader["listaPrecio"]?.ToString(),
                                    Observacion = reader["observacion"]?.ToString(),
                                    PedSiesa = reader["ped_siesa"]?.ToString()
                                };

                                lista.Add(obj);
                            }
                        }
                    }
                }

                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno API: {ex.Message}");
            }
        }

    }
}
