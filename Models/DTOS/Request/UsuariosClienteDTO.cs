namespace Tork.Models.DTOS.Request
{
    public class UsuariosClienteDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Password { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int Estado { get; set; }
        public string Tipo_Usuario { get; set; }
    }
}
