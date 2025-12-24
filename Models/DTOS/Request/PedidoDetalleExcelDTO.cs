namespace Edexa.Models.DTOS.Request
{
    public class PedidoDetalleExcelDTO
    {
        public int Pedido { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }

        public decimal ValorTotal { get; set; }

        public int IdUsuario { get; set; }
        public int IdEmpresa { get; set; }

        public DateTime FechaRegistro { get; set; }

        public int? IdUsuarioAprueba { get; set; }
        public int Estado { get; set; }

        public int IdCentroCosto { get; set; }

        public string OrdenCompra { get; set; }
        public string ListaPrecio { get; set; }

        public string Observacion { get; set; }
        public string PedSiesa { get; set; }

        public string f200_razon_social { get; set; }
        public string f201_descripcion_sucursal { get; set; }

        public string f120_descripcion { get; set; }

        public string CATEGORIA{ get; set; }
    }
}
