namespace Edexa.Models.DTOS.Request
{
    public class PresupuestoMensualCeCoAseoYCafeteriaDTO
    {
        public string NitCliente { get; set; }
        public string Empresa { get; set; }
        public string IdCentroCosto { get; set; }
        public string NombreCentroCosto { get; set; }
        public int Año { get; set; }
        public int Mes { get; set; }
        public decimal ConsumoReal { get; set; }
    }
}
