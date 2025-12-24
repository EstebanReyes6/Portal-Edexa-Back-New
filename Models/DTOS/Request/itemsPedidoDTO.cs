namespace Tork.Models.DTOS.Request
{
    public class itemsPedidoDTO
    {
        public string IdItem { get; set; }
        public string DescripcionItem { get; set; }
        public string Linea { get; set; }
        public string Categoria { get; set; }
        public string Subcategoria { get; set; }
        public decimal Precio { get; set; }
        public decimal Impuesto { get; set; }
        public int Cantidad { get; set; }
        public int Pedido { get; set; }
        public decimal ValorIVA { get; set; }
        public decimal ValorConIVA { get; set; }
        public decimal ValorTotal { get; set; }
    }
}
