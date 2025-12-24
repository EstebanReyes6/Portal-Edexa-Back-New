namespace Tork.Models.DTOS.Request
{
    public class CeCoFamiliaDto
    {
        //public string Nit { get; set; }               // cli.f200_nit
        //public string RazonSocial { get; set; }       // cli.f200_razon_social
        public string idsuc { get; set; }            // f201_id_sucursal
        public string sucursal { get; set; }           // f201_descripcion_sucursal
        public string listaPrecio { get; set; }        // f201_id_lista_precio (puede ser "000")
        public decimal cupoCredito { get; set; }       // f201_cupo_credito

        // Campos contacto
        public string direccionCliente { get; set; }   // concatenación direcciones
        public string contacto { get; set; }            // f015_contacto
        public string telefono { get; set; }            // f015_telefono
        public string email { get; set; }               // f015_email
    }
}
