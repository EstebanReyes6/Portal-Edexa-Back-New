namespace Tork.Models.DTOS.Request
{
    public class listaItemsDTO
    {
        public int IdItem { get; set; }                   
        public string DescripcionItem { get; set; }        
        public string EstadoVenta { get; set; }              
        public DateTime? FechaInactivacion { get; set; }   
        public string UM { get; set; }                       
        public int CantidadDisponible { get; set; }          
        public int ListaDePrecio { get; set; }             
        public string Linea { get; set; }                    
        public string Categoria { get; set; }                
        public string Subcategoria { get; set; }             
        public string TipoDeItem { get; set; }                
        public decimal Precio { get; set; }                    
        public string Impuesto { get; set; }                    
        public decimal Total { get; set; }                     
        public DateTime? FechaActivacion { get; set; }         
        public DateTime? FechaInactivacionPrecio { get; set; } 
    }
}
