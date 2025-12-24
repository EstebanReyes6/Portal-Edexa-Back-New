namespace Edexa.Models.DTOS.Request
{
    public class PresupuestoMensualCeCoDto
    {
        public string? NitCliente { get; set; }
        public string? Empresa { get; set; }
        public string? IdCentroCosto { get; set; }
        public string? NombreCentroCosto { get; set; }
        public decimal TotalPedidos { get; set; }
    }
}