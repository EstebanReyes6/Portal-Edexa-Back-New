using System;
using System.Collections.Generic;

namespace Edexa.Models;

public partial class TblPedidosSiesa
{
    public string? Empresa { get; set; }

    public string? Vendedor { get; set; }

    public string? Cliente { get; set; }

    public string? Tipo { get; set; }

    public string? Pedido { get; set; }

    public string? OrdenCompra { get; set; }

    public DateTime? FechaTransmision { get; set; }

    public DateTime? FechaPedido { get; set; }

    public DateTime? FechaEntrega { get; set; }

    public int? Producto { get; set; }

    public int? Cantidad { get; set; }

    public decimal? ValorUnitario { get; set; }

    public int? Desc1 { get; set; }

    public int? Desc2 { get; set; }

    public int? Desc3 { get; set; }

    public decimal? ValorTotal { get; set; }

    public decimal? TotalPedido { get; set; }

    public string? FormaPago { get; set; }

    public string? ComentariosBodega { get; set; }

    public string? ComentariosConductor { get; set; }

    public string? FactorConversion { get; set; }

    public DateTime? FechaPago { get; set; }

    public int? Procesado { get; set; }

    public int? Consecutivo { get; set; }

    public string? FechaCrea { get; set; }

    public string? Ajustado { get; set; }

    public string? FactorDescripcion { get; set; }

    public string? UnidadNegocio { get; set; }

    public string? UmInventario { get; set; }

    public string? UmAdicional { get; set; }

    public string? UmVenta { get; set; }

    public int? CantidadKilos { get; set; }

    public int? CantidadUnidad { get; set; }

    public string? PersonaContacto { get; set; }

    public string? DireccionContacto { get; set; }

    public string? EmailContacto { get; set; }

    public string? TelefonoContacto { get; set; }

    public string? CodigoDepartamento { get; set; }

    public string? CodigoCiudad { get; set; }

    public string? CodigoListaSiesa { get; set; }

    public int? ProcesadoSiesa { get; set; }

    public DateTime? FechaProcesadoSiesa { get; set; }

    public string? OrdenCompra1 { get; set; }

    public string? Bdsiesa { get; set; }

    public string? Ceco { get; set; }
}
