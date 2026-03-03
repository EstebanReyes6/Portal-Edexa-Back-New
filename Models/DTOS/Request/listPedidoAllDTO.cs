namespace Tork.Models.DTOS.Request
{
    public class listPedidoAllDTO
    {
        public int Pedido { get; set; }
        public int Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime FechaEstado { get; set; }
        public string PedidoSiesa { get; set; }
        public string Empresa { get; set; }
        public int CantidadItems { get; set; }
        public decimal TotalValor { get; set; }
        public string IdCentroCosto { get; set; }
        public string NombreCentroCosto { get; set; }
        public string Nombre { get; set; }
        public string id_empresa { get; set; }
        public string oc { get; set; }

    }
}
