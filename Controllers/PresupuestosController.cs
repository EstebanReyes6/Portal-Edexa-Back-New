using Edexa.Models;
using Edexa.Models.DTOS.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Tork.Models.DTOS.Request;

namespace Edexa.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PresupuestosController : ControllerBase
    {
        private readonly PtxEdexaContext _context;
        private int? usuarioId;

        public PresupuestosController(PtxEdexaContext context)
        {
            _context = context;
        }

        [HttpGet("PresupuestoAseoYCafeteria/{nit}/{ceco}")]
        public async Task<IActionResult> GetPresupuestoAseoYCafeteria(string nit, string ceco)
        {
            try
            {
                var resultados = new List<PresupuestoMensualCeCoAseoYCafeteriaDTO>();

                using (SqlConnection conn = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("sp_PresupuestoMensualCeCoAseoYCafeteria", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@nit", nit);
                        cmd.Parameters.AddWithValue("@ceco", ceco);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                resultados.Add(new PresupuestoMensualCeCoAseoYCafeteriaDTO
                                {
                                    NitCliente = reader["NitCliente"]?.ToString(),
                                    Empresa = reader["Empresa"]?.ToString(),
                                    IdCentroCosto = reader["IdCentroCosto"]?.ToString(),
                                    NombreCentroCosto = reader["NombreCentroCosto"]?.ToString(),
                                    Año = reader["Año"] != DBNull.Value ? Convert.ToInt32(reader["Año"]) : 0,
                                    Mes = reader["Mes"] != DBNull.Value ? Convert.ToInt32(reader["Mes"]) : 0,
                                    ConsumoReal = reader["ConsumoReal"] != DBNull.Value ? Convert.ToDecimal(reader["ConsumoReal"]) : 0
                                });
                            }
                        }
                    }
                }

                return Ok(resultados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        [HttpGet("PresupuestoPapeleria/{nit}/{ceco}")]
        public async Task<IActionResult> GetPresupuestoPapeleria(string nit, string ceco)
        {
            try
            {
                var resultados = new List<PresupuestoMensualCeCoAseoYCafeteriaDTO>();

                using (SqlConnection conn = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("sp_PresupuestoMensualCeCoPapeleria", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@nit", nit);
                        cmd.Parameters.AddWithValue("@ceco", ceco);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                resultados.Add(new PresupuestoMensualCeCoAseoYCafeteriaDTO
                                {
                                    NitCliente = reader["NitCliente"]?.ToString(),
                                    Empresa = reader["Empresa"]?.ToString(),
                                    IdCentroCosto = reader["IdCentroCosto"]?.ToString(),
                                    NombreCentroCosto = reader["NombreCentroCosto"]?.ToString(),
                                    Año = reader["Año"] != DBNull.Value ? Convert.ToInt32(reader["Año"]) : 0,
                                    Mes = reader["Mes"] != DBNull.Value ? Convert.ToInt32(reader["Mes"]) : 0,
                                    ConsumoReal = reader["ConsumoReal"] != DBNull.Value ? Convert.ToDecimal(reader["ConsumoReal"]) : 0
                                });
                            }
                        }
                    }
                }

                return Ok(resultados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        [HttpGet("PresupuestoPorCeCo/{id_ceco}")]
        public async Task<IActionResult> GetPresupuestoPorCeCo(string id_ceco)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
                {
                    await conn.OpenAsync();

                    string query = @"
                        SELECT 
                            id_ceco,
                            presupuesto_aseo_cafeteria,
                            presupuesto_papeleria
                        FROM PresupuestosAltipal
                        WHERE id_ceco = @id_ceco";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_ceco", id_ceco);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                var resultado = new
                                {
                                    IdCeco = reader["id_ceco"].ToString(),
                                    PresupuestoAseoCafeteria = reader["presupuesto_aseo_cafeteria"] != DBNull.Value ? Convert.ToDecimal(reader["presupuesto_aseo_cafeteria"]) : 0,
                                    PresupuestoPapeleria = reader["presupuesto_papeleria"] != DBNull.Value ? Convert.ToDecimal(reader["presupuesto_papeleria"]) : 0
                                };

                                return Ok(resultado);
                            }
                            else
                            {
                                return NotFound($"No se encontró presupuesto para el CeCo '{id_ceco}'.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }


    }
}

