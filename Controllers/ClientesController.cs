using Dapper;
using Edexa.Models.DTOS.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using Tork.Models.DTOS.Request;
using Tork.Services;

namespace Tork.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly string _connectionString;

        private readonly string _connectionPTE;

        private readonly IPasswordResetService _passwordResetService; 

        public ClientesController(IConfiguration configuration, IPasswordResetService passwordResetService)
        {
            _connectionString = configuration["ConectionString:ConectionAxa"]
                ?? throw new InvalidOperationException("La cadena de conexión no está configurada.");

            _connectionPTE = configuration["ConectionString:ConectionPTXEdexa"]
                ?? throw new InvalidOperationException("La cadena de conexión no está configurada.");

            _passwordResetService = passwordResetService; 
        }


        //API PARA OBTENER TODOS LOS CLIENTES EDEXA
        [HttpGet("ObtenerClientes")]
        public async Task<IActionResult> ObtenerClientes()
        {
            try
            {
                var clientes = new List<ClienteDTO>();

                using (SqlConnection conn = new SqlConnection(_connectionPTE))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM vClientes_Edexa", conn))
                    {
                        cmd.CommandType = CommandType.Text;

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                clientes.Add(new ClienteDTO
                                {
                                    nit = reader["nit"]?.ToString(),
                                    razon_social = reader["razon_social"]?.ToString()
                                });
                            }
                        }
                    }
                }

                return Ok(clientes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        //API PARA TRAER LISTA DE CECOS POR NIT
        [HttpGet("CeCo/{id}")]
        public async Task<IActionResult> GetTerceroClienteAll(string id)
        {
            try
            {
                var Cecos = new List<CecosDTO>();

                using (SqlConnection conn = new SqlConnection(_connectionPTE))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("sp_ListCeCosEdexa", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Nit", id);


                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Cecos.Add(new CecosDTO
                                {
                                    idsuc = reader["idsuc"]?.ToString(),
                                    sucursal =  reader["sucursal"]?.ToString(),
                                    listaPrecio = reader["listaPrecio"] != DBNull.Value ? Convert.ToInt32(reader["listaPrecio"]) : 0,
                                    cupoCredito = reader["cupoCredito"] != DBNull.Value ? Convert.ToDouble(reader["cupoCredito"]) : 0,
                                });
                            }
                        }
                    }
                }

                return Ok(Cecos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        //API Presupuesto ejecutado del mes

        [HttpGet("PresupuestoEjecutado/{nit}/{idCentroCosto}")]
        public async Task<IActionResult> GetPresupuestoEjecutado(string nit, string idCentroCosto)
        {
            try
            {
                var result = new List<PresupuestoMensualCeCoDto>();

                using (SqlConnection conn = new SqlConnection(_connectionPTE))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("sp_PresupuestoMensualCeCo", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Nit", nit);
                        cmd.Parameters.AddWithValue("@Anio", DateTime.Now.Year);
                        cmd.Parameters.AddWithValue("@Mes", DateTime.Now.Month);
                        cmd.Parameters.AddWithValue("@IdEmpresa", DBNull.Value);
                        cmd.Parameters.AddWithValue("@IdCentroCosto", idCentroCosto);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                result.Add(new PresupuestoMensualCeCoDto
                                {
                                    NitCliente = reader["NitCliente"]?.ToString(),
                                    Empresa = reader["Empresa"]?.ToString(),
                                    IdCentroCosto = reader["IdCentroCosto"]?.ToString(),
                                    NombreCentroCosto = reader["NombreCentroCosto"]?.ToString(),
                                    TotalPedidos = reader["TotalPedidos"] != DBNull.Value ? Convert.ToDecimal(reader["TotalPedidos"]) : 0
                                });
                            }
                        }
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }


        //API PARA VER RELACION DE USUARIO CLIENTE
        [HttpGet("CeCoCliente/{id}/{nit}")]
        public async Task<IActionResult> GetTerceroClienteCecos(string id, string nit)
        {
            try
            {
                if (!int.TryParse(id, out int idUsuario))
                {
                    return BadRequest("El parámetro idUsuario debe ser un número entero válido.");
                }

                var cecos = new List<CeCoFamiliaDto>();

                using (SqlConnection conn = new SqlConnection(_connectionPTE))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("sp_ListCeCosUsuariosEdexa", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Nit", nit);
                        cmd.Parameters.AddWithValue("@idUsuario", id);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var dto = new CeCoFamiliaDto
                                {
                                    idsuc = reader["idsuc"]?.ToString(),
                                    sucursal = reader["sucursal"]?.ToString(),

                                    listaPrecio = reader["listaPrecio"]?.ToString(),
                                    cupoCredito = reader["cupoCredito"] != DBNull.Value ? Convert.ToDecimal(reader["cupoCredito"]) : 0m,

                                    direccionCliente = reader["direccionCliente"]?.ToString(),
                                    contacto = reader["contacto"]?.ToString(),
                                    telefono = reader["telefono"]?.ToString(),
                                    email = reader["email"]?.ToString()
                                };

                                cecos.Add(dto);
                            }
                        }
                    }
                }

                return Ok(cecos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        //API PARA TRAER ITEMS POR LISTA
        [HttpGet("Items/{lista}")]
        public async Task<IActionResult> GetItems(int lista)
        {
            try
            {
                var items = new List<ItemsDTO>();

                using (SqlConnection conn = new SqlConnection(_connectionPTE))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("sp_ListasPreciosItems", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@lista", lista);


                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                items.Add(new ItemsDTO
                                {
                                    IdItem = reader["ID ITEM"]?.ToString(),
                                    DescripcionItem = reader["DESCRIPCION ITEM"]?.ToString(),
                                    EstadoVenta = reader["ESTADO VENTA"]?.ToString(),
                                    UnidadMedida = reader["UM"]?.ToString(),
                                    Linea = reader["LINEA"]?.ToString(),
                                    Categoria = reader["CATEGORIA"]?.ToString(),
                                    Subcategoria = reader["SUBCATEGORIA"]?.ToString(),
                                    TipoItem = reader["TIPO DE ITEM"]?.ToString(),
                                    Precio = reader["PRECIO"] != DBNull.Value ? Convert.ToDecimal(reader["PRECIO"]) : 0,
                                    Impuesto = reader["IMPUESTO"]?.ToString(),
                                    Total = reader["TOTAL"] != DBNull.Value ? Convert.ToDecimal(reader["TOTAL"]) : 0,
                                    FechaActivacion = reader["FECHA ACTIVACION"] != DBNull.Value ? Convert.ToDateTime(reader["FECHA ACTIVACION"]) : (DateTime?)null,
                                    FechaInactivacion = reader["FECHA INACTIVACION"] != DBNull.Value ? Convert.ToDateTime(reader["FECHA INACTIVACION"]) : (DateTime?)null,
                                    Lista = reader["LISTA DE PRECIO"]?.ToString()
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

        [HttpGet("RelacionCliente/{id}")]
        public async Task<IActionResult> GetRelCliente(int id)
        {
            try
            {
                var relCliente = new List<RelacionClienteDTO>();

                using (SqlConnection conn = new SqlConnection(_connectionPTE))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("sp_ListRelCliente", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@user", id);


                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                relCliente.Add(new RelacionClienteDTO
                                {
                                    nit = reader["nit"]?.ToString(),
                                    razon_social = reader["razon_social"]?.ToString(),
                                });
                            }
                        }
                    }
                }

                return Ok(relCliente);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        [HttpGet("RelacionClienteUsuarios/{id}")]
        public async Task<IActionResult> GetRelClienteUsuarios(int id)
        {
            try
            {
                var relClienteUsuarios = new List<UsuariosClienteDTO>();

                using (SqlConnection conn = new SqlConnection(_connectionPTE))
                {
                    await conn.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("sp_usuariosXcliente", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdUsuario", id);


                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                relClienteUsuarios.Add(new UsuariosClienteDTO
                                {
                                    Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                                    Nombre = reader["Nombre"]?.ToString(),
                                    Correo = reader["Correo"]?.ToString(),
                                    Password = reader["Password"]?.ToString(),
                                    FechaRegistro = reader["FechaRegistro"] != DBNull.Value ? Convert.ToDateTime(reader["FechaRegistro"]) : DateTime.MinValue,
                                    Estado = reader["Estado"] != DBNull.Value ? Convert.ToInt32(reader["Estado"]) : 0,
                                    Tipo_Usuario = reader["tipo_usuario"]?.ToString()
                                });
                            }

                        }
                    }
                }

                return Ok(relClienteUsuarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        [HttpGet("listaItems/{lista}")]
        public async Task<IActionResult> GetListaItems(int lista)
        {
            try
            {
                var listaP = new List<listaItemsDTO>();

                using (SqlConnection conn = new SqlConnection(_connectionPTE))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("sp_ListasPreciosItems", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@lista", lista);

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var item = new listaItemsDTO
                                {
                                    IdItem = reader["ID ITEM"] != DBNull.Value ? Convert.ToInt32(reader["ID ITEM"]) : 0,
                                    DescripcionItem = reader["DESCRIPCION ITEM"]?.ToString(),
                                    EstadoVenta = reader["ESTADO VENTA"]?.ToString(),
                                    FechaInactivacion = reader["FECHA INACTIVACION"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["FECHA INACTIVACION"]) : null,
                                    UM = reader["UM"]?.ToString(),
                                    CantidadDisponible = reader["CANTIDAD DISPONIBLE"] != DBNull.Value ? Convert.ToInt32(reader["CANTIDAD DISPONIBLE"]) : 0,
                                    ListaDePrecio = reader["LISTA DE PRECIO"] != DBNull.Value ? Convert.ToInt32(reader["LISTA DE PRECIO"]) : 0,
                                    Linea = reader["LINEA"]?.ToString(),
                                    Categoria = reader["CATEGORIA"]?.ToString(),
                                    Subcategoria = reader["SUBCATEGORIA"]?.ToString(),
                                    TipoDeItem = reader["TIPO DE ITEM"]?.ToString(),
                                    Precio = reader["PRECIO"] != DBNull.Value ? Convert.ToDecimal(reader["PRECIO"]) : 0,
                                    Impuesto = reader["IMPUESTO"]?.ToString(),
                                    Total = reader["TOTAL"] != DBNull.Value ? Convert.ToDecimal(reader["TOTAL"]) : 0,
                                    FechaActivacion = reader["FECHA ACTIVACION"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["FECHA ACTIVACION"]) : null,
                                    FechaInactivacionPrecio = reader["FECHA INACTIVACION"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["FECHA INACTIVACION"]) : null
                                };

                                listaP.Add(item);
                            }
                        }
                    }
                }

                return Ok(listaP);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }


        //[HttpPost("SolicitarRestablecimiento")]
        //public async Task<IActionResult> SolicitarRestablecimiento(string correo)
        //{
        //    try
        //    {
        //        using (SqlConnection conn = new SqlConnection(_connectionPTG))
        //        {
        //            await conn.OpenAsync();

        //            // Verificar si el correo existe
        //            int userId;
        //            using (SqlCommand cmd = new SqlCommand("SELECT Id FROM Usuarios WHERE Correo = @Correo", conn))
        //            {
        //                cmd.Parameters.AddWithValue("@Correo", correo);
        //                var result = await cmd.ExecuteScalarAsync();
        //                if (result == null)
        //                    return Ok("Si el correo está registrado, recibirás un enlace para restablecer tu contraseña.");
        //                userId = (int)result;
        //            }

        //            // Generar y almacenar el token
        //            var token = _passwordResetService.GenerateSecureToken();
        //            using (SqlCommand cmd = new SqlCommand("INSERT INTO PasswordResetTokens (UserId, Token, Expiration) VALUES (@UserId, @Token, @Expiration)", conn))
        //            {
        //                cmd.Parameters.AddWithValue("@UserId", userId);
        //                cmd.Parameters.AddWithValue("@Token", token);
        //                cmd.Parameters.AddWithValue("@Expiration", DateTime.UtcNow.AddHours(1));
        //                await cmd.ExecuteNonQueryAsync();
        //            }

        //            // Enviar el correo
        //            await _passwordResetService.SendPasswordResetEmailAsync(correo, token);

        //            return Ok("Si el correo está registrado, recibirás un enlace para restablecer tu contraseña.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error interno: {ex.Message}");
        //    }
        //}

        [HttpPost("RestablecerContrasena")]
        public async Task<IActionResult> RestablecerContrasena(string token, string nuevaContrasena)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionPTE))
                {
                    await conn.OpenAsync();

                    // Verificar el token
                    int userId;
                    using (SqlCommand cmd = new SqlCommand("SELECT UserId FROM PasswordResetTokens WHERE Token = @Token AND Expiration > @Now", conn))
                    {
                        cmd.Parameters.AddWithValue("@Token", token);
                        cmd.Parameters.AddWithValue("@Now", DateTime.UtcNow);
                        var result = await cmd.ExecuteScalarAsync();
                        if (result == null)
                            return BadRequest("Token inválido o expirado.");
                        userId = (int)result;
                    }

                    // Hashear la nueva contraseña
                    string nuevoHash = BCrypt.Net.BCrypt.HashPassword(nuevaContrasena);

                    // Actualizar la contraseña en la base de datos
                    using (SqlCommand cmd = new SqlCommand("UPDATE Usuarios SET Password = @NuevoHash WHERE Id = @UserId", conn))
                    {
                        cmd.Parameters.AddWithValue("@NuevoHash", nuevoHash);
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        await cmd.ExecuteNonQueryAsync();
                    }

                    // Eliminar el token utilizado
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM PasswordResetTokens WHERE Token = @Token", conn))
                    {
                        cmd.Parameters.AddWithValue("@Token", token);
                        await cmd.ExecuteNonQueryAsync();
                    }

                    return Ok("Contraseña restablecida correctamente.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }




    }
}
